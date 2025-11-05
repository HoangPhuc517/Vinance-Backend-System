using System.Text.Json.Nodes;

namespace ExpenseAssistant.Application.DTOs.Requests.Blog
{
    public class BlogRequest
    {
        public string Title { get; set; } = null!;
        public string  ContentJson { get; set; } = null!;
        public string ContentHtml { get; set; } = null!;
        public bool IsPublished { get; set; } = false;
        public IFormFile? ThumbnailUrl { get; set; }

        public Guid CategoryId { get; set; }
    }
}
