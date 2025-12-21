namespace ExpenseAssistant.Application.Handlers.Banks
{
    public class BankListQueryHandler : IRequestHandler<BankListQuery, List<BankResponse>>
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<BankListQueryHandler> _logger;
        private readonly IUserContextService _userContextService;

        public BankListQueryHandler(IMapper mapper, IUnitOfWork unitOfWork, ILogger<BankListQueryHandler> logger, IUserContextService userContextService)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _logger = logger;
            _userContextService = userContextService;
        }

        public async Task<List<BankResponse>> Handle(BankListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = _userContextService.GetUserId();
                if (userId == null || userId == Guid.Empty)
                {
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
                }


                var banks = await _unitOfWork.GetRepository<Bank>()
                                         .Entities
                                         .Include(b => b.Wallet)
                                         .Where(b => b.UserId == userId
												  && !b.DeletedTime.HasValue
                                                  && (request.IsUnLinked == false || b.Wallet == null))
                                         .OrderByDescending(b => b.CreatedTime)
                                         .ToListAsync(cancellationToken);

                var bankResponses = _mapper.Map<List<BankResponse>>(banks);

                

                return bankResponses.OrderBy(_ => _.IsLinked)
                                    .ThenByDescending(_ => _.CreatedTime)
                                    .ToList();
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {message}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while GETTING Banks.");
                throw;
            }
        }
    }
}

