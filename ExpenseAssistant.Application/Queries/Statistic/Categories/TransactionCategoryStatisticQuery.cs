namespace ExpenseAssistant.Application.Queries.Statistic.Categories
{
    public class TransactionCategoryStatisticQuery : IRequest<TransactionCategoryStatisticResponse>
    {
        public TransactionCategoryStatisticRequest TransactionCategory { get; set; }
        public TransactionCategoryStatisticQuery(TransactionCategoryStatisticRequest _TransactionCategory)
        {
            TransactionCategory = _TransactionCategory;
        }
    }
}
