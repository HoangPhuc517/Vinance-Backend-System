using ExpenseAssistant.Domain.Options;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace ExpenseAssistant.Application.Utils.Implements
{
    public class EstimateCalculatorUltil : IEstimateCalculatorUltil
    {
        private readonly IMemoryCache _cache;
        private readonly List<EstimateCategoriesOptions> _estimateCategoriesOptions;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICategoryUtil _categoryUtil;

        public EstimateCalculatorUltil(IMemoryCache memoryCache, IOptions<List<EstimateCategoriesOptions>> estimateCategoriesOptions, IUnitOfWork unitOfWork, ICategoryUtil categoryUtil)
        {
            _cache = memoryCache;
            _estimateCategoriesOptions = estimateCategoriesOptions.Value;
            _unitOfWork = unitOfWork;
            _categoryUtil = categoryUtil;
        }

        public async Task<Dictionary<int, decimal>> GetEstimate(IUnitOfWork unitOfWork, DateTime now, Guid userId, ICategoryUtil categoryUtil, IMapper map)
        {
            try
            {
                var cacheKey = $"estimate:{userId}:{now:yyyy-MM}";

                if (_cache.TryGetValue(cacheKey, out Dictionary<int, decimal> cached))
                {
                    return cached!;
                }

                var repo = unitOfWork.GetRepository<Transaction>();

                var result = new Dictionary<int, decimal>();

                var lastMonth = now.AddMonths(-1);
                var dayEndLastMonth = DateTime.DaysInMonth(lastMonth.Year, lastMonth.Month);

                var endDate = new DateTimeOffset(lastMonth.Year, lastMonth.Month, dayEndLastMonth, 0, 0, 0, TimeSpan.FromHours(7)).ToUniversalTime();

                var startDate = new DateTimeOffset(now.Year, now.Month, 1, 0, 0, 0, TimeSpan.FromHours(7))
                       .AddMonths(-3).ToUniversalTime();

                var transactions = await repo.Entities
                                            .AsNoTracking()
                                            .Where(t => t.TransactionDate.Date >= startDate.Date
                                                     && t.TransactionDate.Date <= endDate.Date
                                                     && !t.DeletedTime.HasValue
                                                     && t.UserId == userId)
                                            .ToListAsync();
                var cateIdList = transactions.Select(t => t.CategoryId)
                                             .Distinct()
                                             .ToList();
                var categories = await categoryUtil.GetCategoriesAsync(cateIdList, userId);

                var tranMapped = map.Map<List<ExpenseResponse>>(transactions);

                foreach (var trans in tranMapped)
                {
                    if (categories.TryGetValue(trans.Category.Id, out var category))
                    {
                        trans.Category.Name = category.Name;
                        trans.Category.Icon = category.Icon;
                        trans.Category.Type = category.Type;
                    }
                    else
                    {
                        trans.Category.Name = "Không xác định";
                        trans.Category.Icon = null;
                        trans.Category.Type = null;
                    }
                }

                tranMapped = tranMapped.Where(t => t.Category.Type == CategoryType.Expense.ToString())
                                       .ToList();

                var monthNumber = tranMapped.GroupBy(t => new { t.TransactionDate.Year, t.TransactionDate.Month })
                                            .Count();

                var dayInMonth = DateTime.DaysInMonth(now.Year, now.Month);

                for (var i = dayInMonth; i >= 1; i--)
                {
                    var dateI = new DateTimeOffset(now.Year, now.Month, i, 0, 0, 0, TimeSpan.FromHours(7)).ToUniversalTime();

                    var transactionsI = tranMapped.Where(t => t.TransactionDate.Day == dateI.Day)
                                                  .ToList();
                    var simpleSize = transactionsI.GroupBy(t => new { t.TransactionDate.Year, t.TransactionDate.Month })
                                                  .Count();

                    var sum = transactionsI.Sum(_ => _.Amount);

                    var average = simpleSize == 0 ? 0 : (sum / simpleSize);

                    result.Add(i, Math.Round(average, MidpointRounding.AwayFromZero));
                }
                _cache.Set( cacheKey,
                            result,
                            new MemoryCacheEntryOptions
                            {
                                AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(6)
                            }
                        );
                return result;
            }
            catch
            {
                throw;
            }
        }

        public async Task<ExpenseEstimateResponse> EstimateMonthlyExpense(Guid userId)
        {
            ExpenseEstimateResponse results = new ExpenseEstimateResponse();
            List<EstimateCategoriesOptions> baselineCategories = _estimateCategoriesOptions;
            var categoriesList = await _categoryUtil.GetCategoriesByUserIdAsync(userId);
            var targetTime = DateTimeOffset.UtcNow.AddMonths(-7);
            var firstDayOfMonth = new DateTime(
                targetTime.Year,
                targetTime.Month,
                1,
                0, 0, 0,
                DateTimeKind.Unspecified
            );

            var endTarget = new DateTime(
                DateTime.UtcNow.Year,
                DateTime.UtcNow.Month,
                1,
                0, 0, 0,
                DateTimeKind.Unspecified
            );

            var endTargetTime = new DateTimeOffset(endTarget, TimeSpan.FromHours(7)).ToUniversalTime();

            var targetMonth = new DateTimeOffset(firstDayOfMonth, TimeSpan.FromHours(7)).ToUniversalTime();
            var salary = await _unitOfWork.GetRepository<UserProfile>()
                .Entities
                .AsNoTracking()
                .Where(s => s.UserId == userId)
                .Select(s => s.Salary)
                .FirstOrDefaultAsync();

            var parentCategoryList = categoriesList.Where(c => c.Type == CategoryType.Expense.ToString() && c.ParentId == null)
                .ToList();

            foreach (var category in parentCategoryList)
            {
                var childCategoryIds = categoriesList
                    .Where(c => c.ParentId == category.Id)
                    .Select(c => c.Id)
                    .ToList();

                var monthlyTotals = await _unitOfWork
                        .GetRepository<Transaction>()
                        .Entities
                        .AsNoTracking()
                        .Where(t =>
                            t.CategoryId == category.Id || childCategoryIds.Contains(t.CategoryId) &&
                            t.UserId == userId &&
                            t.TransactionDate >= targetMonth &&
                            t.TransactionDate <= endTargetTime &&
                            !t.DeletedTime.HasValue)
                        .GroupBy(t => new
                        {
                            t.TransactionDate.Year,
                            t.TransactionDate.Month
                        })
                        .Select(g => g.Sum(x => x.Amount))
                        .ToListAsync();

                ExpenseEstimateResult estimateCategory = new();

                if (baselineCategories.Find(s => s.Name == category.Name) != null)
                {
                    decimal baselineAmount = (decimal)(baselineCategories.First(s => s.Name == category.Name).PercentageOfIncome) * salary;
                    estimateCategory = monthlyTotals.Count switch
                    {
                        >= 6 => EstimateWithOutlierFilter(monthlyTotals),
                        >= 3 => EstimateWithTrimmedMean(monthlyTotals),
                        _ => EstimateWithBaselineBlend(monthlyTotals, baselineAmount)
                    };
                } else
                {
                    if (monthlyTotals.Count == 0)
                    {
                        continue;
                    }

                    estimateCategory = monthlyTotals.Count switch
                    {
                        >= 6 => EstimateWithOutlierFilter(monthlyTotals),
                        >= 3 => EstimateWithTrimmedMean(monthlyTotals),
                        _ => new ExpenseEstimateResult()
                        {
                            EstimatedAmount = monthlyTotals.Average(),
                            Confidence = EstimateConfidence.Low
                        },
                    };
                }

                estimateCategory.CategoryInfo = new CategoryInfo()
                {
                    Id = category.Id,
                    Name = category.Name,
                    Icon = category.Icon,
                    Type = category.Type
                };

                if (estimateCategory.EstimatedAmount == 0) continue;
                results.EstimateResults.Add(estimateCategory);

                decimal step = 500_000m;

                results.MaxAmount = Math.Max(results.MaxAmount, (Math.Floor(estimateCategory.EstimatedAmount / step) + 1) * step);
            }

            return results;
        }

        public ExpenseEstimateResult EstimateMonthlyExpenseOfCategory(List<decimal> monthlyTotals, decimal baselineAmount)
        {
            // baseline theo categor
            if (monthlyTotals == null || monthlyTotals.Count == 0)
            {
                return new ExpenseEstimateResult()
                {
                    EstimatedAmount = baselineAmount,
                    Confidence = EstimateConfidence.VeryLow
                };
            }

            return monthlyTotals.Count switch
            {
                >= 6 => EstimateWithOutlierFilter(monthlyTotals),
                >= 3 => EstimateWithTrimmedMean(monthlyTotals),
                _ => EstimateWithBaselineBlend(monthlyTotals, baselineAmount)
            };
        }

        private ExpenseEstimateResult EstimateWithOutlierFilter(List<decimal> monthlyTotals)
        {
            var sorted = monthlyTotals.OrderBy(x => x).ToList();

            decimal median = sorted.Count % 2 == 0
                ? (sorted[sorted.Count / 2 - 1] + sorted[sorted.Count / 2]) / 2
                : sorted[sorted.Count / 2];

            var filtered = sorted
                .Where(x => x >= median * 0.5m && x <= median * 1.5m)
                .ToList();

            var estimate = filtered.Any()
                ? filtered.Average()
                : median;

            return new ExpenseEstimateResult()
            {
                EstimatedAmount = Math.Round(estimate, 0),
                Confidence = EstimateConfidence.High
            };
        }

        private ExpenseEstimateResult EstimateWithTrimmedMean(List<decimal> monthlyTotals)
        {
            var sorted = monthlyTotals.OrderBy(x => x).ToList();

            // Nếu đủ >=4 tháng → bỏ min & max
            var trimmed = sorted.Count >= 4
                ? sorted.Skip(1).Take(sorted.Count - 2).ToList()
                : sorted;

            var estimate = trimmed.Average();

            return new ExpenseEstimateResult() 
            {
                EstimatedAmount = Math.Round(estimate, 0),
                Confidence = EstimateConfidence.Medium
            };
        }

        private ExpenseEstimateResult EstimateWithBaselineBlend(List<decimal> monthlyTotals, decimal baselineAmount)
        {
            if (monthlyTotals.Count == 0)
            {
                return new ExpenseEstimateResult()
                {
                    EstimatedAmount = Math.Round(baselineAmount),
                    Confidence = EstimateConfidence.VeryLow
                };
            }
            var userAvg = monthlyTotals.Average();
            // 70% baseline + 30% user data
            var estimate = (baselineAmount * 0.7m) + (userAvg * 0.3m);

            return new ExpenseEstimateResult()
            {
                EstimatedAmount = Math.Round(estimate, 0),
                Confidence = EstimateConfidence.Low
            };
        }
    }
}
