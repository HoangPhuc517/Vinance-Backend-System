using ExpenseAssistant.Application.Commands.Event;
using ExpenseAssistant.Application.Handlers.Budgets;
using ExpenseAssistant.Application.Services;
using ExpenseAssistant.Domain.Enums.Event;

namespace ExpenseAssistant.Application.Handlers.Events
{
    public class CreateEventCommandHandler(ILogger<CreateEventCommandHandler> logger, IUnitOfWork unitOfWork, IUserContextService userContextService, IMapper mapper) : IRequestHandler<CreateEventCommand, Guid>
    {
        private ILogger<CreateEventCommandHandler> Logger => logger;
        private IUserContextService UserContextService => userContextService;
        private IMapper Mapper => mapper;
        private IUnitOfWork UnitOfWork => unitOfWork;

        public async Task<Guid> Handle(CreateEventCommand request, CancellationToken cancellationToken)
        {
            Guid? userId = UserContextService.GetUserId();
            if (userId == null || userId == Guid.Empty)
                throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var eventRequest = Mapper.Map<Event>(request.CreateEventRequest);

            eventRequest.StartDate = new DateTimeOffset(
                eventRequest.StartDate.Date, TimeSpan.FromHours(7)).ToUniversalTime();

            eventRequest.EndDate = new DateTimeOffset(
                eventRequest.EndDate.Date.AddDays(1).AddTicks(-1), TimeSpan.FromHours(7)).ToUniversalTime();


            var today = DateTimeOffset.UtcNow.Date;

            if (eventRequest.EndDate.Date == today) eventRequest.Status = EventStatus.Active.ToString();
            eventRequest.UserId = userId.Value;

            try
            {
                await UnitOfWork.GetRepository<Event>().InsertAsync(eventRequest);
                await UnitOfWork.SaveAsync();

                return eventRequest.Id;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to create Event. {Message}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
