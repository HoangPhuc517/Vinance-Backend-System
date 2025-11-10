using ExpenseAssistant.Application.Commands.Payments;
using ExpenseAssistant.Application.DTOs.Requests.Momo;
using ExpenseAssistant.Application.DTOs.Requests.PayOS;
using ExpenseAssistant.Domain.Bases;
using ExpenseAssistant.Domain.Options;

namespace ExpenseAssistant.Presentation.Controllers
{
	[Route("api/payment")]
	[ApiController]
	public class PaymentController : ControllerBase
	{
		private readonly ISender sender;
		private readonly IPayOSService _payOSService;
		
		public PaymentController(ISender sender, IPayOSService payOSService)
		{
			this.sender = sender;
			_payOSService = payOSService;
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

		[HttpPost("webhook/payos")]
		public async Task<IActionResult> HandlePayOSWebhook([FromBody] PayOSWebhookRequest webhookData)
		{
			var command = new HandlePayOSWebhookCommand(webhookData);
			var response = await sender.Send(command);

			return Ok(response);
		}

		[HttpPost("webhook/momo")]
		public async Task<IActionResult> HandleMomoIpn([FromBody] MomoIpnRequest ipnRequest)
		{
			var command = new HandleMomoIpnCommand(ipnRequest);
			var response = await sender.Send(command);

			return Ok(response);
		}
	}
}
