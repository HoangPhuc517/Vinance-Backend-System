namespace ExpenseAssistant.Application.Queries.EventMember
{
    public class ListMemberQuery(Guid id) : IRequest<ListMemberResponse>
    {
        public Guid Id => id;
    }
}
