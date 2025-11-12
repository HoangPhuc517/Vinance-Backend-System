using ExpenseAssistant.Application.DTOs.Responses.AdminStatistic;
using ExpenseAssistant.Application.Queries.AdminStatistic;

namespace ExpenseAssistant.Application.Handlers.AdminStatistic
{
    public class BlogStatisticQueryHandler(ILogger<BlogStatisticQueryHandler> logger, IUnitOfWork unitOfWork) : IRequestHandler<BlogStatisticQuery, BlogStatisticResponse>
    {
        private ILogger<BlogStatisticQueryHandler> Logger => logger;
        private IUnitOfWork UnitOfWork => unitOfWork;

        public async Task<BlogStatisticResponse> Handle(BlogStatisticQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var totalBlogs = await UnitOfWork.GetRepository<Blog>()
                    .Entities
                    .Where(b => !b.DeletedTime.HasValue)
                    .CountAsync(cancellationToken);

                var publishedBlogs = await UnitOfWork.GetRepository<Blog>()
                    .Entities
                    .Where(b => b.IsPublished && !b.DeletedTime.HasValue)
                    .CountAsync(cancellationToken);

                var privateBlogs = await UnitOfWork.GetRepository<Blog>()
                    .Entities
                    .Where(b => !b.IsPublished && !b.DeletedTime.HasValue)
                    .CountAsync(cancellationToken);

                var response = new BlogStatisticResponse
                {
                    TotalBlogs = totalBlogs,
                    PublishedBlogs = publishedBlogs,
                    PrivateBlogs = privateBlogs,
                };
                return response;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error occurred while handling BlogStatisticQuery");
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.INTERNAL_SERVER_ERROR);
            }
        }
    }
}
