using ExpenseAssistant.Domain.Entities;
using ExpenseAssistant.Domain.Enums.Budget;

namespace ExpenseAssistant.Application.Handlers.Advertises
{
    public class UpdateAdvertiseCommandHandler(ILogger<UpdateAdvertiseCommandHandler> logger, IUserContextService userContextService, IUnitOfWork unitOfWork, ICloudinaryService cloudinaryService) : IRequestHandler<UpdateAdvertiseCommand, bool>
    {
        private ILogger<UpdateAdvertiseCommandHandler> Logger => logger;
        private IUserContextService UserContextService => userContextService;
        private IUnitOfWork UnitOfWork => unitOfWork;
        private ICloudinaryService CloudinaryService => cloudinaryService;

        public async Task<bool> Handle(UpdateAdvertiseCommand request, CancellationToken cancellationToken)
        {
            Guid? userId = UserContextService.GetUserId();
            if (userId == null || userId == Guid.Empty)
                throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var updateRequest = request.AdvertiseRequest;

            var updateAdvertise = await UnitOfWork.GetRepository<Advertise>().Entities.FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken: cancellationToken)
                ?? throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageNotFound);

            updateAdvertise.Title = updateRequest.Title;
            updateAdvertise.Description = updateRequest.Description;
            updateAdvertise.StartDate = updateRequest.StartDate;
            updateAdvertise.EndDate = updateRequest.EndDate;
            updateAdvertise.RedirectUrl = updateRequest.RedirectUrl;

            updateAdvertise.StartDate = new DateTimeOffset(updateAdvertise.StartDate.Date, TimeSpan.FromHours(7)).ToUniversalTime();
            var today = DateTimeOffset.UtcNow.Date;

            if (updateAdvertise.StartDate > today)
            {
                updateAdvertise.Status = AdvertiseStatus.NotStarted.ToString();
            } else if (updateAdvertise.StartDate <= today)
            {
                updateAdvertise.Status = AdvertiseStatus.Active.ToString();
            }

            if (updateRequest.ImageUrl != null)
            {
                updateAdvertise.ImageUrl = await CloudinaryService.UploadImageAsync(updateRequest.ImageUrl, null);
            }

            updateAdvertise.UpdateModifiedProperties(null, userId.ToString());
            try
            {
                await UnitOfWork.SaveAsync();
                return true;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to update Advertise. {Message}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
