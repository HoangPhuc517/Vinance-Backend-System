using ExpenseAssistant.Application.Commands.Gmails;

namespace ExpenseAssistant.Application.Handlers.Gmails
{
	public class UpdateGmailIsActiveCommandHandler : IRequestHandler<UpdateGmailIsActiveCommand, bool>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IUserContextService _userContextService;
		private readonly ILogger<UpdateGmailIsActiveCommandHandler> _logger;

		public UpdateGmailIsActiveCommandHandler(
			IUnitOfWork unitOfWork,
			IUserContextService userContextService,
			ILogger<UpdateGmailIsActiveCommandHandler> logger)
		{
			_unitOfWork = unitOfWork;
			_userContextService = userContextService;
			_logger = logger;
		}

		public async Task<bool> Handle(UpdateGmailIsActiveCommand request, CancellationToken cancellationToken)
		{
			var userId = _userContextService.GetUserId();
			if (userId == null || userId == Guid.Empty)
			{
				throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
			}

			var gmail = await _unitOfWork.GetRepository<Gmail>()
				.Entities
				.FirstOrDefaultAsync(g => g.Id == request.GmailId && !g.DeletedTime.HasValue, cancellationToken);

			if (gmail == null)
			{
				throw new BaseException(StatusCodes.Status404NotFound, "Không tìm thấy Gmail đã liên kết.");
			}

			if (gmail.UserId != userId.Value)
			{
				throw new BaseException(StatusCodes.Status403Forbidden, "Bạn không có quyền cập nhật Gmail này.");
			}

			gmail.IsActive = request.IsActive;
			gmail.UpdateModifiedProperties(DateTimeOffset.UtcNow, userId.Value.ToString());

			await _unitOfWork.GetRepository<Gmail>().UpdateAsync(gmail);
			await _unitOfWork.SaveAsync();

			_logger.LogInformation("Gmail {GmailId} IsActive updated to {IsActive} by user {UserId}", 
				request.GmailId, request.IsActive, userId.Value);

			return true;
		}
	}
}

