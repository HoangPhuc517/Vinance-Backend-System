using ExpenseAssistant.Application.Background;

namespace ExpenseAssistant.Application.EventHandlers
{
    public class TransactionUpdatedEventHandler(ILogger<TransactionUpdatedEventHandler> logger, IBackgroundTaskQueue backgroundTaskQueue, IServiceScopeFactory serviceScopeProvider) : INotificationHandler<TransactionUpdatedEvent>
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
