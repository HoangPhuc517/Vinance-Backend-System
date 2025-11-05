using ExpenseAssistant.Application.DTOs.Responses.Blog;

namespace ExpenseAssistant.Application.Queries.Blog
{
    public class BlogDetailQuery(Guid id) : IRequest<GetBlogDetailResponse>
    {
        public Guid Id => id;
    }
}

