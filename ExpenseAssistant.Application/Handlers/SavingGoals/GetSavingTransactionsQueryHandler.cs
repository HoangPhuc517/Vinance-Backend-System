using ExpenseAssistant.Application.Queries.SavingGoals;

namespace ExpenseAssistant.Application.Handlers.SavingGoals
{
	public class GetSavingTransactionsQueryHandler : IRequestHandler<GetSavingTransactionsQuery, BasePaginatedList<GetSavingTransactionsResponse>>
	{

		private readonly IMapper _mapper;
		private readonly IUnitOfWork _unitOfWork;
		private readonly ILogger<GetSavingTransactionsQueryHandler> _logger;
		private readonly IUserContextService _userContextService;

		public GetSavingTransactionsQueryHandler(IMapper mapper, IUnitOfWork unitOfWork, ILogger<GetSavingTransactionsQueryHandler> logger, IUserContextService userContextService)
		{
			_mapper = mapper;
			_unitOfWork = unitOfWork;
			_logger = logger;
			_userContextService = userContextService;
		}
		public async Task<BasePaginatedList<GetSavingTransactionsResponse>> Handle(GetSavingTransactionsQuery request, CancellationToken cancellationToken)
		{
			try
			{
				var userId = _userContextService.GetUserId();

				var saving = await _unitOfWork.GetRepository<SavingGoal>()
												.Entities
												.FirstOrDefaultAsync(s => s.Id == request.Id && s.UserId == userId) ?? throw new BaseException(StatusCodes.Status404NotFound, "Không tìm thấy phần tiết kiệm này của bạn");

				var filter = request.Filter;
				var fromDate = DateTimeHelper.ParseToUtc(filter.FromDate);
				var toDate = DateTimeHelper.ParseToUtc(filter.ToDate);
				
				var trans = await _unitOfWork.GetRepository<Transaction>().GetPaginationWithIncludesAsync(
					keyword: filter.Keyword,
					predicate: ts => ts.UserId == userId && ts.SavingGoalId == saving.Id &&
						(!fromDate.HasValue || ts.CreatedTime >= fromDate.Value) &&
						(!toDate.HasValue || ts.CreatedTime <= toDate.Value),
					pageIndex: filter.PageIndex,
					pageSize: filter.PageSize,
					orderBy: sg => sg.CreatedTime,
					isDescending: true,
					cancellationToken: cancellationToken);

				return _mapper.Map<BasePaginatedList<GetSavingTransactionsResponse>>(trans);
			}
			catch
			{
				_logger.LogError("GetOwnSavingGoal: An error occurred while get list savinggoals of user.");
				throw;
			}
		}
	}
}
