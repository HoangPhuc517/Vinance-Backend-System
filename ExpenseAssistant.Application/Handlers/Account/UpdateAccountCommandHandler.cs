
namespace ExpenseAssistant.Application.Handlers.Account
{
    public class UpdateAccountCommandHandler : IRequestHandler<UpdateAccountCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateAccountCommandHandler> _logger;
        private readonly IUserContextService _userContextService;

        public UpdateAccountCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UpdateAccountCommandHandler> logger, IUserContextService userContextService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _userContextService = userContextService;
        }

        public async Task Handle(UpdateAccountCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = _userContextService.GetUserId();
                if (userId == null || userId == Guid.Empty)
                {
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
                }

                var repo = _unitOfWork.GetRepository<User>();

                var account = await repo.Entities
                                        .Include(u => u.Profile)
                                        .FirstOrDefaultAsync(a => a.Id == userId, cancellationToken);
                if (account == null)
                {
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);
                }
                _mapper.Map(request.UpdateAccountRequest, account);

                account.Profile.DOB = request.UpdateAccountRequest.DOB.ToUniversalTime();
                account.LastUpdatedTime = DateTimeOffset.UtcNow;

                await repo.UpdateAsync(account);
                await _unitOfWork.SaveAsync();
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {message}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while UPDATING Account.");
                throw;
            }
        }
    }
}
