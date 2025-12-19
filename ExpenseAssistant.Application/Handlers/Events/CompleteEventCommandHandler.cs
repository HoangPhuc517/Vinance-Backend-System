using ExpenseAssistant.Application.Commands.Event;

namespace ExpenseAssistant.Application.Handlers.Events
{
    public class CompleteEventCommandHandler(ILogger<CompleteEventCommandHandler> logger, IUnitOfWork unitOfWork, IUserContextService userContextService) : IRequestHandler<CompleteEventCommand, bool>
    {
        private ILogger<CompleteEventCommandHandler> Logger => logger;
        private IUserContextService UserContextService => userContextService;
        private IUnitOfWork UnitOfWork => unitOfWork;

        public async Task<bool> Handle(CompleteEventCommand request, CancellationToken cancellationToken)
        {
            Guid? userId = UserContextService.GetUserId()
                ?? throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var completeEvent = await UnitOfWork.GetRepository<Event>()
                .Entities
                .FirstOrDefaultAsync(s => 
                    s.UserId == userId && 
                    s.Id == request.Id &&
                    s.Status == EventStatus.Active.ToString() &&
                    !s.DeletedTime.HasValue, 
                    cancellationToken: cancellationToken)
                ?? throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageNotFound);

            completeEvent.Status = EventStatus.Completed.ToString();
            completeEvent.UpdateModifiedProperties(null, userId.ToString());

            try
            {
                await UnitOfWork.SaveAsync();
                return true;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to complete Event. {GmailMessage}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
