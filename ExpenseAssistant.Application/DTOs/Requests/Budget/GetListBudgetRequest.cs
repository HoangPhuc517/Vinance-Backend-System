namespace ExpenseAssistant.Application.DTOs.Requests.Budget
{
    public class GetListBudgetRequest
    {
        public Guid? CategoryId { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
