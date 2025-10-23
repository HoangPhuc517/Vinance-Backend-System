namespace ExpenseAssistant.Application.DTOs.Responses.Event
{
    public class GetEventDetailResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public decimal AmountUsed { get; set; }
        public string? Note { get; set; }
        public DateTimeOffset StartDate { get; set; }
        public DateTimeOffset EndDate { get; set; }
    }
}
