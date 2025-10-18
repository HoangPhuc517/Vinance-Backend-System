namespace ExpenseAssistant.Application.DTOs.Requests
{
    public class CreatePersonalCategoryRequest
    {
        public string Name { get; set; } = string.Empty;
        public CategoryType Type { get; set; }
        public string? Icon { get; set; }

        public Guid? ParentId { get; set; }
    }
}
