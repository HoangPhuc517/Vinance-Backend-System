namespace ExpenseAssistant.Application.DTOs.Requests.PeriodicTransactions
{
    public class GetPeriodicTransactionRequest : BaseGetListRequest
    {
        public Guid? Id { get; set; }
        public string? Keyword { get; set; }
        public TypeOfPeriodEnum? TypeOfPeriod { get; set; }
        public bool? IsActive { get; set; }
        public bool? OrderByTransactionDateDesc { get; set; } = false;
        public Guid? CategoryId { get; set; }

    }
}
