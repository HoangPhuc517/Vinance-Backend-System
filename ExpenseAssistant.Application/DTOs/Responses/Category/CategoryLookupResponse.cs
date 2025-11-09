namespace ExpenseAssistant.Application.DTOs.Responses.Category
{
    public class CategoryLookupResponse
    {
        public Guid Id { get; set; }    
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string? Icon { get; set; }

        public Guid? ParentId { get; set; }

        public Guid? DefaultParentId { get; set; }
        public bool IsPersonal { get; set; }
    }
}
