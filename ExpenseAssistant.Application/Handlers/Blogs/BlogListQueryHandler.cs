using ExpenseAssistant.Application.Commands.Blog;
using ExpenseAssistant.Application.DTOs.Responses.Blog;
using ExpenseAssistant.Application.Queries.Blog;
using ExpenseAssistant.Domain.Entities;
using ExpenseAssistant.Domain.Enums.Blog;
using ExpenseAssistant.Infrastructure.Services;
using System.Globalization;
using System.Linq.Expressions;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace ExpenseAssistant.Application.Handlers.Blogs
{
    public class BlogListQueryHandler(ILogger<BlogListQueryHandler> logger, IUserContextService userContextService, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<BlogListQuery, BasePaginatedList<GetListBlogResponse>>
    {
        private ILogger<BlogListQueryHandler> Logger => logger;
        private IUserContextService UserContextService => userContextService;
        private IMapper Mapper => mapper;
        private IUnitOfWork UnitOfWork => unitOfWork;

        public async Task<BasePaginatedList<GetListBlogResponse>> Handle(BlogListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var roles = UserContextService.GetRoles();
                var filter = request.FilterBlogRequest;
                DateTimeOffset? startDate = null;
                DateTimeOffset? endDate = null;

                if (!string.IsNullOrEmpty(filter.StartDate) && !string.IsNullOrEmpty(filter.EndDate))
                {
                    startDate = new DateTimeOffset(
                    DateTime.ParseExact(filter.StartDate, "dd/MM/yyyy", CultureInfo.InvariantCulture),
                    TimeSpan.FromHours(7)
                ).ToUniversalTime();

                    endDate = new DateTimeOffset(
                    DateTime.ParseExact(filter.EndDate, "dd/MM/yyyy", CultureInfo.InvariantCulture)
                        .AddDays(1).AddTicks(-1),
                    TimeSpan.FromHours(7)
                ).ToUniversalTime();
                }

                bool isMember = roles.Contains(RoleEnum.Member.ToString());

                bool? isPublished = null;

                if (!isMember)
                {
                    isPublished = filter.Status switch
                    {
                        BlogFilter.Published => true,
                        BlogFilter.Private => false,
                        _ => null
                    };
                }

                Expression<Func<Blog, bool>> predicate = s =>
                    !s.DeletedTime.HasValue &&
                    (filter.CategoryId == null || s.CategoryId == filter.CategoryId) &&
                    (filter.Search == null || s.Title.Contains(filter.Search)) &&
                    (isMember ? s.IsPublished : (isPublished == null || s.IsPublished == isPublished)) &&
                    (startDate == null || s.LastUpdatedTime >= startDate) &&
                    (endDate == null || s.LastUpdatedTime <= endDate);

                var blogRepo = UnitOfWork.GetRepository<Blog>();

                var paginatedBlogs = await blogRepo.GetPaginationWithIncludesAsync(
                    predicate: predicate,
                    includes: q => q.Include(b => b.Category),
                    pageIndex: filter.PageIndex,
                    pageSize: filter.PageSize,
                    orderBy: o => o.LastUpdatedTime,
                    isDescending: !filter.IsAscending,
                    cancellationToken: cancellationToken
                );

                var response = Mapper.Map<BasePaginatedList<GetListBlogResponse>>(paginatedBlogs);

                return response;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to get Blog list. {Message}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
