namespace ExpenseAssistant.Application.Utils.Implements
{
    public class SavingGoalUtil : ISavingGoalUtil
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<SavingGoalUtil> _logger;
        private readonly TimeProvider _timeProvider;
        public SavingGoalUtil(IUnitOfWork unitOfWork, ILogger<SavingGoalUtil> logger, TimeProvider timeProvider)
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
                var endSavingGoals = await _unitOfWork.GetRepository<SavingGoal>()
                    .Entities
                    .Where(b => b.EndDate < now && !b.DeletedTime.HasValue)
                    .ToListAsync();

                foreach (var savingGoal in endSavingGoals)
                {
                    savingGoal.Status = SavingGoalStatus.UnCompleted.ToString();
                }

                var startSavingGoals = await _unitOfWork.GetRepository<SavingGoal>()
                    .Entities
                    .Where(b => b.StartDate <= now && b.EndDate >= now && !b.DeletedTime.HasValue && b.Status != SavingGoalStatus.Completed.ToString())
                    .ToListAsync();

                foreach (var savingGoal in startSavingGoals)
                {
                    savingGoal.Status = EventStatus.Active.ToString();
                }

                await _unitOfWork.SaveAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to Check and Update Saving goal Status. {GmailMessage}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
