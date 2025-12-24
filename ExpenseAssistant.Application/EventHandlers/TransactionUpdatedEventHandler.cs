using ExpenseAssistant.Application.Background;
using ExpenseAssistant.Domain.Enums.Category;

namespace ExpenseAssistant.Application.EventHandlers
{
    public class TransactionUpdatedEventHandler(
        ILogger<TransactionUpdatedEventHandler> logger,
        IBackgroundTaskQueue backgroundTaskQueue,
        IServiceScopeFactory serviceScopeProvider)
        : INotificationHandler<TransactionUpdatedEvent>
    {
        private IBackgroundTaskQueue BackgroundQueue => backgroundTaskQueue;
        private IServiceScopeFactory ServiceScopeFactory => serviceScopeProvider;

        public Task Handle(TransactionUpdatedEvent notification, CancellationToken cancellationToken)
        {
            BackgroundQueue.QueueBackgroundWorkItem(async token =>
            {
                try
                {
                    using var scope = ServiceScopeFactory.CreateScope();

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
                        logger.LogDebug(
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

                        logger.LogInformation(
                            "Background: Updating forecast for userId: {UserId} - Changes: Amount={AmountChanged}, Date={DateChanged}, Category={CategoryChanged} (Old: {OldType}, New: {NewType})",
                            notification.UserId,
                            hasAmountChanged,
                            hasDateChanged,
                            hasCategoryChanged,
                            oldCategory?.Type ?? "N/A",
                            newCategory?.Type ?? "N/A");

                        await forecastService.UpdateForecastForUser(notification.UserId);

                        logger.LogInformation(
                            "Background: Forecast updated successfully for userId: {UserId}",
                            notification.UserId);
                    }
                    else
                    {
                        logger.LogDebug(
                            "Skipped forecast update - Transaction is not Expense type for userId: {UserId}",
                            notification.UserId);
                    }
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Failed to handle TransactionUpdatedEvent. {ErrorMessage}", ex.Message);
                }
            });

            return Task.CompletedTask;
        }
    }
}