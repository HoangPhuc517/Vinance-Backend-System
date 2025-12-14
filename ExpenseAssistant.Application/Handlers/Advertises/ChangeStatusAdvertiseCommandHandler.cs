namespace ExpenseAssistant.Application.Handlers.Advertises
{
    public class ChangeStatusAdvertiseCommandHandler(ILogger<ChangeStatusAdvertiseCommandHandler> logger, IUserContextService userContextService, IUnitOfWork unitOfWork) : IRequestHandler<ChangeStatusAdvertiseCommand, bool>
    {
        private ILogger<ChangeStatusAdvertiseCommandHandler> Logger => logger;
        private IUserContextService UserContextService => userContextService;
        private IUnitOfWork UnitOfWork => unitOfWork;

        public async Task<bool> Handle(ChangeStatusAdvertiseCommand request, CancellationToken cancellationToken)
        {
            Guid? userId = UserContextService.GetUserId();
            if (userId == null || userId == Guid.Empty)
                throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var updateAdvertise = await UnitOfWork.GetRepository<Advertise>().Entities.FirstOrDefaultAsync(s => s.Id == request.ChangeStatusAdvertise.Id && !s.DeletedTime.HasValue, cancellationToken: cancellationToken)
                ?? throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageNotFound);

            if (request.ChangeStatusAdvertise.IsActive) 
            {                 
                updateAdvertise.Status = AdvertiseStatus.Active.ToString();
            }
            else
            {
                updateAdvertise.Status = AdvertiseStatus.Stopped.ToString();
            }

            updateAdvertise.UpdateModifiedProperties(null, userId.ToString());
            try
            {
                await UnitOfWork.SaveAsync();
                return true;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to change status Advertise. {GmailMessage}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
