using ExpenseAssistant.Application.Commands.Event;

namespace ExpenseAssistant.Application.Handlers.Events
{
    public class DeleteEventCommandHandler : IRequestHandler<DeleteEventCommand, bool>
    {
        private readonly ILogger<DeleteEventCommandHandler> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;
        private readonly IMapper _mapper;

        public DeleteEventCommandHandler(ILogger<DeleteEventCommandHandler> logger, IUnitOfWork unitOfWork, IUserContextService userContextService, IMapper mapper)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
            _mapper = mapper;
        }
        public async Task<bool> Handle(DeleteEventCommand request, CancellationToken cancellationToken)
        {
            Guid? userId = _userContextService.GetUserId();
            if (userId == null || userId == Guid.Empty)
                throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var deleteEvent = await _unitOfWork.GetRepository<Event>()
                                     .Entities
                                     .FirstOrDefaultAsync(s => s.Id == request.Id && !s.DeletedTime.HasValue && s.UserId == userId, cancellationToken: cancellationToken);
            if (deleteEvent == null) throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

            deleteEvent.UpdateIsDeleted(true, userId.ToString());
            try
            {
                await _unitOfWork.SaveAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                throw;
            }
        }
    }
}
