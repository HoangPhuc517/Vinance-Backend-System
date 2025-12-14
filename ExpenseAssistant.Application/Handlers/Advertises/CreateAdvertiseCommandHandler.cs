using ExpenseAssistant.Domain.Entities;
using ExpenseAssistant.Domain.Enums.Budget;

namespace ExpenseAssistant.Application.Handlers.Advertises
{
    public class CreateAdvertiseCommandHandler(ILogger<CreateAdvertiseCommandHandler> logger, IUserContextService userContextService, IUnitOfWork unitOfWork, IMapper mapper, ICloudinaryService cloudinaryService) : IRequestHandler<CreateAdvertiseCommand, Guid>
    {
        private ILogger<CreateAdvertiseCommandHandler> Logger => logger;
        private IUserContextService UserContextService => userContextService;
        private IMapper Mapper => mapper;
        private IUnitOfWork UnitOfWork => unitOfWork;
        private ICloudinaryService CloudinaryService => cloudinaryService;

        public async Task<Guid> Handle(CreateAdvertiseCommand request, CancellationToken cancellationToken)
        {
            Guid? userId = UserContextService.GetUserId();
            if (userId == null || userId == Guid.Empty)
                throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var createAdvertiseRequest = request.AdvertiseRequest;

            var advertise = Mapper.Map<Advertise>(createAdvertiseRequest);
            advertise.StartDate = new DateTimeOffset(advertise.StartDate.Date, TimeSpan.FromHours(7)).ToUniversalTime(); 
            advertise.EndDate = new DateTimeOffset(advertise.EndDate.Date.AddDays(1).AddTicks(-1), TimeSpan.FromHours(7)).ToUniversalTime();
            var today = DateTimeOffset.UtcNow.Date;

            if (advertise.StartDate > today)
            {
                advertise.Status = BudgetStatus.NotStarted.ToString();
            }

            advertise.ImageUrl = await CloudinaryService.UploadImageAsync(createAdvertiseRequest.ImageUrl, null);
            advertise.CreatedBy = userId.ToString();
            try
            {
                await UnitOfWork.GetRepository<Advertise>().InsertAsync(advertise);
                await UnitOfWork.SaveAsync();
                return advertise.Id;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to create Advertise. {GmailMessage}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
