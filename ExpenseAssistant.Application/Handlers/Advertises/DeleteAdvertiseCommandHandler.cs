namespace ExpenseAssistant.Application.Handlers.Advertises
{
    public class DeleteAdvertiseCommandHandler(ILogger<DeleteAdvertiseCommandHandler> logger, IUserContextService userContextService, IUnitOfWork unitOfWork) : IRequestHandler<DeleteAdvertiseCommand, bool>
    {
        private ILogger<DeleteAdvertiseCommandHandler> Logger => logger;
        private IUserContextService UserContextService => userContextService;
        private IUnitOfWork UnitOfWork => unitOfWork;

        public async Task<bool> Handle(DeleteAdvertiseCommand request, CancellationToken cancellationToken)
        {
            Guid? userId = UserContextService.GetUserId()
                ?? throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var advertise = await UnitOfWork.GetRepository<Advertise>()
                                     .Entities
                                     .FirstOrDefaultAsync(s => s.Id == request.Id && !s.DeletedTime.HasValue, cancellationToken: cancellationToken)
                         ?? throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

            advertise.UpdateIsDeleted(true, userId.ToString());
            try
            {
                await UnitOfWork.GetRepository<Advertise>().UpdateAsync(advertise);
                await UnitOfWork.SaveAsync();
                return true;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to delete Advertise. {GmailMessage}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
