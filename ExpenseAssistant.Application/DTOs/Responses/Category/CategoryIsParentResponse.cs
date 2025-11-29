namespace ExpenseAssistant.Application.DTOs.Responses.Category
{
    public class CategoryIsParentResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string? Icon { get; set; }
        public bool IsPersonal { get; set; } = false;
        public DateTimeOffset CreatedTime { get; set; }
        public List<CategoryIsParentResponse> Children { get; set; } = new List<CategoryIsParentResponse>();
    }
}
