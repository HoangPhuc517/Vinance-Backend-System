namespace ExpenseAssistant.Application.Commands.EventMember
{
    public class RemoveEventMemberCommand(Guid eventId, Guid userId) : IRequest<bool>
    {
        public Guid EventId => eventId;
        public Guid UserId => userId;
    }
}
