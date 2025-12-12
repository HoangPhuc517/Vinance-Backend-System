namespace ExpenseAssistant.Application.Queries.Debt
{
    public class DebtDetailQuery(Guid id, Guid? transactionId) : IRequest<GetDebtDetailResponse>
    {
        public Guid Id => id;
        public Guid? TransactionId => transactionId;
    }
}
