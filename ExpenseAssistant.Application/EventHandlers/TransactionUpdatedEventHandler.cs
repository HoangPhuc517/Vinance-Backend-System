using ExpenseAssistant.Application.Background;
using Hangfire;

namespace ExpenseAssistant.Application.EventHandlers
{
    public class TransactionUpdatedEventHandler(): INotificationHandler<TransactionUpdatedEvent>
    {
        public Task Handle(TransactionUpdatedEvent notification, CancellationToken cancellationToken)
        {
            BackgroundJob.Enqueue<UpdateTransBackgroundJob>(
                job => job.HandleAsync(notification)
            );

            return Task.CompletedTask;
        }
    }
}