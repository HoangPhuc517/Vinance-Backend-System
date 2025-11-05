using ExpenseAssistant.Application.DTOs.Requests.Blog;

namespace ExpenseAssistant.Application.Commands.Blog
{
    public class CreateBlogCommand(BlogRequest blogRequest) : IRequest<Guid>
    {
        public BlogRequest BlogRequest => blogRequest;
    }
}
