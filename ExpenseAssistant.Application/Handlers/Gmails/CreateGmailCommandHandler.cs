using ExpenseAssistant.Application.Commands.Gmails;
using ExpenseAssistant.Domain.Entities;

namespace ExpenseAssistant.Application.Handlers.Gmails
{
	public class CreateGmailCommandHandler : IRequestHandler<CreateGmailCommand, Guid>
	{
		private readonly ILogger<CreateGmailCommandHandler> _logger;
		private readonly IUnitOfWork _unitOfWork;
		private readonly IGmailScannerService _gmailScannerService;

		public CreateGmailCommandHandler(
			ILogger<CreateGmailCommandHandler> logger,
			IUnitOfWork unitOfWork,
			IGmailScannerService gmailScannerService)
		{
			_logger = logger;
			_unitOfWork = unitOfWork;
			_gmailScannerService = gmailScannerService;
		}

		public async Task<Guid> Handle(CreateGmailCommand request, CancellationToken cancellationToken)
		{
			_unitOfWork.BeginTransaction();
			try
			{
				var userId = _gmailScannerService.DecodeUserIdFromState(request.State);
				if (userId == null || userId == Guid.Empty)
				{
					throw new BaseException(StatusCodes.Status400BadRequest, "Không thể xác định người dùng từ tham số state. Vui lòng thử lại.");
				}

				var tokenResponse = await _gmailScannerService.ExchangeCodeForTokenAsync(request.Code, request.State);

				var userProfile = await _gmailScannerService.GetUserProfileAsync(tokenResponse.AccessToken);

				var existingGmail = await _unitOfWork.GetRepository<Gmail>()
					.Entities
					.FirstOrDefaultAsync(
						g => g.UserId == userId.Value && g.Address == userProfile.Email,
						cancellationToken);

				if (existingGmail != null)
				{
					existingGmail.AccessToken = tokenResponse.AccessToken;
					existingGmail.RefreshToken = tokenResponse.RefreshToken;
					existingGmail.TokenExpiry = DateTimeOffset.UtcNow.AddSeconds(tokenResponse.ExpiresIn);
					existingGmail.FullName = userProfile.Name;
					existingGmail.AvatarUrl = userProfile.Picture;
					existingGmail.IsActive = true;
					existingGmail.LastUpdatedTime = DateTimeOffset.UtcNow;

					await _unitOfWork.GetRepository<Gmail>().UpdateAsync(existingGmail);
					await _unitOfWork.SaveAsync();
					_unitOfWork.CommitTransaction();
					return existingGmail.Id;
				}

				var gmail = new Gmail
				{
					Address = userProfile.Email,
					FullName = userProfile.Name,
					AvatarUrl = userProfile.Picture,
					AccessToken = tokenResponse.AccessToken,
					RefreshToken = tokenResponse.RefreshToken,
					TokenExpiry = DateTimeOffset.UtcNow.AddSeconds(tokenResponse.ExpiresIn),
					IsActive = true,
					UserId = userId.Value,
				};

				await _unitOfWork.GetRepository<Gmail>().InsertAsync(gmail);

				await _gmailScannerService.WatchAsync(gmail.Id);
				await _unitOfWork.SaveAsync();
				_unitOfWork.CommitTransaction();
				return gmail.Id;
			}
			catch
			{
				_unitOfWork.RollBack();
				_logger.LogWarning("Có lỗi xảy ra trong quá trình liên kết gmail.");
				throw;
			}
		}
	}
}