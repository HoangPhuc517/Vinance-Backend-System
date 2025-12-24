namespace ExpenseAssistant.Application.Utils.Implements
{
    public class EventUtil : IEventUtil
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFirebaseService _firebaseService;
        private readonly ILogger<EventUtil> _logger;
        private readonly TimeProvider _timeProvider;
        public EventUtil(IUnitOfWork unitOfWork, ILogger<EventUtil> logger, TimeProvider timeProvider, IFirebaseService firebaseService)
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
                var endEventUtils = await _unitOfWork.GetRepository<Event>()
                    .Entities
                    .Where(b => b.EndDate < now && b.Status != EventStatus.Completed.ToString() && !b.DeletedTime.HasValue)
                    .ToListAsync();

                foreach (var userEvent in endEventUtils)
                {
                    userEvent.Status = EventStatus.Completed.ToString();
                    await SendEventNotification(
                        userEvent.Id,
                        "Sự kiện đã hoàn thành",
                        $"Sự kiện '{userEvent.Name}' đã kết thúc."
                    );
                }

                var startEvents = await _unitOfWork.GetRepository<Event>()
                    .Entities
                    .Where(b => b.StartDate <= now && b.EndDate >= now && !b.DeletedTime.HasValue && b.Status != EventStatus.NotStarted.ToString())
                    .ToListAsync();

                foreach (var userEvent in startEvents)
                {
                    userEvent.Status = EventStatus.Active.ToString();
                    await SendEventNotification(
                        userEvent.Id, 
                        "Sự kiện đã bắt đầu", 
                        $"Sự kiện '{userEvent.Name}' đã bắt đầu."
                    );
                }

                await _unitOfWork.SaveAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to Check and Update Event Status. {GmailMessage}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }

        public async Task SendEventNotification(Guid eventId, string title, string message)
        {
            var hasMembers = await _unitOfWork.GetRepository<EventMember>()
                .Entities
                .AnyAsync(em =>
                    em.EventId == eventId &&
                    !em.DeletedTime.HasValue);

            IQueryable<UserDevice> deviceQuery;

            if (hasMembers)
            {
                // Event group → gửi cho members
                deviceQuery = _unitOfWork.GetRepository<EventMember>()
                    .Entities
                    .Where(em =>
                        em.EventId == eventId &&
                        !em.DeletedTime.HasValue &&
                        em.User != null)
                    .SelectMany(em => em.User.UserDevices);
            }
            else
            {
                // Event cá nhân → gửi cho owner
                deviceQuery = _unitOfWork.GetRepository<Event>()
                    .Entities
                    .Where(e =>
                        e.Id == eventId &&
                        !e.DeletedTime.HasValue &&
                        e.User != null)
                    .SelectMany(e => e.User.UserDevices);
            }

            var deviceTokens = await deviceQuery
                .Where(d => !string.IsNullOrWhiteSpace(d.DeviceToken))
                .Select(d => d.DeviceToken)
                .Distinct()
                .ToListAsync();

            if (!deviceTokens.Any())
                return;

            var sendTasks = deviceTokens
                .Select(token =>
                    _firebaseService.SendNotificationAsync(
                        token, 
                        title, 
                        message,
                        new Dictionary<string, string>
                        {
                            ["eventId"] = eventId.ToString()
                        }));

            await Task.WhenAll(sendTasks);
        }
    }
}
