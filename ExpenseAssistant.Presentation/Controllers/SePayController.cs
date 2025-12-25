using ExpenseAssistant.Domain.Interfaces.UnitOfWork;
using ExpenseAssistant.Application.Queries.SePay;

namespace ExpenseAssistant.Presentation.Controllers
{
	[Route("api/sepay")]
	[ApiController]
	public class SePayController : ControllerBase
	{
		private readonly ISePayService _sePayService;
		private readonly ILogger<SePayController> _logger;
		private readonly ISender _sender;
		private readonly IUserContextService _userContextService;
		private readonly IUnitOfWork _unitOfWork;
		public SePayController(
			ISePayService sePayService,
			ILogger<SePayController> logger,
			ISender sender,
			IUserContextService userContextService,
			IUnitOfWork unitOfWork)
		{
			_sePayService = sePayService;
			_logger = logger;
			_sender = sender;
			_userContextService = userContextService;
			_unitOfWork = unitOfWork;
		}

		[HttpGet("authorize")]
		public IActionResult GetAuthorizationUrl()
		{
			var authorizationUrl = _sePayService.GetAuthorizationUrl();

			return Ok(new { oauthUrl = authorizationUrl });
		}

		[AllowAnonymous]
		[HttpPost("webhooks/transactions")]
		public async Task<IActionResult> ReceiveTransactionWebhook([FromBody] SePayTransactionWebhookRequest payload)
		{
			var command = new HandleSePayTransactionWebhookCommand(payload);
			 await _sender.Send(command);

			return Ok(new
			{
				message = "Webhook received and processed successfully",
			});

		}

		[Authorize]
		[HttpPost("accounts/link")]
		public async Task<IActionResult> LinkBankAccount([FromBody] SePayLinkBankAccountRequest request)
		{
			var result = await _sender.Send(new LinkBankAccountCommand(request));
			return Ok(result.BankId);
		}

		[AllowAnonymous]
		[HttpGet("callback")]
		public async Task<IActionResult> ExchangeCodeForToken([FromQuery] string code, [FromQuery] string? state = null)
			{
			var command = new ExchangeCodeForTokenCommand(code, state);
			var result = await _sender.Send(command);

			return Redirect(result);
		}

		private string? GetAccessTokenFromHeader()
		{
			if (Request.Headers.TryGetValue("Authorization", out var authHeader))
			{
				var header = authHeader.ToString();
				if (header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
				{
					return header.Substring("Bearer ".Length).Trim();
				}
			}
			return null;
		}

		[HttpGet("bank-accounts")]
		public async Task<IActionResult> GetBankAccounts([FromQuery] int page = 1, [FromQuery] int limit = 20)
		{
			var accessToken = GetAccessTokenFromHeader();
			if (string.IsNullOrEmpty(accessToken))
			{
				throw new BaseException(StatusCodes.Status401Unauthorized, "Access token is required.");
			}

				var response = await _sePayService.GetBankAccountsAsync(accessToken, page, limit);
				return Ok(response);

		}

		[HttpGet("bank-accounts/{bankAccountId}")]
		public async Task<IActionResult> GetBankAccountDetails(int bankAccountId)
		{
			var accessToken = GetAccessTokenFromHeader();
			if (string.IsNullOrEmpty(accessToken))
			{
				throw new BaseException(StatusCodes.Status401Unauthorized, "Access token is required.");
			}
			var response = await _sePayService.GetBankAccountDetailsAsync(accessToken, bankAccountId);
			return Ok(response);
		}

		//[HttpGet("bank-accounts/{bankAccountId}/sub-accounts")]
		//public async Task<IActionResult> GetSubAccounts(int bankAccountId, [FromQuery] int page = 1, [FromQuery] int limit = 20)
		//{
		//	var accessToken = GetAccessTokenFromHeader();
		//	if (string.IsNullOrEmpty(accessToken))
		//	{
		//		throw new BaseException(StatusCodes.Status401Unauthorized, "Access token is required.");
		//	}
		//		var response = await _sePayService.GetSubAccountsAsync(accessToken, bankAccountId, page, limit);
		//		return Ok(response);
		//}

		//[HttpGet("transactions")]
		//public async Task<IActionResult> GetTransactions(
		//	[FromQuery] int? bankAccountId = null,
		//	[FromQuery] string? accountNumber = null,
		//	[FromQuery] string? referenceNumber = null,
		//	[FromQuery] string? fromDate = null,
		//	[FromQuery] string? toDate = null,
		//	[FromQuery] decimal? amountOut = null,
		//	[FromQuery] decimal? amountIn = null,
		//	[FromQuery] int page = 1,
		//	[FromQuery] int limit = 20)
		//{
		//	var accessToken = GetAccessTokenFromHeader();
		//	if (string.IsNullOrEmpty(accessToken))
		//	{
		//		throw new BaseException(StatusCodes.Status401Unauthorized, "Access token is required.");
		//	}

		//		var response = await _sePayService.GetTransactionsAsync(
		//			accessToken,
		//			bankAccountId,
		//			accountNumber,
		//			referenceNumber,
		//			fromDate,
		//			toDate,
		//			amountOut,
		//			amountIn,
		//			page,
		//			limit);
		//		return Ok(response);
			
		//}

		//[HttpGet("me")]
		//public async Task<IActionResult> GetUserInfo()
		//{
		//	var accessToken = GetAccessTokenFromHeader();
		//	if (string.IsNullOrEmpty(accessToken))
		//	{
		//		throw new BaseException(StatusCodes.Status401Unauthorized, "Access token is required.");
		//	}

		//	var response = await _sePayService.GetUserInfoAsync(accessToken);
		//	return Ok(response);
		//}

		//[HttpGet("webhooks")]
		//public async Task<IActionResult> GetWebhooks(
		//	[FromQuery] string? webhookUrl = null,
		//	[FromQuery] string? apiKey = null,
		//	[FromQuery] int? active = null,
		//	[FromQuery] int page = 1,
		//	[FromQuery] int limit = 20)
		//{
		//	var accessToken = GetAccessTokenFromHeader();
		//	if (string.IsNullOrEmpty(accessToken))
		//	{
		//		throw new BaseException(StatusCodes.Status401Unauthorized, "Access token is required.");
		//	}
		//		var response = await _sePayService.GetWebhooksAsync(accessToken, webhookUrl, apiKey, active, page, limit);
		//		return Ok(response);

		//}

		//[HttpGet("webhooks/{webhookId}")]
		//public async Task<IActionResult> GetWebhookDetails(int webhookId)
		//{
		//	var accessToken = GetAccessTokenFromHeader();
		//	if (string.IsNullOrEmpty(accessToken))
		//	{
		//		throw new BaseException(StatusCodes.Status401Unauthorized, "Access token is required.");
		//	}

		//		var response = await _sePayService.GetWebhookDetailsAsync(accessToken, webhookId);
		//		return Ok(response);

		//}

		[HttpPost("webhooks")]
		public async Task<IActionResult> CreateWebhook([FromBody] SePayWebhookCreateRequest request)
		{
			var accessToken = GetAccessTokenFromHeader();
			if (string.IsNullOrEmpty(accessToken))
			{
				throw new BaseException(StatusCodes.Status401Unauthorized, "Access token is required.");
			}

				var response = await _sePayService.CreateWebhookAsync(accessToken, request);
			return Ok(response.Id);
		}

		//[HttpPatch("webhooks/{webhookId}")]
		//public async Task<IActionResult> UpdateWebhook(int webhookId, [FromBody] SePayWebhookUpdateRequest request)
		//{
		//	var accessToken = GetAccessTokenFromHeader();
		//	if (string.IsNullOrEmpty(accessToken))
		//	{
		//		throw new BaseException(StatusCodes.Status401Unauthorized, "Access token is required.");
		//	}

		//		var response = await _sePayService.UpdateWebhookAsync(accessToken, webhookId, request);
		//	return NoContent();
		//}

		//[HttpDelete("webhooks/{webhookId}")]
		//public async Task<IActionResult> DeleteWebhook(int webhookId)
		//{
		//	var accessToken = GetAccessTokenFromHeader();
		//	if (string.IsNullOrEmpty(accessToken))
		//	{
		//		throw new BaseException(StatusCodes.Status401Unauthorized, "Access token is required.");
		//	}

		//		var response = await _sePayService.DeleteWebhookAsync(accessToken, webhookId);
		//		return Ok(new
		//		{
		//			message = string.IsNullOrWhiteSpace(response.Message)
		//				? "Webhook deleted successfully"
		//				: response.Message,
		//		});
		//}

	}
}
