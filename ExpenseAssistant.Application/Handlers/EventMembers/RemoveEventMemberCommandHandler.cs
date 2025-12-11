namespace ExpenseAssistant.Application.Handlers.EventMembers
{
    public class RemoveEventMemberCommandHandler : IRequestHandler<RemoveEventMemberCommand, bool>
    {
        private readonly ILogger<RemoveEventMemberCommandHandler> _logger;
        private readonly IUserContextService _userContextService;
        private readonly IUnitOfWork _unitOfWork;
        public RemoveEventMemberCommandHandler(ILogger<RemoveEventMemberCommandHandler> logger, IUnitOfWork unitOfWork, IUserContextService userContextService)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
        }

        public async Task<bool> Handle(RemoveEventMemberCommand request, CancellationToken cancellationToken)
        {
            var userId = _userContextService.GetUserId()
                ?? throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var existingEvent = await _unitOfWork.GetRepository<Event>()
                .Entities
                .FirstOrDefaultAsync(s => 
                    s.Id == request.EventId && 
                    s.UserId == userId &&
                    !s.DeletedTime.HasValue, cancellationToken)
                ?? throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidData);

            var eventMember = await _unitOfWork.GetRepository<EventMember>()
                .Entities
                .FirstOrDefaultAsync(s =>
                    s.UserId == request.UserId &&
                    s.EventId == existingEvent.Id &&
                    !s.DeletedTime.HasValue, cancellationToken)
                ?? throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidData);

            var checkTransaction = await _unitOfWork.GetRepository<Transaction>()
                .Entities
                .FirstOrDefaultAsync(s =>
                    s.EventId == request.EventId &&
                    s.UserId == request.UserId &&
                    !s.DeletedTime.HasValue, cancellationToken);

            if (checkTransaction != null)
            {
                throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageDeleteEventMember);
            }
            eventMember.UpdateIsDeleted(true, userId.ToString());
            try
            {
                await _unitOfWork.SaveAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, "Error when remove event member", ex);
                throw;
            }
        }
    }
}
