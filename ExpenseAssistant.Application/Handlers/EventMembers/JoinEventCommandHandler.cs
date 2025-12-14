namespace ExpenseAssistant.Application.Handlers.EventMembers
{
    public class JoinEventCommandHandler : IRequestHandler<JoinEventCommand, Guid>
    {
        private readonly ILogger<JoinEventCommandHandler> _logger;
        private readonly IUserContextService _userContextService;
        private readonly IUnitOfWork _unitOfWork;

        public JoinEventCommandHandler(ILogger<JoinEventCommandHandler> logger, IUserContextService userContextService, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _userContextService = userContextService;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(JoinEventCommand request, CancellationToken cancellationToken)
        {
            var userId = _userContextService.GetUserId();
            if (userId == null) throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var existingEvent = await _unitOfWork.GetRepository<Event>()
                .Entities
                .Include(e => e.EventMembers)
                .FirstOrDefaultAsync(s => s.Id == request.Id && !s.DeletedTime.HasValue)
                ?? throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidData);

            var existingMember = await _unitOfWork.GetRepository<EventMember>()
                .Entities.FirstOrDefaultAsync(s => s.EventId == request.Id && s.UserId == userId.Value && !s.DeletedTime.HasValue);

            if (existingMember != null)
            {
                return request.Id;
            }

            try
            {
                var eventMember = new EventMember
                {
                    JoinDate = DateTimeOffset.UtcNow,
                    UserId = userId.Value,
                    EventId = existingEvent.Id,
                };

                var hasAnyMember = await _unitOfWork.GetRepository<EventMember>()
                    .Entities
                    .AnyAsync(s =>
                        s.EventId == existingEvent.Id &&
                        !s.DeletedTime.HasValue,
                        cancellationToken);

                if (!hasAnyMember)
                {
                    var eventOwner = new EventMember
                    {
                        JoinDate = existingEvent.CreatedTime,
                        UserId = existingEvent.UserId,
                        EventId = existingEvent.Id,
                    };
                    await _unitOfWork.GetRepository<EventMember>().InsertAsync(eventOwner);
                }


                await _unitOfWork.GetRepository<EventMember>().InsertAsync(eventMember);
                await _unitOfWork.SaveAsync();

                return existingEvent.Id;
            } catch (Exception ex)
            {
                _logger.LogError(ex.Message, "Error when join event", ex);
                throw;
            }
        }
    }
}
