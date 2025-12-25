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

        /// <summary>
        /// Generates notification message when Saving Goal reaches milestones (50%, 80%, 100%)
        /// </summary>
        public static string GenerateSavingGoalNotificationMessage(decimal amountAvailable, decimal targetAmount, decimal oldAmountAvailable)
        {
            // Thông báo 100% - Hoàn thành mục tiêu
            if (amountAvailable >= targetAmount && oldAmountAvailable < targetAmount)
            {
                return "Chúc mừng! Bạn đã hoàn thành mục tiêu tiết kiệm.";
            }
            // Thông báo 80% - Gần hoàn thành
            else if (amountAvailable >= targetAmount * 0.8m && oldAmountAvailable < targetAmount * 0.8m)
            {
                return "Tuyệt vời! Bạn đã tiết kiệm được 80% mục tiêu rồi.";
            }
            // Thông báo 50% - Đạt nửa chặng đường
            else if (amountAvailable >= targetAmount * 0.5m && oldAmountAvailable < targetAmount * 0.5m)
            {
                return "Bạn đã tiết kiệm được 50% mục tiêu. Cố lên!";
            }

            return string.Empty;
        }

        /// <summary>
        /// Checks saving goal progress when a transaction is created and generates notifications for milestones
        /// </summary>
        public async Task<(List<string> UserDeviceToken, Dictionary<Guid, string> Messages)> CheckSavingGoalAsync(TransactionCreatedEvent transaction)
        {
            var notifications = new Dictionary<Guid, string>();
            var users = new List<string>();

            // Nếu transaction không liên quan đến Saving Goal thì bỏ qua
            if (!transaction.SavingGoalId.HasValue)
                return (users, notifications);

            try
            {
                var savingGoalEntity = await _unitOfWork.GetRepository<SavingGoal>()
                    .Entities
                    .Where(sg =>
                        sg.Id == transaction.SavingGoalId.Value &&
                        !sg.DeletedTime.HasValue)
                    .FirstOrDefaultAsync();

                if (savingGoalEntity == null)
                    return (users, notifications);

                var oldAmountAvailable = savingGoalEntity.AmountAvailable;
                savingGoalEntity.AmountAvailable += transaction.Amount;

                var message = GenerateSavingGoalNotificationMessage(
                    savingGoalEntity.AmountAvailable,
                    savingGoalEntity.TargetAmount,
                    oldAmountAvailable);

                if (!string.IsNullOrEmpty(message))
                {
                    notifications.Add(savingGoalEntity.Id, message);
                }

                if (notifications.Count > 0)
                {
                    users = await _unitOfWork.GetRepository<User>()
                        .Entities
                        .Include(u => u.UserDevices)
                        .Where(u => u.Id == transaction.UserId && !u.DeletedTime.HasValue && u.IsActive)
                        .SelectMany(u => u.UserDevices.Select(d => d.DeviceToken))
                        .ToListAsync();
                }

                await _unitOfWork.SaveAsync();

                return (users, notifications);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to check and update Saving Goal. {GmailMessage}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
