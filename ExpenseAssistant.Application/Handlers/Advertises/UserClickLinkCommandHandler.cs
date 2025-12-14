namespace ExpenseAssistant.Application.Handlers.Advertises
{
    public class UserClickLinkCommandHandler(ILogger<UserClickLinkCommandHandler> logger, IUnitOfWork unitOfWork) : IRequestHandler<UserClickLinkCommand, string>
    {
        private ILogger<UserClickLinkCommandHandler> Logger => logger;
        private IUnitOfWork UnitOfWork => unitOfWork;

        public async Task<string> Handle(UserClickLinkCommand request, CancellationToken cancellationToken)
        {
            var updateAdvertise = await UnitOfWork.GetRepository<Advertise>().Entities.FirstOrDefaultAsync(s => s.Id == request.Id && !s.DeletedTime.HasValue, cancellationToken: cancellationToken)
                ?? throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageNotFound);

            updateAdvertise.ClickCount++;
            try
            {
                await UnitOfWork.SaveAsync();
                return updateAdvertise.RedirectUrl;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to change click count Advertise. {GmailMessage}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
