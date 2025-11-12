
namespace ExpenseAssistant.Application.Handlers.Account
{
    public class AccountListQueryHandler : IRequestHandler<AccountListQuery, BasePaginatedList<AccountResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<AccountListQueryHandler> _logger;
        public AccountListQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<AccountListQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }
        public async Task<BasePaginatedList<AccountResponse>> Handle(AccountListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var repo = _unitOfWork.GetRepository<User>();
                var param = request.AccountRequest;
                var pagingEntity = await repo.GetPaginationWithIncludesAsync(
                                            keyword: param.Keyword,
                                            predicate: a => 
                                                (param.Status == null ||
                                                (param.Status == AccountStatus.Active && !a.DeletedTime.HasValue) ||
                                                (param.Status == AccountStatus.Deleted && a.DeletedTime.HasValue)) 
                                             && (param.UserId == null || a.Id == param.UserId),
                                            includes: a => a.Include(u => u.Profile),
                                            pageIndex: param.PageIndex,
                                            pageSize: param.PageSize,
                                            orderBy: a => a.FullName,
                                            isDescending: param.OrderByNameDes.Value,
                                            cancellationToken: cancellationToken);

                var result = _mapper.Map<BasePaginatedList<AccountResponse>>(pagingEntity);

                return result;
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {message}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while GETTING Account List.");
                throw;
            }
        }
    }
}
