namespace ExpenseAssistant.Application.Queries.PersonalCategorys
{
    public class CategoryIsParentQuery : IRequest<List<CategoryIsParentResponse>>
    {
        public Guid? CategoryId { get; set; }
        public CategoryType? CategoryType { get; set; }
        public string? CategoryName { get; set; }
        public CategoryIsParentQuery(Guid? categoryId, CategoryType? categoryType, string? categoryName)
        {
            CategoryId = categoryId;
            CategoryType = categoryType;
            CategoryName = categoryName;
        }
    }
}
