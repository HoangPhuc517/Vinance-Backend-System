using MediatR;

namespace ExpenseAssistant.Domain.Events
{
    // Marker interface cho domain events (tiện scale cho IntergationEvent - ngoài hệ thống hoặc microservice)
    public interface IDomainEvent : INotification
    {
    }
}
