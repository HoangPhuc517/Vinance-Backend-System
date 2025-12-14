using AutoMapper;
using ExpenseAssistant.Application.Commands.Event;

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
            updateEvent.UpdateModifiedProperties(null, userId.ToString());

            var transactionList = await UnitOfWork.GetRepository<Transaction>()
                .Entities
                .Where(s => 
                    s.UserId == userId && 
                    s.EventId == updateEvent.Id &&
                    !s.DeletedTime.HasValue)
                .OrderBy(s => s.TransactionDate)
                .ToListAsync(cancellationToken: cancellationToken);

            foreach (var transaction in transactionList)
            {
                var transactionDate = transaction.TransactionDate.Date;

                if (transactionDate < updateEventRequest.StartDate.Date) {
                    if (request.IsDelete) 
                    {
                        transaction.UpdateIsDeleted(true, userId.ToString());
                    } else
                    {
                        throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageEventUpdateTime);
                    }

                    
                }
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
