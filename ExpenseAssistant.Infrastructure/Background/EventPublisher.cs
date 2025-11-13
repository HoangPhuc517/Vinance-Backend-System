using ExpenseAssistant.Application.Background;
using ExpenseAssistant.Domain.Events;
using MediatR;

namespace ExpenseAssistant.Infrastructure.Background
{
    public class EventPublisher : IEventPublisher
    {
        private readonly IBackgroundTaskQueue _queue;
        private readonly IServiceProvider _serviceProvider;

        public EventPublisher(IBackgroundTaskQueue queue, IServiceProvider serviceProvider)
        {
            _queue = queue;
            _serviceProvider = serviceProvider;
        }

        public void PublishInBackground(IEnumerable<IDomainEvent> domainEvents)
        {
            _queue.QueueBackgroundWorkItem(async token =>
            {
                using var scope = _serviceProvider.CreateScope();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

                foreach (var domainEvent in domainEvents)
                {
                    await mediator.Publish(domainEvent, token);
                }
            });
        }
    }
}
