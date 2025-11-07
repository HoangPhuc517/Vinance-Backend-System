namespace ExpenseAssistant.Application.DTOs.Responses.ReportTypes
{
    public class ReportTypeResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
    }
}
