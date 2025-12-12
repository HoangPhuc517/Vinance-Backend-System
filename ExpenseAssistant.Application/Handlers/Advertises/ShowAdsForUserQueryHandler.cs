using ExpenseAssistant.Application.Queries.Advertise;

namespace ExpenseAssistant.Application.Handlers.Advertises
{
    public class ShowAdsForUserQueryHandler(ILogger<ShowAdsForUserQueryHandler> logger, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<ShowAdsForUserQuery, List<ShowAdsForUserResponse>>
    {
        private ILogger<ShowAdsForUserQueryHandler> Logger => logger;
        private IMapper Mapper => mapper;
        private IUnitOfWork UnitOfWork => unitOfWork;
        public async Task<List<ShowAdsForUserResponse>> Handle(ShowAdsForUserQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var advertiseActive = await UnitOfWork.GetRepository<Advertise>().Entities.Where(s => !s.DeletedTime.HasValue && s.Status == AdvertiseStatus.Active.ToString()).ToListAsync(cancellationToken);

                var response = Mapper.Map<List<ShowAdsForUserResponse>>(advertiseActive);

                return response;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to get Advertise list. {GmailMessage}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
