using ExpenseAssistant.Application.Commands.Event;
using ExpenseAssistant.Application.DTOs.Responses.Event;
using ExpenseAssistant.Domain.Enums.Event;

namespace ExpenseAssistant.Application.Handlers.Events
{
    public class CompleteEventCommandHandler : IRequestHandler<CompleteEventCommand, GetEventDetailResponse>
    {
        private readonly ILogger<CompleteEventCommandHandler> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;
        private readonly IMapper _mapper;

        public CompleteEventCommandHandler(ILogger<CompleteEventCommandHandler> logger, IUnitOfWork unitOfWork, IUserContextService userContextService, IMapper mapper)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
            _mapper = mapper;
        }
        public async Task<GetEventDetailResponse> Handle(CompleteEventCommand request, CancellationToken cancellationToken)
        {
            Guid? userId = _userContextService.GetUserId();
            if (userId == null || userId == Guid.Empty)
                throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var completeEvent = await _unitOfWork.GetRepository<Event>()
                .Entities
                .FirstOrDefaultAsync(s => 
                    s.UserId == userId && 
                    s.Id == request.Id &&
                    !s.DeletedTime.HasValue, 
                    cancellationToken: cancellationToken);

            if (completeEvent == null)
                throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageNotFound);

            completeEvent.Status = EventStatus.Completed.ToString();
            completeEvent.UpdateModifiedProperties(null, userId.ToString());

            try
            {
                await _unitOfWork.SaveAsync();
                var result = _mapper.Map<GetEventDetailResponse>(completeEvent);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to complete budget for user {CategoryType}", userId);
                _unitOfWork.RollBack();
                throw;
            }
        }
    }
}
