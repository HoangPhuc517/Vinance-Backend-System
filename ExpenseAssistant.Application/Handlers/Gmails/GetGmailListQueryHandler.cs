using ExpenseAssistant.Application.DTOs.Responses.Gmail;
using ExpenseAssistant.Application.Queries.Gmails;

namespace ExpenseAssistant.Application.Handlers.Gmails
{
	public class GetGmailListQueryHandler : IRequestHandler<GetGmailListQuery, List<GmailSummaryResponse>>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IUserContextService _userContextService;

		public GetGmailListQueryHandler(IUnitOfWork unitOfWork, IUserContextService userContextService)
		{
			_unitOfWork = unitOfWork;
			_userContextService = userContextService;
		}

		public async Task<List<GmailSummaryResponse>> Handle(GetGmailListQuery request, CancellationToken cancellationToken)
		{
			var userId = _userContextService.GetUserId();
			if (userId == null || userId == Guid.Empty)
			{
				throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
			}

			var gmails = await _unitOfWork.GetRepository<Gmail>()
				.Entities
				.Where(g => g.UserId == userId.Value && !g.DeletedTime.HasValue)
				.Select(g => new GmailSummaryResponse
				{
					Id = g.Id,
					Address = g.Address,
					FullName = g.FullName,
					AvatarUrl = g.AvatarUrl,
					IsActive = g.IsActive
				})
				.ToListAsync(cancellationToken);

			return gmails;
		}
	}
}

