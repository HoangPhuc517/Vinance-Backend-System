using ExpenseAssistant.Application.DTOs.Responses.AdminStatistic;
using ExpenseAssistant.Application.Queries.AdminStatistic;

namespace ExpenseAssistant.Application.Handlers.AdminStatistic
{
    public class AdvertiseStatisticQueryHandler(ILogger<AdvertiseStatisticQueryHandler> logger, IUnitOfWork unitOfWork) : IRequestHandler<AdvertiseStatisticQuery, AdvertiseStatisticResponse>
    {
        private ILogger<AdvertiseStatisticQueryHandler> Logger => logger;
        private IUnitOfWork UnitOfWork => unitOfWork;

        public async Task<AdvertiseStatisticResponse> Handle(AdvertiseStatisticQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var totalAdvertises = await UnitOfWork.GetRepository<Advertise>()
                    .Entities
                    .Where(a => !a.DeletedTime.HasValue)
                    .CountAsync(cancellationToken);

                var notStartedAdvertises = await UnitOfWork.GetRepository<Advertise>()
                    .Entities
                    .Where(a => a.Status == AdvertiseStatus.NotStarted.ToString() && !a.DeletedTime.HasValue)
                    .CountAsync(cancellationToken);

                var activeAdvertises = await UnitOfWork.GetRepository<Advertise>()
                    .Entities
                    .Where(a => a.Status == AdvertiseStatus.Active.ToString() && !a.DeletedTime.HasValue)
                    .CountAsync(cancellationToken);

                var completedAdvertises = await UnitOfWork.GetRepository<Advertise>()
                    .Entities
                    .Where(a => a.Status == AdvertiseStatus.Completed.ToString() && !a.DeletedTime.HasValue)
                    .CountAsync(cancellationToken);

                var response = new AdvertiseStatisticResponse
                {
                    TotalAdvertises = totalAdvertises,
                    NotStartedAdvertises = notStartedAdvertises,
                    ActiveAdvertises = activeAdvertises,
                    CompletedAdvertises = completedAdvertises,
                };
                return response;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error occurred while handling AdvertiseStatisticQuery");
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.INTERNAL_SERVER_ERROR);
            }
        }
    }
}
