using ExpenseAssistant.Application.DTOs.Responses.Gmail;
using ExpenseAssistant.Application.Queries.Gmails;

namespace ExpenseAssistant.Application.Handlers.Gmails
{
	public class GetStoredMessageContentQueryHandler : IRequestHandler<GetStoredMessageContentQuery, GmailMessageContentResponse>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IUserContextService _userContextService;
		private readonly IGmailScannerService _gmailScannerService;

		public GetStoredMessageContentQueryHandler(
			IUnitOfWork unitOfWork,
			IUserContextService userContextService,
			IGmailScannerService gmailScannerService)
		{
			_unitOfWork = unitOfWork;
			_userContextService = userContextService;
			_gmailScannerService = gmailScannerService;
		}

		public async Task<GmailMessageContentResponse> Handle(GetStoredMessageContentQuery request, CancellationToken cancellationToken)
		{
			var userId = _userContextService.GetUserId();

			var message = await _unitOfWork.GetRepository<GmailMessage>()
				.Entities
				.Include(m => m.Gmail)
				.FirstOrDefaultAsync(m => m.messageId == request.MessageId && m.Gmail.IsActive, cancellationToken);

			if (message == null)
			{
				throw new BaseException(StatusCodes.Status404NotFound, "Không tìm thấy email.");
			}

			if (message.Gmail.UserId != userId.Value)
			{
				throw new BaseException(StatusCodes.Status403Forbidden, "Bạn không có quyền xem email này.");
			}

			var content = await _gmailScannerService.GetMessageContentAsync(message.GmailId, request.MessageId);

			return new GmailMessageContentResponse
			{
				Subject = message.Subject,
				From = message.From,
				Html = content.Html
			};
		}
	}
}

