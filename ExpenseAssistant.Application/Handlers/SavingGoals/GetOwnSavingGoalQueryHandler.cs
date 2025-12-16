using ExpenseAssistant.Application.Queries.SavingGoals;

namespace ExpenseAssistant.Application.Handlers.SavingGoals
{
	public class GetOwnSavingGoalQueryHandler : IRequestHandler<GetOwnSavingGoalQuery, BasePaginatedList<GetOwnSavingGoalResponse>>
	{

		private readonly IMapper _mapper;
		private readonly IUnitOfWork _unitOfWork;
		private readonly ILogger<GetOwnSavingGoalQueryHandler> _logger;
		private readonly IUserContextService _userContextService;
		public GetOwnSavingGoalQueryHandler(IMapper mapper, IUnitOfWork unitOfWork, ILogger<GetOwnSavingGoalQueryHandler> logger, IUserContextService userContextService)
		{
			_mapper = mapper;
			_unitOfWork = unitOfWork;
			_logger = logger;
			_userContextService = userContextService;
		}

		public async Task<BasePaginatedList<GetOwnSavingGoalResponse>> Handle(GetOwnSavingGoalQuery request, CancellationToken cancellationToken)
		{
			try
			{
				var userId = _userContextService.GetUserId();


				var filter = request.Filter;
				var now = DateTimeHelper.ParseToUtc(DateTimeOffset.UtcNow.ToString("dd/MM/yyyy"));
				var savingGoals = await _unitOfWork.GetRepository<SavingGoal>().GetPaginationWithIncludesAsync(
					predicate: sg => sg.UserId == userId 
						&& (filter.TimeType == null 
							|| (filter.TimeType == TimeType.Current && sg.EndDate > now!.Value)
							|| (filter.TimeType == TimeType.Past && sg.EndDate < now!.Value))
						&& (filter.Status == null || sg.Status == filter.Status.ToString()),
					includes: sg => sg.Include(s => s.SavingType).Include(s => s.Wallet).ThenInclude(w => w.Bank),
					pageIndex: filter.PageIndex,
					pageSize: filter.PageSize,
					orderBy: sg => sg.CreatedTime,
					isDescending: true,
					cancellationToken: cancellationToken);

				return  _mapper.Map<BasePaginatedList<GetOwnSavingGoalResponse>>(savingGoals);
			}
			catch
			{
				_logger.LogError("GetOwnSavingGoal: An error occurred while get list savinggoals of user.");
				throw;
			}
		}
	}
}
