namespace ExpenseAssistant.Application.DTOs.Requests.Budget
{
    public class GetListBudgetRequest : BaseGetListRequest
    {
        public Guid? CategoryId { get; set; }
        [Required]
        public string StartDate { get; set; } = string.Empty;
        [Required]
        public string EndDate { get; set; } = string.Empty;
    }
}
