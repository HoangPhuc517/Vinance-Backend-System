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
		
		public PaymentController(ISender sender, IPayOSService payOSService, IOptions<PaymentReturnOptions> paymentReturnOptions)
		{
			this.sender = sender;
			_payOSService = payOSService;
			_paymentReturnOptions = paymentReturnOptions.Value;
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

		[AllowAnonymous]
		[HttpPost("webhook/payos")]
		public async Task<IActionResult> HandlePayOSWebhook([FromBody] PayOSWebhookRequest webhookData)
		{
			var command = new HandlePayOSWebhookCommand(webhookData);
			var response = await sender.Send(command);

			return Ok(response);
		}

		[AllowAnonymous]
		[HttpPost("webhook/momo")]
		public async Task<IActionResult> HandleMomoIpn([FromBody] MomoIpnRequest ipnRequest)
		{
			var command = new HandleMomoIpnCommand(ipnRequest);
			var response = await sender.Send(command);

			return Ok(response);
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
