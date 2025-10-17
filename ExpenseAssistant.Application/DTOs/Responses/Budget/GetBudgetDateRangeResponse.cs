namespace ExpenseAssistant.Application.DTOs.Responses.Budget
{
    public class GetBudgetDateRangeResponse
    {
        public DateTimeOffset StartDate { get; set; }
        public DateTimeOffset EndDate { get; set; }
    }
}
