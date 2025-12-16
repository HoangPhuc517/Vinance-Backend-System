using ExpenseAssistant.Application.DTOs.Responses.Gmail;
using ExpenseAssistant.Application.Queries.Gmails;

namespace ExpenseAssistant.Application.Handlers.Gmails
{
	public class GetGmailMessagesQueryHandler : IRequestHandler<GetGmailMessagesQuery, List<GmailMessageListItemResponse>>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IUserContextService _userContextService;

		public GetGmailMessagesQueryHandler(IUnitOfWork unitOfWork, IUserContextService userContextService)
		{
			_unitOfWork = unitOfWork;
			_userContextService = userContextService;
		}

		public async Task<List<GmailMessageListItemResponse>> Handle(GetGmailMessagesQuery request, CancellationToken cancellationToken)
		{
			var userId = _userContextService.GetUserId();
			if (userId == null || userId == Guid.Empty)
			{
				throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
			}

			// Verify gmail belongs to user
			var gmail = await _unitOfWork.GetRepository<Gmail>()
				.Entities.FirstOrDefaultAsync(g => g.Id == request.GmailId && g.UserId == userId.Value && g.IsActive && !g.DeletedTime.HasValue, cancellationToken);

			if (gmail == null)
			{
				throw new BaseException(StatusCodes.Status404NotFound, "Không tìm thấy Gmail hoặc bạn không có quyền.");
			}

			var messageData = await _unitOfWork.GetRepository<GmailMessage>()
				.Entities
				.Where(m => m.GmailId == request.GmailId)
				.OrderByDescending(m => m.CreatedTime)
				.Select(m => new
				{
					m.Subject,
					m.From,
					m.TransactionDate,
					m.messageId,
					m.Amount,
					m.Note,
					m.CategoryId
				})
				.ToListAsync(cancellationToken);

			// Lấy danh sách category cần map
			var categoryIds = messageData
				.Where(m => m.CategoryId.HasValue)
				.Select(m => m.CategoryId!.Value)
				.Distinct()
				.ToList();

			var defaultCategories = new List<DefaultCategory>();
			var personalCategories = new List<PersonalCategory>();

			if (categoryIds.Count > 0)
			{
				defaultCategories = await _unitOfWork.GetRepository<DefaultCategory>()
					.Entities
					.Where(c => categoryIds.Contains(c.Id))
					.ToListAsync(cancellationToken);

				personalCategories = await _unitOfWork.GetRepository<PersonalCategory>()
					.Entities
					.Where(c => categoryIds.Contains(c.Id))
					.ToListAsync(cancellationToken);
			}

			var results = new List<GmailMessageListItemResponse>();

			foreach (var m in messageData)
			{
				GmailMessageCategoryResponse? category = null;

				if (m.CategoryId.HasValue)
				{
					var defCat = defaultCategories.FirstOrDefault(c => c.Id == m.CategoryId.Value);
					if (defCat != null)
					{
						category = new GmailMessageCategoryResponse
						{
							Id = defCat.Id,
							Name = defCat.Name,
							Icon = defCat.Icon,
							Type = defCat.Type
						};
					}
					else
					{
						var perCat = personalCategories.FirstOrDefault(c => c.Id == m.CategoryId.Value);
						if (perCat != null)
						{
							category = new GmailMessageCategoryResponse
							{
								Id = perCat.Id,
								Name = perCat.Name,
								Icon = perCat.Icon,
								Type = perCat.Type
							};
						}
					}
				}

				results.Add(new GmailMessageListItemResponse
				{
					Subject = m.Subject,
					From = m.From,
					TransactionDate = m.TransactionDate,
					MessageId = m.messageId,
					Amount = m.Amount,
					Note = m.Note,
					Category = category
				});
			}

			return results;
		}
	}
}

