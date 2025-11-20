using ExpenseAssistant.Domain.Events;
namespace ExpenseAssistant.Application.Background
{
    public interface IEventPublisher
    {
        void PublishInBackground(IEnumerable<IDomainEvent> domainEvents);
    }
}
