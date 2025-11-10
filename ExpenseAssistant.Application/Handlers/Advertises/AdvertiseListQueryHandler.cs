using ExpenseAssistant.Application.Queries.Advertise;
using System.Globalization;
using System.Linq.Expressions;

namespace ExpenseAssistant.Application.Handlers.Advertises
{
    public class AdvertiseListQueryHandler(ILogger<AdvertiseListQueryHandler> logger, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<AdvertiseListQuery, BasePaginatedList<GetAdvertiseListResponse>>
    {
        private ILogger<AdvertiseListQueryHandler> Logger => logger;
        private IMapper Mapper => mapper;
        private IUnitOfWork UnitOfWork => unitOfWork;

        public async Task<BasePaginatedList<GetAdvertiseListResponse>> Handle(AdvertiseListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var filter = request.FilterAdvertiseRequest;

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

                Expression<Func<Advertise, bool>> predicate = s =>
                        !s.DeletedTime.HasValue &&
                        (filter.Search == null || (s.Title.Contains(filter.Search) || s.Description.Contains(filter.Search))) &&
                        (filter.Status == null || s.Status == filter.Status.ToString()) &&
                        (startDate == null || s.CreatedTime >= startDate) &&
                        (endDate == null || s.CreatedTime <= endDate);
                Expression<Func<Advertise, object>> orderBy = filter.SortBy switch
                {
                    AdvertiseSortBy.CreatedTime => s => s.CreatedTime,
                    AdvertiseSortBy.ClickCount => s => s.ClickCount,
                };

                var advertiseRepo = UnitOfWork.GetRepository<Advertise>();

                var paginatedAds = await advertiseRepo.GetPaginationWithIncludesAsync(
                    predicate: predicate,
                    pageIndex: filter.PageIndex,
                    pageSize: filter.PageSize,
                    orderBy: orderBy,
                    isDescending: filter.IsDescending,
                    cancellationToken: cancellationToken
                );

                var response = Mapper.Map<BasePaginatedList<GetAdvertiseListResponse>>(paginatedAds);

                return response;

            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to get Advertise list. {Message}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
