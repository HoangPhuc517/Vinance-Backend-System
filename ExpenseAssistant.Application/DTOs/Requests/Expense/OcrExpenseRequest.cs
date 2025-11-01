namespace ExpenseAssistant.Application.DTOs.Requests.Expense
{
    public class OcrExpenseRequest
    {
        [AllowedImage]
        [Required]
        public IFormFile Invoice { get; set; }
    }
}
