using ExpenseAssistant.Domain.Enums.Blog;

namespace ExpenseAssistant.Application.DTOs.Requests.Blog
{
    public class FilterBlogRequest : BaseGetListRequest
    {
        public string? Search { get; set; }
        public Guid? CategoryId { get; set; }
        public BlogFilter Status { get; set; } = BlogFilter.All;
        public string? StartDate { get; set; }
        public string? EndDate { get; set; }
        public bool IsAscending { get; set; } = false;
    }
}
