using ExpenseAssistant.Application.DTOs.Requests.PayOS;
using ExpenseAssistant.Application.DTOs.Responses.PayOS;
using ExpenseAssistant.Domain.Options;
using Microsoft.Extensions.Options;
using Net.payOS;
using Net.payOS.Types;
using Microsoft.Extensions.Logging;

namespace ExpenseAssistant.Infrastructure.Services
{
	public class PayOSService : IPayOSService
	{
		private readonly PayOS _payOS;
		private readonly PayOSOptions _payOSOptions;
		private readonly PaymentReturnOptions _paymentReturnOptions;
		private readonly ILogger<PayOSService> _logger;

		public PayOSService(PayOS payOS, IOptions<PayOSOptions> payOSOptions, IOptions<PaymentReturnOptions> paymentReturnOptions, ILogger<PayOSService> logger)
		{
			_payOS = payOS;
			_payOSOptions = payOSOptions.Value;
			_paymentReturnOptions = paymentReturnOptions.Value;
			_logger = logger;
		}

		public async Task<string> ConfirmWebhook(string webhookURL)
		{
			_logger.LogInformation("=== CONFIRMING PAYOS WEBHOOK ===");
			_logger.LogInformation("Webhook URL: {WebhookURL}", webhookURL);
			var result = await _payOS.confirmWebhook(webhookURL);
			_logger.LogInformation("PayOS webhook confirmation result: {Result}", result);
			return result;
		}

		public async Task<CreatePaymentLinkResponse> CreatePaymentLink(string subname, int quantity, int price, string description)
		{
			_logger.LogInformation("=== CREATING PAYOS PAYMENT LINK ===");
			_logger.LogInformation("Subscription: {SubName}, Price: {Price}", subname, price);
			_logger.LogWarning("IMPORTANT: PayOS webhook must be confirmed via /api/payment/confirm-webhook before webhooks will work!");
			
			long orderCode = long.Parse(DateTimeOffset.Now.ToString("ffffff"));
			ItemData item = new ItemData(subname, quantity, price);
			List<ItemData> items = new List<ItemData> { item };

			var returnSuccessUrl = $"{_paymentReturnOptions.SuccessUrl}";
			var returnCancelledUrl = $"{_paymentReturnOptions.CancelUrl}";

			var expiredAt = DateTimeOffset.UtcNow.AddHours(24).ToUnixTimeSeconds();

			PaymentData paymentData = new PaymentData(
				orderCode,
				price,
				description,
				items,
				returnCancelledUrl,
				returnSuccessUrl,
				expiredAt: expiredAt
			);

			CreatePaymentResult createPayment = await _payOS.createPaymentLink(paymentData);

			return new CreatePaymentLinkResponse
			{
				PaymentLink = createPayment.checkoutUrl,
				OrderCode = orderCode
			};
		}

		public Task<VerifiedWebhookData> VerifyWebhook(PayOSWebhookRequest webhookData)
		{
			if (webhookData.Data == null)
			{
				throw new ArgumentException("Webhook data is required", nameof(webhookData));
			}

			var webhookDataConverted = new WebhookData(
				orderCode: webhookData.Data.OrderCode ?? 0,
				amount: (int)(webhookData.Data.Amount ?? 0),
				description: webhookData.Data.Description ?? string.Empty,
				accountNumber: webhookData.Data.AccountNumber ?? string.Empty,
				reference: webhookData.Data.Reference ?? string.Empty,
				transactionDateTime: webhookData.Data.TransactionDateTime ?? string.Empty,
				currency: webhookData.Data.Currency ?? string.Empty,
				paymentLinkId: webhookData.Data.PaymentLinkId ?? string.Empty,
				code: webhookData.Data.Code ?? string.Empty,
				desc: webhookData.Data.Desc ?? string.Empty,
				counterAccountBankId: webhookData.Data.CounterAccountBankId,
				counterAccountBankName: webhookData.Data.CounterAccountBankName,
				counterAccountName: webhookData.Data.CounterAccountName,
				counterAccountNumber: webhookData.Data.CounterAccountNumber,
				virtualAccountName: webhookData.Data.VirtualAccountName,
				virtualAccountNumber: webhookData.Data.VirtualAccountNumber ?? string.Empty
			);

			bool success = webhookData.Success ?? (webhookData.Code == "00");
			
			string signature = webhookData.Signature ?? string.Empty;

			var webhookType = new WebhookType(
				code: webhookData.Code ?? string.Empty,
				desc: webhookData.Desc ?? string.Empty,
				success: success,
				data: webhookDataConverted,
				signature: signature
			);

			var webhookDataVerified = _payOS.verifyPaymentWebhookData(webhookType);

			var verifiedData = new VerifiedWebhookData
			{
				OrderCode = webhookDataVerified.orderCode,
				Amount = webhookDataVerified.amount,
				Code = webhookDataVerified.code,
				Desc = webhookDataVerified.desc,
				TransactionDateTime = webhookDataVerified.transactionDateTime
			};

			return Task.FromResult(verifiedData);
		}
	}

}
