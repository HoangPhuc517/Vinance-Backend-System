using ExpenseAssistant.Application.Commands.Payments;
using ExpenseAssistant.Application.DTOs.Requests.Momo;
using ExpenseAssistant.Application.DTOs.Requests.PayOS;
using Microsoft.AspNetCore.WebUtilities;

namespace ExpenseAssistant.Presentation.Controllers
{
	[Route("api/payment")]
	[ApiController]
	public class PaymentController : ControllerBase
	{
		private readonly ISender sender;
		private readonly IPayOSService _payOSService;
		private readonly PaymentReturnOptions _paymentReturnOptions;
		private readonly ILogger<PaymentController> _logger; // Added ILogger
		
		public PaymentController(ISender sender, IPayOSService payOSService, IOptions<PaymentReturnOptions> paymentReturnOptions, ILogger<PaymentController> logger) // Added ILogger to constructor
		{
			this.sender = sender;
			_payOSService = payOSService;
			_paymentReturnOptions = paymentReturnOptions.Value;
			_logger = logger; // Initialized ILogger
		}

		[HttpPost("{id}/payos")]
		[Authorize]
		public async Task<IActionResult> CheckoutSubscriptionWithPayOS([FromRoute] Guid id)
		{
			var command = new CheckoutSubscriptionWithPayOSCommand(id);
			var paymentLink = await sender.Send(command);
			return Ok(new { paymentLink = paymentLink });
		}

		[HttpPost("{id}/momo")]
		[Authorize]
		public async Task<IActionResult> CheckoutSubscriptionWithMomo([FromRoute] Guid id)
		{
			var command = new CheckoutSubscriptionWithMomoCommand(id);
			var paymentUrl = await sender.Send(command);
			return Ok(new { paymentUrl = paymentUrl });
		}

		[HttpPost("confirm-webhook")]
		public async Task<IActionResult> ConfirmWebhook(string webhookURL)
		{
			var result = await _payOSService.ConfirmWebhook(webhookURL);
			return Ok(new { message = result });
		}

		[IgnoreAntiforgeryToken]
		[AllowAnonymous]
		[HttpPost("webhook/payos")]
		public async Task<IActionResult> HandlePayOSWebhook([FromBody] PayOSWebhookRequest webhookData)
		{
			_logger.LogInformation("=== PAYOS WEBHOOK RECEIVED ===");
			_logger.LogInformation("OrderCode: {OrderCode}, Amount: {Amount}, Code: {Code}", 
				webhookData?.Data?.OrderCode, webhookData?.Data?.Amount, webhookData?.Code);
			
			try
			{
				var command = new HandlePayOSWebhookCommand(webhookData);
				var response = await sender.Send(command);
				
				_logger.LogInformation("PayOS webhook processed successfully");
				return Ok(response);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error processing PayOS webhook");
				throw;
			}
		}

		[IgnoreAntiforgeryToken]
		[AllowAnonymous]
		[HttpPost("webhook/momo")]
		public async Task<IActionResult> HandleMomoIpn([FromBody] MomoIpnRequest ipnRequest)
		{
			_logger.LogInformation("=== MOMO WEBHOOK RECEIVED ===");
			_logger.LogInformation("OrderId: {OrderId}, ResultCode: {ResultCode}, Amount: {Amount}", 
				ipnRequest?.OrderId, ipnRequest?.ResultCode, ipnRequest?.Amount);
			
			try
			{
				var command = new HandleMomoIpnCommand(ipnRequest);
				var response = await sender.Send(command);
				
				_logger.LogInformation("Momo webhook processed successfully");
				return Ok(response);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error processing Momo webhook");
				throw;
			}
		}

		[HttpGet("return/momo")]
		[AllowAnonymous]
		public IActionResult HandleMomoReturn([FromQuery] MomoReturnQuery query)
		{
			var isSuccess = query.ResultCode == 0;

			var redirectUrl = BuildRedirectUrl(isSuccess, new Dictionary<string, string?>
			{
				["provider"] = "momo",
				["resultCode"] = query.ResultCode?.ToString(),
				["message"] = query.Message,
				["orderId"] = query.OrderId,
				["requestId"] = query.RequestId,
				["transId"] = query.TransId?.ToString()
			});

			return Redirect(redirectUrl);
		}

		private string BuildRedirectUrl(bool isSuccess, Dictionary<string, string?> extraQuery)
		{
			var baseUrl = isSuccess ? _paymentReturnOptions.SuccessUrl : _paymentReturnOptions.CancelUrl;

			if (string.IsNullOrWhiteSpace(baseUrl))
			{
				throw new BaseException(StatusCodes.Status500InternalServerError, "Payment return URL is not configured.");
			}

			var filtered = extraQuery
				.Where(kvp => !string.IsNullOrWhiteSpace(kvp.Value))
				.ToDictionary(kvp => kvp.Key, kvp => kvp.Value!);

			filtered["status"] = isSuccess ? "success" : "cancel";

			return filtered.Count > 0
				? QueryHelpers.AddQueryString(baseUrl, filtered)
				: baseUrl;
		}

	}
}
