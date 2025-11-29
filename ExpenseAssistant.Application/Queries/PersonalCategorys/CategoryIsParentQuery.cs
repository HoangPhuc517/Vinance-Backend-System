namespace ExpenseAssistant.Application.Queries.PersonalCategorys
{
    public class CategoryIsParentQuery : IRequest<List<CategoryIsParentResponse>>
    {
        public Guid? CategoryId { get; set; }
        public GetCateType? CategoryType { get; set; }
        public string? CategoryName { get; set; }
        public bool? IsOrderByTime { get; set; }
        public CategoryIsParentQuery(Guid? categoryId, GetCateType? categoryType, string? categoryName, bool? isOrderByTime)
        {
            CategoryId = categoryId;
            CategoryType = categoryType;
            CategoryName = categoryName;
            IsOrderByTime = isOrderByTime;
        }
    }
}
