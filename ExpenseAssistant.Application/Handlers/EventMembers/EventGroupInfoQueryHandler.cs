namespace ExpenseAssistant.Application.Handlers.EventMembers
{
    public class EventGroupInfoQueryHandler : IRequestHandler<EventGroupInforQuery, EventGroupInforResponse>
    {
        private readonly ILogger<EventGroupInfoQueryHandler> _logger;
        private readonly IUnitOfWork _unitOfWork;

        public EventGroupInfoQueryHandler(ILogger<EventGroupInfoQueryHandler> logger, IUnitOfWork unitOfWork) 
        { 
            _logger = logger;
            _unitOfWork = unitOfWork;
        }
        public async Task<EventGroupInforResponse> Handle(EventGroupInforQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var existingEvent = await _unitOfWork.GetRepository<Event>()
                    .Entities
                    .Include(e => e.User)
                    .Include(e => e.EventMembers)
                    .ThenInclude(em => em.User)
                    .FirstOrDefaultAsync(s => s.Id == request.Id && !s.DeletedTime.HasValue)
                    ?? throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidData);

                var result = new EventGroupInforResponse
                {
                    Id = request.Id,
                    Name = existingEvent.Name,
                    Note = existingEvent.Note,
                    StartDate = existingEvent.StartDate,
                    EndDate = existingEvent.EndDate,
                    Owner = new MemberInfo
                    {
                        FullName = existingEvent.User.FullName,
                        AvatarUrl = existingEvent.User?.AvatarUrl ?? "",
                    }
                };

                var members = existingEvent.EventMembers
                    .Select(s => s.User)
                    .Where(s => s.Id != existingEvent.UserId && !s.DeletedTime.HasValue);

                if (members.Any())
                {
                    result.Members = new();
                    foreach (var member in members.Take(5))
                    {
                        result.Members.Add(new MemberInfo
                        {
                            FullName = member.FullName,
                            AvatarUrl = member.AvatarUrl ?? "",
                        });
                    }
                }

                result.TotalMembers = members.Count() + 1;
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, "Error when get event group infor", ex);
                throw;
            }
        }
    }
}
