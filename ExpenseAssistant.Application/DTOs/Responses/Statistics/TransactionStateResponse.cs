namespace ExpenseAssistant.Application.DTOs.Responses.Statistics
{
    public class TransactionStateResponse
    {
        public decimal Total { get; set; } = 0;
        public decimal AveragePerDay { get; set; } = 0;
        public int TransactionCount { get; set; } = 0;
        public decimal Max { get; set; }
        public List<CategoryTotal> CategoryTotal { get; set; } = new List<CategoryTotal>();
    }

    public class CategoryTotal
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Icon {  get; set; }
        public decimal AmountTotal { get; set; }
    }
}
