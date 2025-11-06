using ExpenseAssistant.Application.DTOs.Responses.Blog;
using ExpenseAssistant.Application.Handlers.Budgets;
using ExpenseAssistant.Application.Queries.Blog;
using ExpenseAssistant.Application.Queries.Budget;
using ExpenseAssistant.Application.Services;

namespace ExpenseAssistant.Application.Handlers.Blogs
{
    public class BlogDetailQueryHandler(ILogger<BlogDetailQueryHandler> logger, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<BlogDetailQuery, GetBlogDetailResponse>
    {
        private ILogger<BlogDetailQueryHandler> Logger => logger;
        private IUnitOfWork UnitOfWork => unitOfWork;
        private IMapper Mapper => mapper;

        public async Task<GetBlogDetailResponse> Handle(BlogDetailQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var blog = await UnitOfWork.GetRepository<Blog>()
                    .Entities
                    .Where(s =>
                        s.Id == request.Id &&
                        !s.DeletedTime.HasValue)
                    .FirstOrDefaultAsync(cancellationToken)
                    ?? throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

                var result = Mapper.Map<GetBlogDetailResponse>(blog);

                var defaultCat = await UnitOfWork.GetRepository<DefaultCategory>()
                    .Entities
                    .Where(s => s.Id == blog.CategoryId)
                    .Select(s => new { s.Name, s.Icon })
                    .FirstOrDefaultAsync(cancellationToken);

                if (defaultCat != null)
                {
                    result.Category.Id = blog.CategoryId;
                    result.Category.Name = defaultCat.Name ?? "Không xác định";
                    result.Category.Icon = defaultCat.Icon ?? "❓";
                }

                return result;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to get BlogDetail. {Message}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
