namespace ExpenseAssistant.Application.Utils.Implements
{
    public class AdvertiseUtil : IAdvertiseUtil
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<AdvertiseUtil> _logger;
        private readonly TimeProvider _timeProvider;
        public AdvertiseUtil(IUnitOfWork unitOfWork, ILogger<AdvertiseUtil> logger, TimeProvider timeProvider)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _timeProvider = timeProvider;
        }

        public async Task CheckAndUpdateStatus()
        {
            try
            {
                var now = _timeProvider.GetUtcNow();
                var endAdvertises = await _unitOfWork.GetRepository<Advertise>()
                    .Entities
                    .Where(b => 
                        b.EndDate < now &&
                        b.Status != AdvertiseStatus.Completed.ToString()
                        && !b.DeletedTime.HasValue)
                    .ToListAsync();

                foreach (var advertise in endAdvertises)
                {
                    advertise.Status = AdvertiseStatus.Completed.ToString();
                }

                var startAdvertises = await _unitOfWork.GetRepository<Advertise>()
                    .Entities
                    .Where(b => 
                        b.StartDate <= now && 
                        b.EndDate >= now && 
                        b.Status != AdvertiseStatus.Active.ToString() &&
                        !b.DeletedTime.HasValue)
                    .ToListAsync();

                foreach (var advertise in startAdvertises)
                {
                    advertise.Status = AdvertiseStatus.Active.ToString();
                }

                await _unitOfWork.SaveAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to Check and Update Advertise Status. {GmailMessage}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
