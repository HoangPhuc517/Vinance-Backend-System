using ExpenseAssistant.Application.Commands.Event;
using ExpenseAssistant.Application.DTOs.Requests.Event;

namespace ExpenseAssistant.Application.Handlers.Events
{
    public class UpdateEventCommandHandler(ILogger<UpdateEventCommandHandler> logger, IUnitOfWork unitOfWork, IUserContextService userContextService) : IRequestHandler<UpdateEventCommand, bool>
    {
        private ILogger<UpdateEventCommandHandler> Logger => logger;
        private IUserContextService UserContextService => userContextService;
        private IUnitOfWork UnitOfWork => unitOfWork;

        public async Task<bool> Handle(UpdateEventCommand request, CancellationToken cancellationToken)
        {
            Guid? userId = UserContextService.GetUserId()
                ?? throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var updateEventRequest = request.UpdateEventRequest;

            var updateEvent = await UnitOfWork.GetRepository<Event>()
                .Entities
                .FirstOrDefaultAsync(s =>
                    s.UserId == userId &&
                    s.Id == request.Id &&
                    !s.DeletedTime.HasValue,
                    cancellationToken: cancellationToken)
                ?? throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageNotFound);

            updateEvent.Name = updateEventRequest.Name;
            updateEvent.Note = updateEventRequest.Note;
            updateEvent.Amount = updateEventRequest.Amount;
            updateEvent.StartDate = new DateTimeOffset(
                updateEventRequest.StartDate.Date, TimeSpan.FromHours(7)).ToUniversalTime();
            updateEvent.EndDate = new DateTimeOffset(
                updateEventRequest.EndDate.Date.AddDays(1).AddTicks(-1), TimeSpan.FromHours(7)).ToUniversalTime();

            var today = DateTimeOffset.UtcNow.Date;

            if (updateEvent.StartDate.Date <= today)
            { 
                updateEvent.Status = EventStatus.Active.ToString(); 
            }
            else
            { 
                updateEvent.Status = EventStatus.NotStarted.ToString(); 
            }

            updateEvent.UpdateModifiedProperties(null, userId.ToString());

            var transactionDate = await UnitOfWork.GetRepository<Transaction>()
                .Entities
                .Where(s => 
                    s.EventId == updateEvent.Id &&
                    !s.DeletedTime.HasValue)
                .OrderByDescending(s => s.TransactionDate)
                .Select(s => (DateTimeOffset?)s.TransactionDate)
                .FirstOrDefaultAsync(cancellationToken);

            if (transactionDate.HasValue && transactionDate.Value.Date < updateEventRequest.StartDate.ToUniversalTime().Date)
            {
                throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageEventUpdateTime);
            }          

            UnitOfWork.BeginTransaction();
            try
            {
                await UnitOfWork.SaveAsync();

                UnitOfWork.CommitTransaction();
                return true;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to update Event. {GmailMessage}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
