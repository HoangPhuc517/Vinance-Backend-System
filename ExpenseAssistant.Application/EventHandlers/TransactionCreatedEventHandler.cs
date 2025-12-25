using ExpenseAssistant.Application.Background;

namespace ExpenseAssistant.Application.EventHandlers
{
    public class TransactionCreatedEventHandler(ILogger<TransactionCreatedEventHandler> logger, IBackgroundTaskQueue backgroundTaskQueue, IServiceScopeFactory serviceScopeProvider) : INotificationHandler<TransactionCreatedEvent>
    {
        private IBackgroundTaskQueue BackgroundQueue => backgroundTaskQueue;
        private IServiceScopeFactory ServiceScopeFactory => serviceScopeProvider;

        public Task Handle(TransactionCreatedEvent notification, CancellationToken cancellationToken)
        {
            BackgroundQueue.QueueBackgroundWorkItem(async token =>
            {
                try
                {
                    using var scope = ServiceScopeFactory.CreateScope();
                    var budgetService = scope.ServiceProvider.GetRequiredService<IBudgetUtil>();
                    var fcmService = scope.ServiceProvider.GetRequiredService<IFirebaseService>();

                    var (deviceTokens, messages) = await budgetService.CheckBudgetAsync(notification);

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
                    
                    // ===== Kiểm tra Saving Goal =====
                    var savingGoalUtil = scope.ServiceProvider.GetRequiredService<ISavingGoalUtil>();
                    var (savingDeviceTokens, savingMessages) = await savingGoalUtil.CheckSavingGoalAsync(notification);

                    if (savingMessages.Count > 0 && savingDeviceTokens.Count > 0)
                    {
                        foreach (var device in savingDeviceTokens)
                        {
                            foreach (var msg in savingMessages)
                            {
                                await fcmService.SendNotificationAsync(
                                    device,
                                    "Cập nhật mục tiêu tiết kiệm",
                                    msg.Value,
                                    new Dictionary<string, string>
                                    {
                                        ["savingGoalId"] = msg.Key.ToString()
                                    }
                                );
                            }
                        }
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
                            logger.LogInformation(
                                "Background: Updating forecast for userId: {UserId}, categoryId: {CategoryId}",
                                notification.UserId,
                                notification.CategoryId);
                            await forecastService.UpdateForecastForUser(notification.UserId);
                            logger.LogInformation(
                                "Background: Forecast updated successfully for userId: {UserId}",
                                notification.UserId);
                        }
                    }
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Failed to handle TransactionCreatedEvent. {GmailMessage}", ex.Message);
                }
            });

            return Task.CompletedTask;
        }
    }

}
