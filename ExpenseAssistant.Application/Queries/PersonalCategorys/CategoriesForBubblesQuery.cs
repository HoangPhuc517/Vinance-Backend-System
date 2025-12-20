namespace ExpenseAssistant.Application.Queries.PersonalCategorys
{
    public class CategoriesForBubblesQuery : IRequest<List<CategoryIsParentResponse>>
    {
        public string? CategoryName { get; set; }
        public CategoriesForBubblesQuery(string? categoryName)
        {
            CategoryName = categoryName;
        }
    }
}
