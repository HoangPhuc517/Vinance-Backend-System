namespace ExpenseAssistant.Application.Queries.EventMember
{
    public class EventGroupInforQuery(Guid id) : IRequest<EventGroupInforResponse>
    {
        public Guid Id => id;
    }
}
