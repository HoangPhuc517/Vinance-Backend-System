using ExpenseAssistant.Application.DTOs.Requests.Blog;
using ExpenseAssistant.Application.DTOs.Responses.Blog;

namespace ExpenseAssistant.Application.Queries.Blog
{
    public class BlogListQuery(FilterBlogRequest filterBlogRequest) : IRequest<BasePaginatedList<GetListBlogResponse>>
    {
        public FilterBlogRequest FilterBlogRequest => filterBlogRequest;
    }
}
