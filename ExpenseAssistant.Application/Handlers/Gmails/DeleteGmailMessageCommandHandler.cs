using ExpenseAssistant.Application.Commands.Gmails;

namespace ExpenseAssistant.Application.Handlers.Gmails
{
	public class DeleteGmailMessageCommandHandler : IRequestHandler<DeleteGmailMessageCommand, bool>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IUserContextService _userContextService;
		private readonly ILogger<DeleteGmailMessageCommandHandler> _logger;

		public DeleteGmailMessageCommandHandler(
			IUnitOfWork unitOfWork,
			IUserContextService userContextService,
			ILogger<DeleteGmailMessageCommandHandler> logger)
		{
			_unitOfWork = unitOfWork;
			_userContextService = userContextService;
			_logger = logger;
		}

		public async Task<bool> Handle(DeleteGmailMessageCommand request, CancellationToken cancellationToken)
		{
			var userId = _userContextService.GetUserId();
			
			var message = await _unitOfWork.GetRepository<GmailMessage>()
				.Entities
				.Include(m => m.Gmail)
				.FirstOrDefaultAsync(m => m.messageId == request.MessageId, cancellationToken);

			if (message == null)
			{
				throw new BaseException(StatusCodes.Status404NotFound, "Không tìm thấy email.");
			}

			if (message.Gmail.UserId != userId.Value)
			{
				throw new BaseException(StatusCodes.Status403Forbidden, "Bạn không có quyền xóa email này.");
			}

			await _unitOfWork.GetRepository<GmailMessage>().DeleteAsync(message.Id);
			await _unitOfWork.SaveAsync();

			_logger.LogInformation("Gmail message {MessageId} deleted by user {UserId}", request.MessageId, userId.Value);

			return true;
		}
	}
}

