using ExpenseAssistant.Application.DTOs.Responses.Event;
using ExpenseAssistant.Application.Queries.Event;

namespace ExpenseAssistant.Application.Handlers.Events
{
    public class EventDetailQueryHandler : IRequestHandler<EventDetailQuery, GetEventDetailResponse>
    {
        private readonly ILogger<EventDetailQueryHandler> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;
        private readonly IMapper _mapper;

        public EventDetailQueryHandler(ILogger<EventDetailQueryHandler> logger, IUnitOfWork unitOfWork, IUserContextService userContextService, IMapper mapper)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
            _mapper = mapper;
        }
        public async Task<GetEventDetailResponse> Handle(EventDetailQuery request, CancellationToken cancellationToken)
        {
            try
            {
                Guid? userId = _userContextService.GetUserId();
                if (userId == null || userId == Guid.Empty)
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

                var eventDetail = await _unitOfWork.GetRepository<Event>()
                    .Entities
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s => 
                        s.UserId == userId && 
                        s.Id == request.Id &&
                        !s.DeletedTime.HasValue, 
                        cancellationToken);

                if (eventDetail == null)
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

                var result = _mapper.Map<GetEventDetailResponse>(eventDetail);

                result.AmountUsed = await _unitOfWork.GetRepository<Transaction>()
                    .Entities
                    .AsNoTracking()
                    .Where(s => 
                        s.TransactionDate.Value.Date >= result.StartDate && 
                        s.TransactionDate.Value.Date <= result.EndDate && 
                        s.IsEvent && 
                        !s.DeletedTime.HasValue)
                    .SumAsync(t => t.Amount, cancellationToken);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex.Message, ex);
                throw;
            }
        }
    }
}
