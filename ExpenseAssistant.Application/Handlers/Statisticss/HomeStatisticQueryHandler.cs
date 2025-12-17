namespace ExpenseAssistant.Application.Handlers.Statisticss
{
    public class HomeStatisticQueryHandler : IRequestHandler<HomeStatisticQuery, HomeStatisticResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;
        private readonly ILogger<HomeStatisticQueryHandler> _logger;
        private readonly IMapper _mapper;
        private readonly ICategoryUtil _categoryUtil;
        private readonly IEstimateCalculatorUltil _estimation;

        public HomeStatisticQueryHandler(
            IUnitOfWork unitOfWork,
            IUserContextService userContextService,
            ILogger<HomeStatisticQueryHandler> logger,
            IMapper mapper,
            ICategoryUtil categoryUtil,
            IEstimateCalculatorUltil estimation)
        {
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
            _logger = logger;
            _mapper = mapper;
            _categoryUtil = categoryUtil;
            _estimation = estimation;
        }

        public async Task<HomeStatisticResponse> Handle(HomeStatisticQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = _userContextService.GetUserId();
                if (userId == null || Guid.Empty.Equals(userId))
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

                var result = new HomeStatisticResponse();

                var now = DateTime.UtcNow;

                result.TotalBalance = await _unitOfWork.GetRepository<Wallet>()
                    .Entities
                    .AsNoTracking()
                    .Where(a => a.UserId == userId 
                            && !a.DeletedTime.HasValue)
                    .Select(a => a.Balance)
                    .SumAsync(cancellationToken);

                var savingList = await _unitOfWork.GetRepository<SavingGoal>()
                    .Entities
                    .Include(sg => sg.SavingType)
                    .AsNoTracking()
                    .Where(sg => sg.UserId == userId 
                              && !sg.DeletedTime.HasValue
                              && sg.Status == SavingGoalStatus.Active.ToString())
                    .ToListAsync(cancellationToken);

                result.SavingGoals = _mapper.Map<List<SavingGoalRender>>(savingList);

                var nowOffset = new DateTimeOffset(now.Year, now.Month, now.Day, 0, 0, 0, TimeSpan.FromHours(0)).ToUniversalTime();

                var startDay = new DateTimeOffset(now.Year, now.Month, 1, 0, 0, 0, TimeSpan.FromHours(0)).ToUniversalTime().AddDays(-1);
                var endDay = new DateTimeOffset(now.Year, now.Month, DateTime.DaysInMonth(now.Year, now.Month), 0, 0, 0, TimeSpan.FromHours(0)).ToUniversalTime().AddDays(-1);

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
                             && t.TransactionDate.Date >= startDay.Date
                             && t.TransactionDate.Date <= endDay.Date
                             && !t.DeletedTime.HasValue )
                    .ToListAsync(cancellationToken);

                var expenses = _mapper.Map<List<ExpenseResponse>>(transactionList);

                var cateIdList = expenses.Select(t => t.Category.Id)
                                         .Distinct()
                                         .ToList();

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
                    .Where(e => e.Category.Type == CategoryType.Expense.ToString()
                             || e.Category.Type == CategoryType.Saving.ToString())
                    .GroupBy(e => e.Category.Id)
                    .Select(e => new CategoriesTop
                    {
                        Id = e.Key,
                        Name = e.FirstOrDefault()?.Category?.Name ?? string.Empty,
                        Icon = e.FirstOrDefault()?.Category?.Icon,
                        Type = e.FirstOrDefault()?.Category?.Type,
                        TotalAmount = e.Sum(x => x.Amount)
                    })
                    .OrderByDescending(x => x.TotalAmount)
                    .Take(3) 
                    .ToList();

                var tranTopEntity = await _unitOfWork.GetRepository<Transaction>()
                                         .Entities
                                         .AsNoTracking()
                                         .Where(t => t.TransactionDate.Date <= nowOffset.Date
                                                  && t.UserId == userId
                                                  && !t.DeletedTime.HasValue)
                                         .OrderByDescending(t => t.TransactionDate)
                                         .Take(3)
                                         .ToListAsync(cancellationToken);

                var tranTop = _mapper.Map<List<ExpenseResponse>>(tranTopEntity);

                var listCateIdOfTranTop = tranTopEntity.Select(t => t.CategoryId).ToList();

                var cateOfTranTop = await _categoryUtil.GetCategoriesAsync(listCateIdOfTranTop, userId);

                foreach (var t in tranTop)
                {
                    if (cateOfTranTop.TryGetValue(t.Category.Id, out var category))
                    {
                        t.Category.Name = category.Name;
                        t.Category.Icon = category.Icon;
                        t.Category.Type = category.Type;
                    }
                    else
                    {
                        t.Category.Name = "Không xác định";
                        t.Category.Icon = null;
                        t.Category.Type = null;
                    }
                }


                result.ExpenseResponses = tranTop;

                var estimateDates = await _estimation.GetEstimate(_unitOfWork, now, userId.Value, _categoryUtil, _mapper);

                decimal dataOfIncome = 0;
                decimal dataOfExpense = 0;
                decimal dateOfEstimate = 0;

                for (int i = 1; i <= DateTime.DaysInMonth(now.Year, now.Month); i++)
                {
                    
                    var DateI = new DateTimeOffset(now.Year, now.Month, i, 0, 0, 0, TimeSpan.FromHours(7)).ToUniversalTime();

                    var income = expenses
                            .Where(e => e.TransactionDate.Date == DateI.Date
                                     && e.Category.Type == CategoryType.Income.ToString())
                            .Sum(e => e.Amount);
                    var expense = expenses
                            .Where(e => e.TransactionDate.Date == DateI.Date
                                     && (e.Category.Type == CategoryType.Expense.ToString()
                                      || e.Category.Type == CategoryType.Saving.ToString()))
                            .Sum(e => e.Amount);

                    estimateDates.TryGetValue(i, out decimal estimateI);

                    var periodOfDate = new PeriodOfDate
                    {
                        Index = i,
                        Date = DateI,
                        Income = income,
                        DataOfIncome = dataOfIncome += income,
                        Expense = expense,
                        DataOfExpense = dataOfExpense += expense,  
                        Estimate = estimateI,
                        DataOfEstimate = dateOfEstimate += estimateI
                    };
                    result.Chart.Add(periodOfDate);
                }

                result.MaxAmount = new[]
                {
                    result.Chart.Max(c => c.DataOfIncome),
                    result.Chart.Max(c => c.DataOfExpense),
                    result.Chart.Max(c => c.DataOfEstimate)
                }.Max();

                var walletCash = await _unitOfWork.GetRepository<Wallet>()
                    .Entities
                    .Include(w => w.WalletType)
                    .AsNoTracking()
                    .Where(w => w.UserId == userId
                             && !w.DeletedTime.HasValue
                             && w.WalletType.Code == WalletTypeCodeEnum.CASH.ToString())
                    .FirstOrDefaultAsync(cancellationToken);

                result.WalletCash = _mapper.Map<WalletResponse>(walletCash);

                return result;
            }
            catch (BaseException ex)
            {
                _logger.LogWarning( ex, "MESSAGE: {GmailMessage}", ex.Message);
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
