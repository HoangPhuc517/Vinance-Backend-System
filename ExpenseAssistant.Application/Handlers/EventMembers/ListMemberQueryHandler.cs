namespace ExpenseAssistant.Application.Handlers.EventMembers
{
    public class ListMemberQueryHandler : IRequestHandler<ListMemberQuery, ListMemberResponse>
    {
        private readonly ILogger<ListMemberQueryHandler> _logger;
        private readonly IUnitOfWork _unitOfWork;

        public ListMemberQueryHandler(ILogger<ListMemberQueryHandler> logger, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }
        public async Task<ListMemberResponse> Handle(ListMemberQuery request, CancellationToken cancellationToken)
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

                var result = new ListMemberResponse
                {
                    Owner = new MemberInforDetail
                    {
                        Id = existingEvent.UserId,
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
                        result.Members.Add(new MemberInforDetail
                        {
                            Id = member.Id,
                            FullName = member.FullName,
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
