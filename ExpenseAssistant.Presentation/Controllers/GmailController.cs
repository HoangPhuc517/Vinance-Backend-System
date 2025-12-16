using ExpenseAssistant.Application.Commands.Gmails;
using ExpenseAssistant.Application.DTOs.Requests.Gmail;
using ExpenseAssistant.Application.Queries.Gmails;

namespace ExpenseAssistant.Presentation.Controllers
{
	[Route("api/gmail")]
	[ApiController]
	public class GmailController : ControllerBase
	{
		private readonly IGmailScannerService _gmailScannerService;
		private readonly ILogger<GmailController> _logger;
		private readonly IHttpContextAccessor _httpContextAccessor;
		private readonly ISender _sender;
		private readonly IUserContextService _userContextService;

		public GmailController(IGmailScannerService gmailScannerService, ILogger<GmailController> logger,
			IHttpContextAccessor httpContextAccessor, ISender sender, IUserContextService userContextService)
		{
			_gmailScannerService = gmailScannerService;
			_logger = logger;
			_httpContextAccessor = httpContextAccessor;
			_sender = sender;
			_userContextService = userContextService;
		}
	
		[Authorize]
		[HttpGet("link")]
		public async Task<IActionResult> GetOAuthUrl()
		{
			var userId = _userContextService.GetUserId();
			var oauthUrl = await _gmailScannerService.LinkGmailAsync(userId.Value);
			return Ok(new { oauthUrl });
		}

		[AllowAnonymous]
		[HttpGet("callback")]
		public async Task<IActionResult> OAuthCallback([FromQuery] string? code, [FromQuery] string? state, [FromQuery] string? error)
		{
			if (!string.IsNullOrEmpty(error))
			{
				throw new BaseException(StatusCodes.Status400BadRequest, error);
			}
			var httpContext = _httpContextAccessor.HttpContext;
			if (httpContext != null)
			{
				var storedState = httpContext.Session.GetString("Gmail_State");
				if (!string.IsNullOrEmpty(storedState))
				{
					if (string.IsNullOrEmpty(state))
					{
						throw new BaseException(StatusCodes.Status400BadRequest, "Xác thực thất bại. Thiếu tham số state.");
					}

					if (storedState != state)
					{
						throw new BaseException(StatusCodes.Status400BadRequest, "Xác thực không hợp lệ. Vui lòng thử đăng nhập lại.");
					}

					httpContext.Session.Remove("Gmail_State");
				}
				else
				{
					_logger.LogInformation("Không tìm thấy session state. Có thể do cookie phiên không được lưu trong quá trình chuyển hướng OAuth.");
				}
			}

			if (string.IsNullOrEmpty(code))
			{
				_logger.LogWarning("Authorization code is missing");
				throw new BaseException(StatusCodes.Status400BadRequest, "Không nhận được mã xác thực từ Google. Vui lòng thử đăng nhập lại.");
			}

				var command = new CreateGmailCommand(code, state);

				var gmailId = await _sender.Send(command);

				return Ok(gmailId);
		}

		[Authorize]
		[HttpPost("{id}/watch")]
		public async Task<IActionResult> RegisterWatch(Guid id)
		{
			await _gmailScannerService.WatchAsync(id);
			return Ok(new { message = "Đăng ký Gmail watch thành công" });
		}


		[HttpPost("webhook")]
		public IActionResult ReceivePush([FromBody] PubSubPush body)
		{
			var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(body.Message.Data));
			Console.WriteLine("PUSH RECEIVED: " + decoded);

			var command = new ProcessWebhookCommand(decoded);

			_sender.Send(command);

			return Ok(); 
		}

		[Authorize]
		[HttpGet]
		public async Task<IActionResult> GetGmailList()
		{
			var result = await _sender.Send(new GetGmailListQuery());
			return Ok(result);
		}

		[Authorize]
		[HttpGet("{id}/messages")]
		public async Task<IActionResult> GetMessages(Guid id)
		{
			var result = await _sender.Send(new GetGmailMessagesQuery(id));
			return Ok(result);
		}

		[Authorize]
		[HttpGet("message/{id}")]
		public async Task<IActionResult> GetMessageContent(string id)
		{
			var result = await _sender.Send(new GetStoredMessageContentQuery(id));
			return Ok(result);
		}

		[Authorize]
		[HttpPost("{id}/refresh")]
		public async Task<IActionResult> RefreshToken(Guid id)
		{
			var accessToken = await _gmailScannerService.RefreshAccessTokenAsync(id);
			return Ok(new { accessToken });
		}

		[Authorize]
		[HttpDelete("message/{id}")]
		public async Task<IActionResult> DeleteMessage(string id)
		{
			var command = new DeleteGmailMessageCommand(id);
			var result = await _sender.Send(command);
			return Ok(new { message = "Đã xóa thành công." });
		}

		[Authorize]
		[HttpPut("{id}/active")]
		public async Task<IActionResult> UpdateIsActive(Guid id, [FromQuery] UpdateGmailIsActiveRequest request)
		{
			var command = new UpdateGmailIsActiveCommand(id, request.IsActive);
			var result = await _sender.Send(command);
			return Ok(new { message = $"Đã {(request.IsActive ? "kích hoạt" : "tắt")} Gmail thành công." });
		}

	}
}
