namespace ExpenseAssistant.Application.Queries.Debt
{
    public class DebtTransactionListQuery(Guid id, int pageIndex,int pageSize) : IRequest<BasePaginatedList<ExpenseListResponse>>
    {
        public Guid Id => id;
        public int PageIndex => pageIndex;
        public int PageSize => pageSize;
    }
}
