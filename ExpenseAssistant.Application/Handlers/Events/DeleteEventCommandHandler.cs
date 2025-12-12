using ExpenseAssistant.Application.Commands.Event;

namespace ExpenseAssistant.Application.Handlers.Events
{
    public class DeleteEventCommandHandler(ILogger<DeleteEventCommandHandler> logger, IUnitOfWork unitOfWork, IUserContextService userContextService) : IRequestHandler<DeleteEventCommand, bool>
    {
        private ILogger<DeleteEventCommandHandler> Logger => logger;
        private IUserContextService UserContextService => userContextService;
        private IUnitOfWork UnitOfWork => unitOfWork;

        public async Task<bool> Handle(DeleteEventCommand request, CancellationToken cancellationToken)
        {
            Guid? userId = UserContextService.GetUserId();
            if (userId == null || userId == Guid.Empty)
                throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var deleteEvent = await UnitOfWork.GetRepository<Event>()
                                     .Entities
                                     .FirstOrDefaultAsync(s => s.Id == request.Id && !s.DeletedTime.HasValue && s.UserId == userId, cancellationToken: cancellationToken)
                              ?? throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

            var checkEventTransactions = await UnitOfWork.GetRepository<Transaction>()
                                                .Entities
                                                .FirstOrDefaultAsync(s => s.EventId == deleteEvent.Id && !s.DeletedTime.HasValue, cancellationToken: cancellationToken);
            if (checkEventTransactions != null)
            {
                throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageDeleteEvent);
            }

            deleteEvent.UpdateIsDeleted(true, userId.ToString());
            try
            {
                await UnitOfWork.SaveAsync();
                return true;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to delete Event. {GmailMessage}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
