using Coravel.Scheduling.Schedule.Helpers;
using ExpenseAssistant.Application.DTOs.Responses.Statistics;
using ExpenseAssistant.Application.Utils.StaticFunction;
using ExpenseAssistant.Domain.Enums.Category;
using Microsoft.Extensions.Caching.Memory;
using System.Net.Http.Json;

namespace ExpenseAssistant.Infrastructure.Services
{
    public class ForecastService : IForecastService
    {
        private readonly IMemoryCache _cache;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICategoryUtil _categoryLookupService;
        private readonly ILogger<ForecastService> _logger;
        private readonly HttpClient _httpClient;
        private readonly AiModuleOptions _aiModuleOptions;
        private const string CachePrefix = "FORECAST_";

        public ForecastService(
            IUnitOfWork unitOfWork,
            ILogger<ForecastService> logger,
            IMemoryCache memoryCache,
            ICategoryUtil categoryUtil,
            HttpClient httpClient,
            IOptions<AiModuleOptions> aiModuleOptions)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _cache = memoryCache;
            _categoryLookupService = categoryUtil;
            _httpClient = httpClient;
            _aiModuleOptions = aiModuleOptions.Value;
        }

        public async Task<List<ForecastResponse>> GetForecastForUser(Guid userId)
        {
            var cacheKey = CachePrefix + userId.ToString();

            try
            {
                // Kiểm tra cache trước
                if (_cache.TryGetValue(cacheKey, out List<ForecastResponse>? forecatsCache))
                {
                    _logger.LogInformation("Returning forecast from cache for userId: {userId}", userId);
                    return forecatsCache!;
                }

                // Nếu không có cache, tính toán mới
                return await ComputeAndCacheForecast(userId);
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {error}", ex.ErrorMessage);
                return new List<ForecastResponse>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error computing forecast for userId: {userId}", userId);
                return new List<ForecastResponse>();
            }
        }

        public async Task UpdateForecastForUser(Guid userId)
        {
            var cacheKey = CachePrefix + userId.ToString();

            try
            {
                // Xóa cache cũ
                _cache.Remove(cacheKey);
                _logger.LogInformation("Removed cache for userId: {userId}", userId);

                // Tính toán lại và cache
                await ComputeAndCacheForecast(userId);
                _logger.LogInformation("Updated forecast for userId: {userId}", userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating forecast for userId: {userId}", userId);
            }
        }

        /// <summary>
        /// Method chung để tính toán forecast và lưu vào cache
        /// </summary>
        private async Task<List<ForecastResponse>> ComputeAndCacheForecast(Guid userId)
        {
            var result = new List<ForecastResponse>();
            var cacheKey = CachePrefix + userId.ToString();

            // Tính cache expiration time (end of day)
            var now = DateTime.UtcNow;
            var nowNew = new DateTimeOffset(now.Year, now.Month, now.Day, 0, 0, 0, TimeSpan.Zero);
            var nowParser = DateTimeHelper.ParseToUtc(nowNew.ToString("dd/MM/yyyy"));
            var dayOfMonth = DateTime.DaysInMonth(now.Year, now.Month);
            var timeMonth = new DateTimeOffset(now.Year, now.Month, dayOfMonth, 0, 0, 0, TimeSpan.Zero);
            var cacheOptions = new MemoryCacheEntryOptions().SetAbsoluteExpiration(timeMonth.AddDays(1).AddSeconds(-1));

            // 1. Lấy danh sách category đủ điều kiện
            var categoryIdList = await _unitOfWork.GetRepository<Transaction>()
                                                  .Entities
                                                  .AsNoTracking()
                                                  .Where(t => t.UserId == userId && !t.DeletedTime.HasValue)
                                                  .GroupBy(t => t.CategoryId)
                                                  .Where(g => g.Select(t => t.TransactionDate)
                                                              .Distinct()
                                                              .Count() >= 5)
                                                  .Select(g => g.Key)
                                                  .ToListAsync(CancellationToken.None);

            if (!categoryIdList.Any())
            {
                _logger.LogWarning("userId: {userId} is not eligible to make a prediction.", userId);
                return result;
            }

            // 2. Lấy thông tin categories
            var categoryList = await _categoryLookupService.GetCategoriesAsync(categoryIdList, userId);

            if (!categoryList.Any())
            {
                _logger.LogWarning("CategoryUtil not found categories for userId: {userId}", userId);
                return result;
            }

            // 3. Lọc chỉ lấy Expense categories
            var listOfCategoryForecast = categoryList
                .Where(c => c.Value.Type == CategoryType.Expense.ToString())
                .ToDictionary(c => c.Key, c => c.Value);

            if (!listOfCategoryForecast.Any())
            {
                _logger.LogWarning("No EXPENSE categories found for forecasting for userId: {userId}", userId);
                return result;
            }

            // 4. Lấy transaction history cho từng category
            var listDateFrame = await ParseDateFrame(listOfCategoryForecast.Keys.ToList(), userId);

            // 5. Gọi Python API cho từng category
            foreach (var categoryData in listDateFrame)
            {
                var requestData = categoryData.TransactionHistories
                    .Select(t => new
                    {
                        date = t.Date.ToString("yyyy-MM-dd"),
                        amount = t.TotalAmount
                    })
                    .ToList();

                var forecastAmount = await CallPythonForecastApi(requestData);

                result.Add(new ForecastResponse
                {
                    CategoryId = categoryData.CategoryId,
                    ForecastAmount = forecastAmount,
                });
            }

            // 6. Lưu vào cache nếu có kết quả
            if (result.Any())
            {
                _cache.Set(cacheKey, result, cacheOptions);
                _logger.LogInformation("Cached forecast for userId: {userId} with {count} categories", userId, result.Count);
            }

            return result;
        }

        private async Task<List<CategoryForecast>> ParseDateFrame(List<Guid> categoryId, Guid userId)
        {
            var result = new List<CategoryForecast>();

            foreach (var cateId in categoryId)
            {
                var transactionList = await _unitOfWork.GetRepository<Transaction>()
                                        .Entities
                                        .AsNoTracking()
                                        .Where(t => t.UserId == userId
                                                && t.CategoryId == cateId
                                                && !t.DeletedTime.HasValue)
                                        .GroupBy(t => t.TransactionDate.Date)
                                        .Select(g => new TransactionHistoryForecast
                                        {
                                            Date = g.Key,
                                            TotalAmount = g.Sum(t => t.Amount)
                                        })
                                        .OrderBy(t => t.Date)
                                        .ToListAsync(default);

                result.Add(new CategoryForecast
                {
                    CategoryId = cateId,
                    TransactionHistories = transactionList
                });
            }

            return result;
        }

        /// <summary>
        /// Gọi Python Forecast API
        /// </summary>
        private async Task<decimal> CallPythonForecastApi(object requestData)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync(_aiModuleOptions.ForecastUrl, requestData);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogWarning(
                        "Python Forecast API returned status: {Status}, Error: {Error}",
                        response.StatusCode,
                        errorContent);
                    return 0;
                }

                var forecastAmount = await response.Content.ReadFromJsonAsync<decimal>();
                return forecastAmount;
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Connection error to Python Forecast API at {Url}", _aiModuleOptions.ForecastUrl);
                return 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling Python Forecast API");
                return 0;
            }
        }
    }
}