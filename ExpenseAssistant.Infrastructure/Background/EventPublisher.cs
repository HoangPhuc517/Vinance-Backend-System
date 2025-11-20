using ExpenseAssistant.Application.Background;
using ExpenseAssistant.Domain.Events;
using MediatR;

namespace ExpenseAssistant.Infrastructure.Background
{
    public class EventPublisher : IEventPublisher
    {
        private readonly IBackgroundTaskQueue _queue;
        private readonly IServiceScopeFactory _scopeFactory;

        public EventPublisher(IBackgroundTaskQueue queue, IServiceScopeFactory scopeFactory)
        {
            _queue = queue;
            _scopeFactory = scopeFactory;
        }

        public void PublishInBackground(IEnumerable<IDomainEvent> domainEvents)
        {
            _queue.QueueBackgroundWorkItem(async token =>
            {
                using var scope = _scopeFactory.CreateScope();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

                foreach (var domainEvent in domainEvents)
                {
                    await mediator.Publish(domainEvent, token);
                }
            });
        }
    }
}
