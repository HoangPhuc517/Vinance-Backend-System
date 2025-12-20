namespace ExpenseAssistant.Application.DTOs.Requests.Category
{
    public class GetDefaultCategoryListRequest
    {
        public string? Keyword { get; set; }
        public CategoryType? CategoryType { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public bool OrderByName { get; set; } = false;
    }
}
