using ExpenseAssistant.Application.DTOs.Requests.Blog;

namespace ExpenseAssistant.Application.Commands.Blog
{
    public class UpdateBlogCommand(BlogRequest blogRequest, Guid id) : IRequest<bool>
    {
        public BlogRequest BlogRequest => blogRequest;
        public Guid Id => id;
    }
}
