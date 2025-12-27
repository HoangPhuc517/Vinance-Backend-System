using ExpenseAssistant.Application.Queries.SavingGoals;

namespace ExpenseAssistant.Application.Handlers.SavingGoals
{
	public class GetSavingGoalDetailQueryHandler : IRequestHandler<GetSavingGoalDetailQuery, GetSavingGoalDetailResponse>
	{
		private readonly IMapper _mapper;
		private readonly IUnitOfWork _unitOfWork;
		private readonly ILogger<GetSavingGoalDetailQueryHandler> _logger;
		private readonly IUserContextService _userContextService;

		public GetSavingGoalDetailQueryHandler(IMapper mapper, IUnitOfWork unitOfWork, ILogger<GetSavingGoalDetailQueryHandler> logger, IUserContextService userContextService)
		{
			_mapper = mapper;
			_unitOfWork = unitOfWork;
			_logger = logger;
			_userContextService = userContextService;
		}

		public async Task<GetSavingGoalDetailResponse> Handle(GetSavingGoalDetailQuery request, CancellationToken cancellationToken)
		{
			try
			{
				var userId = _userContextService.GetUserId();
				var savingGoal = await _unitOfWork.GetRepository<SavingGoal>().FirstOrDefaultWithIncludesAsync(
					predicate: sg => sg.Id == request.Id && sg.UserId == userId,
					includes: sg => sg.Include(s => s.SavingType).Include(s => s.Transactions)
					)
					?? throw new BaseException(StatusCodes.Status404NotFound, "Không tìm thấy mục tiết kiệm của bạn");
					
				decimal maxAmount = savingGoal.Transactions.Count > 0 ? savingGoal.Transactions.Max(t => t.Amount) : 0;

				int magnitude = (int)Math.Pow(10, Math.Max(0, (int)Math.Floor(Math.Log10((double)maxAmount)) - 2));
				decimal roundedMax = Math.Ceiling(maxAmount / magnitude) * magnitude;

				var dailyTransactions = savingGoal.Transactions
					.GroupBy(t => t.CreatedTime.Date)
					.Select(g => new
					{
						Date = g.Key,
						DailyAmount = g.Sum(t => t.Amount)
					})
					.OrderBy(x => x.Date)
					.ToList();

				var chartValues = new List<ColumnValue>();
				decimal cumulativeSum = 0;

				foreach (var dailyTrans in dailyTransactions)
				{
					cumulativeSum += dailyTrans.DailyAmount;
					chartValues.Add(new ColumnValue
					{
						Label = dailyTrans.Date.ToString("dd/MM/yyyy"),
						TotalSavingAmount = cumulativeSum
					});
				}

				var result = new GetSavingGoalDetailResponse
				{
					Sumaries = _mapper.Map<SavingSumary>(savingGoal),
                    Statistic = new StatisticS
                    {
						MaxAmount = roundedMax,
						ChartValue = chartValues
					}
				};

				result.Sumaries.SavingToday = savingGoal.Transactions.Where(t => t.CreatedTime.Date == DateTimeOffset.UtcNow.Date).Sum(t => t.Amount);

				return result;
			}
			catch
			{
				_logger.LogError("GetSavingGoalDetail: An error occurred while get detail savinggoals of user.");
				throw;
			}
		}
	}
}
