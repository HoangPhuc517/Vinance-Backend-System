namespace ExpenseAssistant.Application.DTOs.Requests.Category
{
    public class CreatePersonalCategoryRequest
    {
        [Required(ErrorMessage = "Category name is required.")]
        [MaxLength(255, ErrorMessage = "Category name cannot exceed 255 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category type is required.")]
        public CategoryType Type { get; set; }

        [MaxLength(500, ErrorMessage = "Icon URL cannot exceed 500 characters.")]
        public string? Icon { get; set; }

        public Guid? ParentId { get; set; }
    }
}
