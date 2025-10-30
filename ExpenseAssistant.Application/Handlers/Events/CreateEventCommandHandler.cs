using ExpenseAssistant.Application.Commands.Event;
using ExpenseAssistant.Application.Services;
using ExpenseAssistant.Domain.Enums.Event;

namespace ExpenseAssistant.Application.Handlers.Events
{
    public class CreateEventCommandHandler : IRequestHandler<CreateEventCommand, Guid>
    {
        private readonly ILogger<CreateEventCommandHandler> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;
        private readonly IMapper _mapper;

        public CreateEventCommandHandler(ILogger<CreateEventCommandHandler> logger, IUnitOfWork unitOfWork, IUserContextService userContextService, IMapper mapper)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
            _mapper = mapper;
        }

        public async Task<Guid> Handle(CreateEventCommand request, CancellationToken cancellationToken)
        {
            Guid? userId = _userContextService.GetUserId();
            if (userId == null || userId == Guid.Empty)
                throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var eventRequest = _mapper.Map<Event>(request.CreateEventRequest);

            eventRequest.StartDate = new DateTimeOffset(
                eventRequest.StartDate.Date, TimeSpan.FromHours(7)).ToUniversalTime();

            eventRequest.EndDate = new DateTimeOffset(
                eventRequest.EndDate.Date.AddDays(1).AddTicks(-1), TimeSpan.FromHours(7)).ToUniversalTime();


            var today = DateTimeOffset.UtcNow.Date;

            if (eventRequest.EndDate.Date == today) eventRequest.Status = EventStatus.Active.ToString();
            eventRequest.UserId = userId.Value;

            try
            {
                await _unitOfWork.GetRepository<Event>().InsertAsync(eventRequest);
                await _unitOfWork.SaveAsync();

                return eventRequest.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create event for user {CategoryType}", userId);
                throw;
            }
        }
    }
}
