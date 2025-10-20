using ExpenseAssistant.Application.DTOs.Responses.Category;

namespace ExpenseAssistant.Application.Queries.PersonalCategorys
{
    public class CategoriesByUserIdCurrentQuery : IRequest<List<CategoryLookupResponse>>
    {
       public string? Search { get; set; }
       public CategoryType? Type { get; set; }

       public CategoriesByUserIdCurrentQuery(string? search, CategoryType? type)
       {
            Search = search;
            Type = type;
       }

    }
}
