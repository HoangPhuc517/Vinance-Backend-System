namespace ExpenseAssistant.Application.DTOs.Responses.Category
{
    public class CategoryIsParentResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string? Icon { get; set; }
        public bool HasChildren { get; set; }
    }
}
