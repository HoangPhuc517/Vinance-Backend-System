namespace ExpenseAssistant.Application.Utils.Implements
{
    public class SavingGoalUtil : ISavingGoalUtil
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<SavingGoalUtil> _logger;
        private readonly TimeProvider _timeProvider;
        private readonly IFirebaseService _firebaseService;

        public SavingGoalUtil(IUnitOfWork unitOfWork, ILogger<SavingGoalUtil> logger, TimeProvider timeProvider, IFirebaseService firebaseService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _timeProvider = timeProvider;
            _firebaseService = firebaseService;
        }

        public async Task CheckAndUpdateStatus()
        {
            try
            {
                var now = _timeProvider.GetUtcNow();
                var endSavingGoals = await _unitOfWork.GetRepository<SavingGoal>()
                    .Entities
                    .Where(b => 
                        b.EndDate < now && 
                        b.Status != SavingGoalStatus.UnCompleted.ToString() && 
                        b.Status != SavingGoalStatus.Completed.ToString() && 
                        !b.DeletedTime.HasValue)
                    .Include(b => b.SavingType)
                    .ToListAsync();

                foreach (var savingGoal in endSavingGoals)
                {
                    savingGoal.Status = SavingGoalStatus.UnCompleted.ToString();
                    await SendSavingGoalNotification(
                        savingGoal.Id,
                        "Mục tiêu tiết kiệm đã kết thúc",
                        $"Mục tiêu tiết kiệm '{savingGoal.SavingType.Name}' đã kết thúc."
                    );
                }

                var startSavingGoals = await _unitOfWork.GetRepository<SavingGoal>()
                    .Entities
                    .Where(b => 
                        b.StartDate <= now && 
                        b.EndDate >= now && 
                        !b.DeletedTime.HasValue && 
                        b.Status != SavingGoalStatus.Completed.ToString() &&
                        b.Status != SavingGoalStatus.NotStarted.ToString())
                    .Include(b => b.SavingType)
                    .ToListAsync();

                foreach (var savingGoal in startSavingGoals)
                {
                    savingGoal.Status = SavingGoalStatus.Active.ToString();
                    await SendSavingGoalNotification(
                        savingGoal.Id,
                        "Mục tiêu tiết kiệm đã bắt đầu",
                        $"Mục tiêu tiết kiệm '{savingGoal.SavingType.Name}' đã bắt đầu."
                    );
                }

                await _unitOfWork.SaveAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to Check and Update Saving goal Status. {GmailMessage}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }

        public async Task SendSavingGoalNotification(Guid savingGoalId, string title, string message)
        {
            var deviceTokens = await _unitOfWork.GetRepository<SavingGoal>()
                .Entities
                .Where(s =>
                    s.SavingTypeId == savingGoalId
                    && !s.DeletedTime.HasValue
                )
                .Include(s => s.User)
                .SelectMany(s => s.User.UserDevices
                    .Select(device => new
                    {
                        Device = device.DeviceToken,
                        s.Id
                    })
                )
                .ToListAsync();

            if (!deviceTokens.Any())
                return;

            var sendTasks = deviceTokens
                .Select(d =>
                    _firebaseService.SendNotificationAsync(
                        d.Device,
                        title,
                        message,
                        new Dictionary<string, string>
                        {
                            ["savingGoalId"] = savingGoalId.ToString()
                        }));

            await Task.WhenAll(sendTasks);
        }
    }
}
