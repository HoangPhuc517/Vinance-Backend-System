using ExpenseAssistant.Application.Queries.Blog;

namespace ExpenseAssistant.Application.Handlers.Blogs
{
    public class BlogDetailQueryHandler(IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<BlogDetailQuery, GetBlogDetailResponse>
    {
        private IUnitOfWork UnitOfWork => unitOfWork;
        private IMapper Mapper => mapper;

        public async Task<GetBlogDetailResponse> Handle(BlogDetailQuery request, CancellationToken cancellationToken)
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
    }
}
