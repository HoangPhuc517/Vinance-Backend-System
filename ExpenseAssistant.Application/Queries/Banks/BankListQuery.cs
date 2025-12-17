namespace ExpenseAssistant.Application.Queries.Banks
{
    public class BankListQuery : IRequest<List<BankResponse>>
    {
        public bool IsUnLinked { get; set; } = false;
        public BankListQuery(bool isUnLinked)
        {
            IsUnLinked = isUnLinked;
        }
    }
}

