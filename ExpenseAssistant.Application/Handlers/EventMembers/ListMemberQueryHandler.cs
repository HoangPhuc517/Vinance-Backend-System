namespace ExpenseAssistant.Application.Handlers.EventMembers
{
    public class ListMemberQueryHandler : IRequestHandler<ListMemberQuery, ListMemberResponse>
    {
        private readonly ILogger<ListMemberQueryHandler> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;

        public ListMemberQueryHandler(ILogger<ListMemberQueryHandler> logger, IUnitOfWork unitOfWork, IUserContextService userContextService)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
        }
        public async Task<ListMemberResponse> Handle(ListMemberQuery request, CancellationToken cancellationToken)
        {
            try
            {
                Guid? userId = _userContextService.GetUserId()
                    ?? throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

                var existingEvent = await _unitOfWork.GetRepository<Event>()
                    .Entities
                    .Include(e => e.User)
                    .Include(e => e.EventMembers.Where(em => !em.DeletedTime.HasValue))
                        .ThenInclude(em => em.User)
                    .FirstOrDefaultAsync(s => s.Id == request.Id && !s.DeletedTime.HasValue)
                    ?? throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidData);

                var result = new ListMemberResponse
                {
                    Owner = new MemberInforDetail
                    {
                        Id = existingEvent.UserId,
                        FullName = (userId == existingEvent.UserId) ? existingEvent.User.FullName + " (Bạn)" : existingEvent.User.FullName,
                        AvatarUrl = existingEvent.User?.AvatarUrl ?? "",
                    },
                    IsOwner = existingEvent.UserId == userId
                };

                var members = existingEvent.EventMembers
                    .Select(s => s.User)
                    .Where(s => s.Id != existingEvent.UserId && !s.DeletedTime.HasValue);

                if (members.Any())
                {
                    result.Members = new();
                    foreach (var member in members.Take(5))
                    {
                        result.Members.Add(new MemberInforDetail
                        {
                            Id = member.Id,
                            FullName = (userId == member.Id) ? member.FullName + " (Bạn)" : member.FullName,
                            AvatarUrl = member.AvatarUrl ?? "",
                        });
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, "Error when get event members", ex);
                throw;
            }
        }
    }
}
