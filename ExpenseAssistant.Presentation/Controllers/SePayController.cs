
using System.Linq;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;

namespace ExpenseAssistant.Presentation.Controllers
{
	[Route("api/sepay")]
	[ApiController]
	public class SePayController : ControllerBase
	{
		private readonly ISePayService _sePayService;
		private readonly ILogger<SePayController> _logger;
		private readonly ISender _sender;
		public SePayController(
			ISePayService sePayService,
			ILogger<SePayController> logger,
			ISender sender)
		{
			_sePayService = sePayService;
			_logger = logger;
			_sender = sender;
		}

		[HttpGet("authorize")]
		public IActionResult GetAuthorizationUrl()
		{
			var authorizationUrl = _sePayService.GetAuthorizationUrl();

			return Ok(new {oauthUrl = authorizationUrl});
		}

		[AllowAnonymous]
		[HttpPost("webhooks/transactions")]
		public IActionResult ReceiveTransactionWebhook([FromBody] SePayTransactionWebhookRequest payload)
		{
			if (!ModelState.IsValid)
			{
				var errors = ModelState.Values
					.SelectMany(v => v.Errors)
					.Select(e => e.ErrorMessage)
					.Where(message => !string.IsNullOrWhiteSpace(message))
					.ToList();

				return BadRequest(new
				{
					status = "error",
					message = "Invalid payload.",
					errors
				});
			}

			_logger.LogInformation("Received SePay transaction webhook {@Payload}", payload);

			return Ok(new
			{
				status = "success",
				message = "Webhook received successfully",
				data = new
				{
					id = payload.Id,
					transferType = payload.TransferType,
					transferAmount = payload.TransferAmount,
					referenceCode = payload.ReferenceCode
				}
			});
		}

		[Authorize]
		[HttpPost("accounts/link")]
		public async Task<IActionResult> LinkBankAccount([FromBody] SePayLinkBankAccountRequest request)
		{
			if (!ModelState.IsValid)
			{
				var errors = ModelState.Values
					.SelectMany(v => v.Errors)
					.Select(e => e.ErrorMessage)
					.ToArray();

				return BadRequest(new
				{
					status = "error",
					message = "Invalid request payload.",
					errors
				});
			}

			var result = await _sender.Send(new LinkBankAccountCommand(request));
			return Ok(new
			{
				status = "success",
				message = "Bank account linked successfully",
				data = new
				{
					bankId = result.BankId,
					bankAccountId = result.BankAccountId,
					bankName = result.BankName,
					accountNumber = result.AccountNumber,
					subNumber = result.SubNumber
				}
			});
		}

		[HttpPost("callback")]
		public async Task<ActionResult<SePayTokenResponse>> ExchangeCodeForToken([FromBody] SePayTokenRequest request)
		{
			if (string.IsNullOrEmpty(request.Code))
			{
				throw new BaseException(StatusCodes.Status400BadRequest, "Authorization code is required");
			}

			var tokenResponse = await _sePayService.ExchangeCodeForTokenAsync(request);

			return Ok(tokenResponse);
		}

		[HttpPost("refresh")]
		public async Task<ActionResult<SePayTokenResponse>> RefreshToken([FromQuery] string refreshToken)
		{

			if (string.IsNullOrEmpty(refreshToken))
			{
				throw new BaseException(StatusCodes.Status400BadRequest, "Refresh token is required");
			}

			var tokenResponse = await _sePayService.RefreshTokenAsync(refreshToken);

			return Ok(tokenResponse);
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

			try
			{
				var response = await _sePayService.GetBankAccountsAsync(accessToken, page, limit);
				return Ok(response);
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = ex.Message });
			}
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

		[HttpGet("bank-accounts/{bankAccountId}/sub-accounts")]
		public async Task<IActionResult> GetSubAccounts(int bankAccountId, [FromQuery] int page = 1, [FromQuery] int limit = 20)
		{
			var accessToken = GetAccessTokenFromHeader();
			if (string.IsNullOrEmpty(accessToken))
			{
				throw new BaseException(StatusCodes.Status401Unauthorized, "Access token is required.");
			}

			try
			{
				var response = await _sePayService.GetSubAccountsAsync(accessToken, bankAccountId, page, limit);
				return Ok(response);
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = ex.Message });
			}
		}

		[HttpGet("transactions")]
		public async Task<IActionResult> GetTransactions(
			[FromQuery] int? bankAccountId = null,
			[FromQuery] string? accountNumber = null,
			[FromQuery] string? referenceNumber = null,
			[FromQuery] string? fromDate = null,
			[FromQuery] string? toDate = null,
			[FromQuery] decimal? amountOut = null,
			[FromQuery] decimal? amountIn = null,
			[FromQuery] int page = 1,
			[FromQuery] int limit = 20)
		{
			var accessToken = GetAccessTokenFromHeader();
			if (string.IsNullOrEmpty(accessToken))
			{
				throw new BaseException(StatusCodes.Status401Unauthorized, "Access token is required.");
			}

				var response = await _sePayService.GetTransactionsAsync(
					accessToken,
					bankAccountId,
					accountNumber,
					referenceNumber,
					fromDate,
					toDate,
					amountOut,
					amountIn,
					page,
					limit);
				return Ok(response);
			
		}

		[HttpGet("me")]
		public async Task<IActionResult> GetUserInfo()
		{
			var accessToken = GetAccessTokenFromHeader();
			if (string.IsNullOrEmpty(accessToken))
			{
				throw new BaseException(StatusCodes.Status401Unauthorized, "Access token is required.");
			}

			var response = await _sePayService.GetUserInfoAsync(accessToken);
			return Ok(response);
		}

		[HttpGet("webhooks")]
		public async Task<IActionResult> GetWebhooks(
			[FromQuery] string? webhookUrl = null,
			[FromQuery] string? apiKey = null,
			[FromQuery] int? active = null,
			[FromQuery] int page = 1,
			[FromQuery] int limit = 20)
		{
			var accessToken = GetAccessTokenFromHeader();
			if (string.IsNullOrEmpty(accessToken))
			{
				throw new BaseException(StatusCodes.Status401Unauthorized, "Access token is required.");
			}

			try
			{
				var response = await _sePayService.GetWebhooksAsync(accessToken, webhookUrl, apiKey, active, page, limit);
				return Ok(response);
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = ex.Message });
			}
		}

		[HttpGet("webhooks/{webhookId}")]
		public async Task<IActionResult> GetWebhookDetails(int webhookId)
		{
			var accessToken = GetAccessTokenFromHeader();
			if (string.IsNullOrEmpty(accessToken))
			{
				throw new BaseException(StatusCodes.Status401Unauthorized, "Access token is required.");
			}

			try
			{
				var response = await _sePayService.GetWebhookDetailsAsync(accessToken, webhookId);
				return Ok(response);
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = ex.Message });
			}
		}

		[HttpPost("webhooks")]
		public async Task<IActionResult> CreateWebhook([FromBody] SePayWebhookCreateRequest request)
		{
			var accessToken = GetAccessTokenFromHeader();
			if (string.IsNullOrEmpty(accessToken))
			{
				throw new BaseException(StatusCodes.Status401Unauthorized, "Access token is required.");
			}

			try
			{
				var response = await _sePayService.CreateWebhookAsync(accessToken, request);
				return Ok(new
				{
					status = "success",
					message = string.IsNullOrWhiteSpace(response.Message)
						? "Webhook created successfully"
						: response.Message,
					data = new
					{
						id = response.Id
					}
				});
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = ex.Message });
			}
		}

		[HttpPatch("webhooks/{webhookId}")]
		public async Task<IActionResult> UpdateWebhook(int webhookId, [FromBody] SePayWebhookUpdateRequest request)
		{
			var accessToken = GetAccessTokenFromHeader();
			if (string.IsNullOrEmpty(accessToken))
			{
				throw new BaseException(StatusCodes.Status401Unauthorized, "Access token is required.");
			}

			try
			{
				var response = await _sePayService.UpdateWebhookAsync(accessToken, webhookId, request);
				return Ok(new
				{
					status = "success",
					message = string.IsNullOrWhiteSpace(response.Message)
						? "Webhook updated successfully"
						: response.Message,
					data = new
					{
						id = response.Id
					}
				});
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = ex.Message });
			}
		}

		[HttpDelete("webhooks/{webhookId}")]
		public async Task<IActionResult> DeleteWebhook(int webhookId)
		{
			var accessToken = GetAccessTokenFromHeader();
			if (string.IsNullOrEmpty(accessToken))
			{
				throw new BaseException(StatusCodes.Status401Unauthorized, "Access token is required.");
			}

			try
			{
				var response = await _sePayService.DeleteWebhookAsync(accessToken, webhookId);
				return Ok(new
				{
					status = "success",
					message = string.IsNullOrWhiteSpace(response.Message)
						? "Webhook deleted successfully"
						: response.Message,
					data = new
					{
						id = webhookId
					}
				});
			}
			catch (Exception ex)
			{
				return StatusCode(500, new { message = ex.Message });
			}
		}

	}
}
