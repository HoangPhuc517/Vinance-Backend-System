
using ExpenseAssistant.Application.Utils.Interface;
using ExpenseAssistant.Domain.Enums.SavingGoal;

namespace ExpenseAssistant.Application.Handlers.Statisticss
{
    public class HomeStatisticQueryHandler : IRequestHandler<HomeStatisticQuery, HomeStatisticResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;
        private readonly ILogger<HomeStatisticQueryHandler> _logger;
        private readonly IMapper _mapper;
        private readonly ICategoryUtil _categoryUtil;

        public HomeStatisticQueryHandler(
            IUnitOfWork unitOfWork,
            IUserContextService userContextService,
            ILogger<HomeStatisticQueryHandler> logger,
            IMapper mapper,
            ICategoryUtil categoryUtil)
        {
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
            _logger = logger;
            _mapper = mapper;
            _categoryUtil = categoryUtil;
        }

        public async Task<HomeStatisticResponse> Handle(HomeStatisticQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = _userContextService.GetUserId();
                if (userId == null || Guid.Empty.Equals(userId))
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

                var result = new HomeStatisticResponse();

                var now = DateTime.Now;

                result.TotalBalance = await _unitOfWork.GetRepository<User>()
                    .Entities
                    .AsNoTracking()
                    .Where(a => a.Id == userId && !a.DeletedTime.HasValue)
                    .Select(a => a.Balance)
                    .FirstOrDefaultAsync(cancellationToken);

                var savingList = await _unitOfWork.GetRepository<SavingGoal>()
                    .Entities
                    .Include(sg => sg.SavingType)
                    .AsNoTracking()
                    .Where(sg => sg.UserId == userId 
                              && !sg.DeletedTime.HasValue
                              && sg.Status == SavingGoalStatus.Active.ToString())
                    .ToListAsync(cancellationToken);

                result.SavingGoals = _mapper.Map<List<SavingGoalRender>>(savingList);

                var nowOffset = new DateTimeOffset(now.Year, now.Month, now.Day, 0, 0, 0, TimeSpan.FromHours(7)).ToUniversalTime();

                foreach (var saving in result.SavingGoals)
                {
                    decimal savingToday = 0;
                    savingToday = await _unitOfWork.GetRepository<Transaction>()
                                              .Entities
                                              .AsNoTracking()
                                              .Where(t => t.SavingGoalId == saving.Id
                                                       && t.TransactionDate.Date == nowOffset.Date)
                                              .SumAsync(t => t.Amount, cancellationToken);
                    saving.SavingToday = savingToday;
                }

                var transactionList = await _unitOfWork.GetRepository<Transaction>()
                    .Entities
                    .AsNoTracking()
                    .Where(t => t.UserId == userId
                             && t.TransactionDate.Day <= nowOffset.Day
                             && t.TransactionDate.Month == nowOffset.Month
                             && t.TransactionDate.Year == nowOffset.Year
                             && !t.DeletedTime.HasValue )
                    .ToListAsync(cancellationToken);

                var expenses = _mapper.Map<List<ExpenseResponse>>(transactionList);

                var cateIdList = expenses.Select(t => t.Category.Id).ToList();

                var categories = await _categoryUtil.GetCategoriesAsync(cateIdList, userId);

                foreach (var expense in expenses)
                {
                    if (categories.TryGetValue(expense.Category.Id, out var category))
                    {
                        expense.Category.Name = category.Name;
                        expense.Category.Icon = category.Icon;
                        expense.Category.Type = category.Type;
                    }
                    else
                    {
                        expense.Category.Name = "Không xác định";
                        expense.Category.Icon = null;
                        expense.Category.Type = null;
                    }
                }

                result.IncomeThisMonth = expenses
                    .Where(e => e.Category.Type == CategoryType.Income.ToString())
                    .Sum(e => e.Amount);
                result.ExpenseThisMonth = expenses
                    .Where(e => e.Category.Type == CategoryType.Expense.ToString()
                             || e.Category.Type == CategoryType.Saving.ToString())
                    .Sum(e => e.Amount);

                result.CategoriesTops = expenses
                    .GroupBy(e => e.Category.Id)
                    .Select(e => new CategoriesTop
                    {
                        Id = e.Key,
                        Name = e.FirstOrDefault().Category.Name,
                        Icon = e.FirstOrDefault().Category.Icon,
                        Type = e.FirstOrDefault().Category.Type,
                        TotalAmount = e.Sum(x => x.Amount)
                    })
                    .OrderByDescending(x => x.TotalAmount)
                    .Take(3) 
                    .ToList();

                result.ExpenseResponses = expenses
                    .OrderByDescending(e => e.TransactionDate)
                    .Take(3)
                    .ToList();

                for (int i = 1; i <= now.Day; i++)
                {
                    var DateI = new DateTimeOffset(now.Year, now.Month, i, 0, 0, 0, TimeSpan.FromHours(7)).ToUniversalTime();
                    var periodOfDate = new PeriodOfDate
                    {
                        Index = i,
                        Date = DateI,
                        Income = expenses
                            .Where(e => e.TransactionDate.Date == DateI.Date 
                                     && e.Category.Type == CategoryType.Income.ToString())
                            .Sum(e => e.Amount),
                        Expense = expenses
                            .Where(e => e.TransactionDate.Date == DateI.Date 
                                     && (e.Category.Type == CategoryType.Expense.ToString()
                                      || e.Category.Type == CategoryType.Saving.ToString()))
                            .Sum(e => e.Amount),
                    };
                    result.Chart.Add(periodOfDate);
                }

                return result;
            }
            catch (BaseException ex)
            {
                _logger.LogWarning( ex, "MESSAGE: {Message}", ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError( ex, "An error occurred while processing HomeStatisticQuery.");
                throw;
            }
        }
    }
}
