using ExpenseAssistant.Application.Commands.Event;

namespace ExpenseAssistant.Application.Handlers.Events
{
    public class UpdateEventCommandHandler : IRequestHandler<UpdateEventCommand, bool>
    {
        private readonly ILogger<UpdateEventCommandHandler> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;
        private readonly IMapper _mapper;

        public UpdateEventCommandHandler(ILogger<UpdateEventCommandHandler> logger, IUnitOfWork unitOfWork, IUserContextService userContextService, IMapper mapper)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
            _mapper = mapper;
        }
        public async Task<bool> Handle(UpdateEventCommand request, CancellationToken cancellationToken)
        {
            Guid? userId = _userContextService.GetUserId();
            if (userId == null || userId == Guid.Empty)
                throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var updateEventRequest = request.UpdateEventRequest;

            var updateEvent = await _unitOfWork.GetRepository<Event>()
                .Entities
                .FirstOrDefaultAsync(s =>
                    s.UserId == userId &&
                    s.Id == request.Id &&
                    !s.DeletedTime.HasValue,
                    cancellationToken: cancellationToken);

            if (updateEvent == null)
                throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageNotFound);

            updateEvent.Name = updateEventRequest.Name;
            updateEvent.Note = updateEventRequest.Note;
            updateEvent.Amount = updateEventRequest.Amount;
            updateEvent.StartDate = new DateTimeOffset(
                updateEventRequest.StartDate.Date, TimeSpan.FromHours(7)).ToUniversalTime();
            updateEvent.EndDate = new DateTimeOffset(
                updateEventRequest.EndDate.Date.AddDays(1).AddTicks(-1), TimeSpan.FromHours(7)).ToUniversalTime();
            updateEvent.UpdateModifiedProperties(null, userId.ToString());

            var transactionList = await _unitOfWork.GetRepository<Transaction>()
                .Entities
                .Where(s => 
                    s.UserId == userId && 
                    s.TransactionDate.HasValue &&
                    s.EventId == updateEvent.Id &&
                    !s.DeletedTime.HasValue)
                .ToListAsync(cancellationToken: cancellationToken);

            foreach (var transaction in transactionList)
            {
                var transactionDate = transaction.TransactionDate.Value.Date;

                if (transactionDate < updateEventRequest.StartDate.Date ||
                    transactionDate > updateEventRequest.EndDate.Date)
                {
                    transaction.UpdateModifiedProperties(null, userId.ToString());
                }
            }            

            _unitOfWork.BeginTransaction();
            try
            {
                await _unitOfWork.SaveAsync();

                _unitOfWork.CommitTransaction();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update event for user {UserId}", userId);
                _unitOfWork.RollBack();
                throw;
            }
        }
    }
}
