namespace ExpenseAssistant.Application.DTOs.Requests.Expense
{
    public class CategoryDefine
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;

		public string Type { get; set; } = string.Empty;
	}
}
