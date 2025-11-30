
using Microsoft.Extensions.Caching.Memory;

namespace ExpenseAssistant.Application.Utils.Implements
{
    public class EstimateCalculatorUltil : IEstimateCalculatorUltil
    {
        private readonly IMemoryCache _cache;

        public EstimateCalculatorUltil(IMemoryCache memoryCache)
        {
            _cache = memoryCache;
        }

        public async Task<Dictionary<int, decimal>> GetEstimate(IUnitOfWork unitOfWork, DateTime now, Guid userId, ICategoryUtil categoryUtil, IMapper map)
        {
            try
            {
                var cacheKey = $"estimate:{userId}:{now:yyyy-MM}";

                if (_cache.TryGetValue(cacheKey, out Dictionary<int, decimal> cached))
                {
                    return cached;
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

                tranMapped = tranMapped.Where(t => t.Category.Type == CategoryType.Expense.ToString()
                                                || t.Category.Type == CategoryType.Saving.ToString())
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
    }
}
