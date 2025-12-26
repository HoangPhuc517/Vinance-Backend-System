namespace ExpenseAssistant.Application.Background
{
    public class TransactionBackgroundJob
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<TransactionBackgroundJob> _logger;

        public TransactionBackgroundJob(
            IServiceScopeFactory scopeFactory,
            ILogger<TransactionBackgroundJob> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        public async Task HandleAsync(TransactionCreatedEvent notification)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();

                var budgetUtil = scope.ServiceProvider.GetRequiredService<IBudgetUtil>();
                var savingGoalUtil = scope.ServiceProvider.GetRequiredService<ISavingGoalUtil>();
                var fcmService = scope.ServiceProvider.GetRequiredService<IFirebaseService>();

                // ===== Budget =====
                var (tokens, messages) = await budgetUtil.CheckBudgetAsync(notification);

                foreach (var token in tokens)
                    foreach (var msg in messages)
                    {
                        await fcmService.SendNotificationAsync(
                            token,
                            "Cảnh báo ngân sách",
                            msg.Value,
                            new Dictionary<string, string>
                            {
                                ["budgetId"] = msg.Key.ToString()
                            });
                    }

                // ===== Saving Goal =====
                var (savingTokens, savingMessages) =
                    await savingGoalUtil.CheckSavingGoalAsync(notification);

                foreach (var token in savingTokens)
                    foreach (var msg in savingMessages)
                    {
                        await fcmService.SendNotificationAsync(
                            token,
                            "Cập nhật mục tiêu tiết kiệm",
                            msg.Value,
                            new Dictionary<string, string>
                            {
                                ["savingGoalId"] = msg.Key.ToString()
                            });
                    }

                // ===== Chạy Update Prophet =====
                var categoryUtil = scope.ServiceProvider.GetRequiredService<ICategoryUtil>();
                var categories = await categoryUtil.GetCategoriesAsync(
                    new List<Guid> { notification.CategoryId },
                    notification.UserId);
                if (categories.TryGetValue(notification.CategoryId, out var category))
                {
                    // ===== Update forecast nếu là Expense =====
                    if (category.Type == CategoryType.Expense.ToString())
                    {
                        var forecastService = scope.ServiceProvider.GetRequiredService<IForecastService>();
                        _logger.LogInformation(
                            "Background: Updating forecast for userId: {UserId}, categoryId: {CategoryId}",
                            notification.UserId,
                            notification.CategoryId);
                        await forecastService.UpdateForecastForUser(notification.UserId);
                        _logger.LogInformation(
                            "Background: Forecast updated successfully for userId: {UserId}",
                            notification.UserId);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hangfire job failed");
                throw; // ⚠️ bắt buộc để Hangfire retry
            }
        }
    }
}
