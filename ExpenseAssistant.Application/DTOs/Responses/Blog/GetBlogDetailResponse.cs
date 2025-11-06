using System.Text.Json.Nodes;

namespace ExpenseAssistant.Application.DTOs.Responses.Blog
{
    public class GetBlogDetailResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string ContentJson { get; set; } = null!;
        public string ContentHtml { get; set; } = null!;
        public bool IsPublished { get; set; } = false;
        public DateTimeOffset LastUpdatedTime { get; set; }
        public string ThumbnailUrl { get; set; } = null!;

        public CategoryInfo Category { get; set; } = new CategoryInfo();
    }
}
