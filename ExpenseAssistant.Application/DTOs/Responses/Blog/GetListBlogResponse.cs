namespace ExpenseAssistant.Application.DTOs.Responses.Blog
{
    public class GetListBlogResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public bool IsPublished { get; set; } = false;
        public string ThumbnailUrl { get; set; } = null!;
        public DateTimeOffset LastUpdatedTime { get; set; }
        public CategoryInfo Category { get; set; } = new CategoryInfo();
    }
}
