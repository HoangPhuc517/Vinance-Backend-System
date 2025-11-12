
namespace ExpenseAssistant.Application.Handlers.Account
{
    public class AccountDetailQueryHandler : IRequestHandler<AccountDetailQurery, AccountResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<AccountDetailQueryHandler> _logger;
        private readonly IUserContextService _userContextService;
        public AccountDetailQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<AccountDetailQueryHandler> logger, IUserContextService userContextService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _userContextService = userContextService;
        }
        public async Task<AccountResponse> Handle(AccountDetailQurery request, CancellationToken cancellationToken)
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
                                        .FirstOrDefaultAsync(a => a.Id == userId,
                                        cancellationToken);

                if (account == null)
                {
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);
                }
                var accountResponse = _mapper.Map<AccountResponse>(account);

                return accountResponse;

            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {message}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while GETTING AccountRequest Detail.");
                throw;
            }
        }
    }
}
