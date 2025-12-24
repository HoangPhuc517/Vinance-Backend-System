namespace ExpenseAssistant.Application.Utils.Implements
{
    public class UserUtil : IUserUtil
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UserUtil> _logger;
        private readonly TimeProvider _timeProvider;
        public UserUtil(IUnitOfWork unitOfWork, ILogger<UserUtil> logger, TimeProvider timeProvider)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _timeProvider = timeProvider;
        }

        public async Task CheckUserLastAccessTime()
        {
            _unitOfWork.BeginTransaction();
            try
            {
                var now = DateTimeOffset.UtcNow;
                var timeRange = now.AddDays(-90);
                var users = await _unitOfWork.GetRepository<User>()
                    .Entities
                    .Where(u => 
                        !u.DeletedTime.HasValue && 
                        u.IsActive && 
                        u.LastAccessTime.Value.Date == timeRange.Date)
                    .ToListAsync();

                var periodicTransactionRepo = _unitOfWork.GetRepository<PeriodicTransaction>();

                foreach (var user in users)
                {
                    user.IsActive = false;
                    var userPeriodicTransactions = await periodicTransactionRepo
                        .Entities
                        .Where(p => p.UserId == user.Id && !p.DeletedTime.HasValue && p.IsActive)
                        .ToListAsync();

                    foreach (var transaction in userPeriodicTransactions)
                    {
                        transaction.IsActive = false;
                        transaction.UpdateModifiedProperties(null, "System");
                    }
                }
                await _unitOfWork.SaveAsync();
                _unitOfWork.CommitTransaction();
            }
            catch (Exception ex)
            {
                _unitOfWork.RollBack();
                _logger.LogError(ex, "Failed to check user last access date. {GmailMessage}", ex.Message);
                throw;
            }
        }
    }
}
