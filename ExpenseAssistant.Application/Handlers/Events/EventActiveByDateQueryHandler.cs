using ExpenseAssistant.Application.Queries.Event;

namespace ExpenseAssistant.Application.Handlers.Events
{
    public class EventActiveByDateQueryHandler(IUnitOfWork unitOfWork, IUserContextService userContextService, IMapper mapper) : IRequestHandler<EventActiveByDateQuery, List<GetEventResponse>>
    {
        private IUserContextService UserContextService => userContextService;
        private IMapper Mapper => mapper;
        private IUnitOfWork UnitOfWork => unitOfWork;

        public async Task<List<GetEventResponse>> Handle(EventActiveByDateQuery request, CancellationToken cancellationToken)
        {
            Guid? userId = UserContextService.GetUserId();
            if (userId == null || userId == Guid.Empty)
                throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

           var transactionDate =  DateTimeHelper.ParseToUtc(request.TransactionDate);

            if (transactionDate == null)
                throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidData);

            var eventsActive = await UnitOfWork.GetRepository<Event>()
                .Entities
                .Where(e =>
                    (e.UserId == userId || e.EventMembers.Any(em => 
                                                                em.UserId == userId &&
                                                                !em.DeletedTime.HasValue)) &&
                    e.StartDate.Date <= transactionDate.Value.Date &&
                    e.EndDate.Date > transactionDate.Value.Date &&
                    e.Status == EventStatus.Active.ToString() &&
                    !e.DeletedTime.HasValue)
                .ToListAsync(cancellationToken);

            var result = Mapper.Map<List<GetEventResponse>>(eventsActive);

            return result;
        }
    }
}
