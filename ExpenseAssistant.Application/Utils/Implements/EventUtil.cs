using ExpenseAssistant.Domain.Enums.Event;

namespace ExpenseAssistant.Application.Utils.Implements
{
    public class EventUtil : IEventUtil
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<EventUtil> _logger;
        private readonly TimeProvider _timeProvider;
        public EventUtil(IUnitOfWork unitOfWork, ILogger<EventUtil> logger, TimeProvider timeProvider)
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
                var endEventUtils = await _unitOfWork.GetRepository<Event>()
                    .Entities
                    .Where(b => b.EndDate < now && !b.DeletedTime.HasValue)
                    .ToListAsync();

                foreach (var userEvent in endEventUtils)
                {
                    userEvent.Status = EventStatus.Completed.ToString();
                }

                var startEvents = await _unitOfWork.GetRepository<Event>()
                    .Entities
                    .Where(b => b.StartDate <= now && b.EndDate >= now && !b.DeletedTime.HasValue && b.Status != EventStatus.Completed.ToString())
                    .ToListAsync();

                foreach (var userEvent in startEvents)
                {
                    userEvent.Status = EventStatus.Active.ToString();
                }

                await _unitOfWork.SaveAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to Check and Update Event Status. {GmailMessage}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
