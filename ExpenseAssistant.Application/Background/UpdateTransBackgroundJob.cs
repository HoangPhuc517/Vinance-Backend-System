namespace ExpenseAssistant.Application.Background
{
    public class UpdateTransBackgroundJob
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<UpdateTransBackgroundJob> _logger;

        public UpdateTransBackgroundJob(
            IServiceScopeFactory scopeFactory,
            ILogger<UpdateTransBackgroundJob> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        public async Task HandleAsync(TransactionUpdatedEvent notification)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();

                var budgetService = scope.ServiceProvider.GetRequiredService<IBudgetUtil>();
                var fcmService = scope.ServiceProvider.GetRequiredService<IFirebaseService>();

                // ===== Budget check & notification =====
                var (deviceTokens, messages) = await budgetService.CheckBudgetWhenUpdateTransactionAsync(notification);

                if (messages.Count > 0 && deviceTokens.Count > 0)
                {
                    foreach (var device in deviceTokens)
                    {
                        foreach (var msg in messages)
                        {
                            await fcmService.SendNotificationAsync(
                                device,
                                "Cảnh báo ngân sách",
                                msg.Value,
                                new Dictionary<string, string>
                                {
                                    ["budgetId"] = msg.Key.ToString()
                                }
                            );
                        }
                    }
                }

                // ===== Check nếu cần update forecast =====
                var hasAmountChanged = notification.OldAmount != notification.Amount;
                var hasDateChanged = notification.OldTransactionDate.Date != notification.TransactionDate.Date;
                var hasCategoryChanged = notification.OldCategoryId != notification.CategoryId;

                // Nếu không có gì thay đổi về forecast-relevant data → skip
                if (!hasAmountChanged && !hasDateChanged && !hasCategoryChanged)
                {
                    _logger.LogDebug(
                        "Skipped forecast update - No changes in amount, date, or category for userId: {UserId}",
                        notification.UserId);
                    return;
                }

                // ===== Lấy category info =====
                var categoryUtil = scope.ServiceProvider.GetRequiredService<ICategoryUtil>();

                var categoryIds = hasCategoryChanged
                    ? new List<Guid> { notification.CategoryId, notification.OldCategoryId }
                    : new List<Guid> { notification.CategoryId };

                var categories = await categoryUtil.GetCategoriesAsync(categoryIds, notification.UserId);

                // Khai báo variables trước
                CategoryLookupResponse? newCategory = null;
                CategoryLookupResponse? oldCategory = null;

                var newCategoryIsExpense = categories.TryGetValue(notification.CategoryId, out newCategory)
                    && newCategory.Type == CategoryType.Expense.ToString();

                var oldCategoryIsExpense = hasCategoryChanged
                    && categories.TryGetValue(notification.OldCategoryId, out oldCategory)
                    && oldCategory.Type == CategoryType.Expense.ToString();

                // Update forecast nếu liên quan đến Expense
                var shouldUpdateForecast = newCategoryIsExpense || oldCategoryIsExpense;

                if (shouldUpdateForecast)
                {
                    var forecastService = scope.ServiceProvider.GetRequiredService<IForecastService>();

                    _logger.LogInformation(
                        "Background: Updating forecast for userId: {UserId} - Changes: Amount={AmountChanged}, Date={DateChanged}, Category={CategoryChanged} (Old: {OldType}, New: {NewType})",
                        notification.UserId,
                        hasAmountChanged,
                        hasDateChanged,
                        hasCategoryChanged,
                        oldCategory?.Type ?? "N/A",
                        newCategory?.Type ?? "N/A");

                    await forecastService.UpdateForecastForUser(notification.UserId);

                    _logger.LogInformation(
                        "Background: Forecast updated successfully for userId: {UserId}",
                        notification.UserId);
                }
                else
                {
                    _logger.LogDebug(
                        "Skipped forecast update - Transaction is not Expense type for userId: {UserId}",
                        notification.UserId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to handle TransactionUpdatedEvent. {ErrorMessage}", ex.Message);
            }
        }
    }
}
