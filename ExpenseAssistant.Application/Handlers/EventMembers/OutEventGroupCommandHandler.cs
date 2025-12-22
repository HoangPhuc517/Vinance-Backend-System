namespace ExpenseAssistant.Application.Handlers.EventMembers
{
    public class OutEventGroupCommandHandler : IRequestHandler<OutEventGroupCommand, bool>
    {
        private readonly ILogger<OutEventGroupCommandHandler> _logger;
        private readonly IUserContextService _userContextService;
        private readonly IUnitOfWork _unitOfWork;
        public OutEventGroupCommandHandler(ILogger<OutEventGroupCommandHandler> logger, IUnitOfWork unitOfWork, IUserContextService userContextService) 
        { 
            _logger = logger;
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
        }

        public async Task<bool> Handle(OutEventGroupCommand request, CancellationToken cancellationToken)
        {
            var userId = _userContextService.GetUserId() 
                ?? throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var existingEvent = await _unitOfWork.GetRepository<Event>()
                .Entities
                .FirstOrDefaultAsync(s => s.Id == request.Id && !s.DeletedTime.HasValue, cancellationToken)
                ?? throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidData);

            var eventMember = await _unitOfWork.GetRepository<EventMember>()
                .Entities
                .FirstOrDefaultAsync(s =>
                    s.UserId == userId &&
                    s.EventId == existingEvent.Id &&
                    !s.DeletedTime.HasValue, cancellationToken)
                ?? throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidData);

            var checkTransaction = await _unitOfWork.GetRepository<Transaction>()
                .Entities
                .AnyAsync(s => 
                    s.UserId == userId && 
                    s.EventId == request.Id && 
                    !s.DeletedTime.HasValue,
                    cancellationToken);

            if (checkTransaction)
            {
                throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageOutEventGroup);
            }
            eventMember.UpdateIsDeleted(true, userId.ToString());
            try
            {
                await _unitOfWork.SaveAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, "Error when out event group", ex);
                throw;
            }
        }
    }
}
