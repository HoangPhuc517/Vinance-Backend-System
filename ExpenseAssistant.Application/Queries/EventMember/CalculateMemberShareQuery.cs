namespace ExpenseAssistant.Application.Queries.EventMember
{
    public class CalculateMemberShareQuery(Guid id) : IRequest<MemberShareResponse>
    {
        public Guid Id => id;
    }
}
