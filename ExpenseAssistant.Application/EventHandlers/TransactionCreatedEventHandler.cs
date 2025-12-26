using ExpenseAssistant.Application.Background;
using Hangfire;

namespace ExpenseAssistant.Application.EventHandlers
{
    public class TransactionCreatedEventHandler : INotificationHandler<TransactionCreatedEvent>
    {
        public Task Handle(TransactionCreatedEvent notification, CancellationToken cancellationToken)
        {
            BackgroundJob.Enqueue<TransactionBackgroundJob>(
                job => job.HandleAsync(notification)
            );

            return Task.CompletedTask;
        }
    }

}
