namespace ExpenseAssistant.Application.DTOs.Responses.Event
{
    public class GetEventResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal Amount { get; set; }
        public decimal AmountUsed { get; set; }
        public DateTimeOffset StartDate { get; set; }
        public DateTimeOffset EndDate { get; set; }
        public string Status { get; set; }
    }
}
