using ExpenseAssistant.Application.Queries.Event;
using System.Linq.Expressions;

namespace ExpenseAssistant.Application.Handlers.Events
{
    public class EventListQueryHandler(ILogger<EventListQueryHandler> logger, IUnitOfWork unitOfWork, IUserContextService userContextService, IMapper mapper) : IRequestHandler<EventListQuery, BasePaginatedList<GetEventResponse>>
    {
        private ILogger<EventListQueryHandler> Logger => logger;
        private IUserContextService UserContextService => userContextService;
        private IMapper Mapper => mapper;
        private IUnitOfWork UnitOfWork => unitOfWork;

        public async Task<BasePaginatedList<GetEventResponse>> Handle(EventListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                Guid? userId = UserContextService.GetUserId();
                if (userId == null || userId == Guid.Empty)
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

                var filter = request.GetEventListRequest;

                var startDate = new DateTimeOffset();
                var endDate = new DateTimeOffset();
                if (filter.StartDate != null && filter.EndDate != null)
                {
                    var startLocal = DateTime.ParseExact(filter.StartDate, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    var endLocal = DateTime.ParseExact(filter.EndDate, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    startDate = new DateTimeOffset(startLocal, TimeSpan.FromHours(7)).ToUniversalTime();
                    endDate = new DateTimeOffset(endLocal.AddDays(1).AddTicks(-1), TimeSpan.FromHours(7)).ToUniversalTime();
                }

                var eventRepo = UnitOfWork.GetRepository<Event>();

                Expression<Func<Event, bool>> predicate = s =>
                    s.UserId == userId &&
                    (filter.Name == null || EF.Functions.Like(s.Name, $"%{filter.Name}%")) &&
                    !s.DeletedTime.HasValue &&
                    s.Status == filter.Status.ToString() &&
                    (filter.StartDate == null || s.StartDate >= startDate) &&
                    (filter.EndDate == null || s.EndDate <= endDate)
                    ;

                var paginatedBudgets = await eventRepo.GetPaginationWithIncludesAsync(
                    keyword: null,
                    predicate: predicate,
                    includes: null,
                    pageIndex: filter.PageIndex,
                    pageSize: filter.PageSize,
                    cancellationToken: cancellationToken
                );


                var result = Mapper.Map<BasePaginatedList<GetEventResponse>>(paginatedBudgets);

                foreach (var item in result.Items)
                {
                    item.AmountUsed = await UnitOfWork.GetRepository<Transaction>()
                        .Entities
                        .AsNoTracking()
                        .Where(s => s.EventId == item.Id && !s.DeletedTime.HasValue)
                        .SumAsync(t => t.Amount, cancellationToken);
                }

                return result;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to get EventList. {Message}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
