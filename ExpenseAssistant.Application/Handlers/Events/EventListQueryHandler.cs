using ExpenseAssistant.Application.DTOs.Responses.Event;
using ExpenseAssistant.Application.Queries.Event;
using System.Linq.Expressions;

namespace ExpenseAssistant.Application.Handlers.Events
{
    public class EventListQueryHandler : IRequestHandler<EventListQuery, BasePaginatedList<GetEventResponse>>
    {
        private readonly ILogger<EventListQueryHandler> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;
        private readonly IMapper _mapper;

        public EventListQueryHandler(ILogger<EventListQueryHandler> logger, IUnitOfWork unitOfWork, IUserContextService userContextService, IMapper mapper)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
            _mapper = mapper;
        }
        public async Task<BasePaginatedList<GetEventResponse>> Handle(EventListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                Guid? userId = _userContextService.GetUserId();
                if (userId == null || userId == Guid.Empty)
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

                var filter = request.GetEventListRequest;
                var response = new List<GetEventResponse>();

                var startDate = new DateTimeOffset();
                var endDate = new DateTimeOffset();
                if (filter.StartDate != null && filter.EndDate != null)
                {
                    var startLocal = DateTime.ParseExact(filter.StartDate, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    var endLocal = DateTime.ParseExact(filter.EndDate, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    startDate = new DateTimeOffset(startLocal, TimeSpan.FromHours(7)).ToUniversalTime();
                    endDate = new DateTimeOffset(endLocal.AddDays(1).AddTicks(-1), TimeSpan.FromHours(7)).ToUniversalTime();
                }

                var eventRepo = _unitOfWork.GetRepository<Event>();

                Expression<Func<Event, bool>> predicate = s =>
                    s.UserId == userId &&
                    (filter.Name == null || s.Name.ToLower().Contains(filter.Name.ToLower())) &&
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


                var result = _mapper.Map<BasePaginatedList<GetEventResponse>>(paginatedBudgets);

                foreach (var item in result.Items)
                {
                    item.AmountUsed = await _unitOfWork.GetRepository<Transaction>()
                        .Entities
                        .AsNoTracking()
                        .Where(s => 
                            s.TransactionDate.Value.Date >= item.StartDate && 
                            s.TransactionDate.Value.Date <= item.EndDate && 
                            s.IsEvent && 
                            !s.DeletedTime.HasValue)
                        .SumAsync(t => t.Amount, cancellationToken);
                }

                return result;
            } catch (Exception ex)
            {
                _logger.LogDebug(ex.Message, ex);
                throw;
            }
        }
    }
}
