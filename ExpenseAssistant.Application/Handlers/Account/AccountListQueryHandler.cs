
using System.Linq.Expressions;

namespace ExpenseAssistant.Application.Handlers.Account
{
    public class AccountListQueryHandler : IRequestHandler<AccountListQuery, BasePaginatedList<GetListAccountResponse>>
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
        public async Task<BasePaginatedList<GetListAccountResponse>> Handle(AccountListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var repo = _unitOfWork.GetRepository<User>();
                var param = request.AccountRequest;

                Expression<Func<User, object>> orderBy = param.SortBy switch
                {
                    AccountSortBy.FullName => x => x.FullName!,
                    AccountSortBy.CreatedTime => x => x.CreatedTime,
                    _ => x => x.CreatedTime
                };

                var pagingEntity = await repo.GetPaginationWithIncludesAsync(
                                            keyword: param.Keyword,
                                            predicate: a => 
                                                    (param.IsActive == null || a.IsActive == param.IsActive)
                                                    &&
                                                    (param.EmailConfirmed == null || a.EmailConfirmed == param.EmailConfirmed)
                                                    &&
                                                    (param.TwoFactorEnabled == null || a.TwoFactorEnabled == param.TwoFactorEnabled),
                                            includes: a => a.Include(u => u.Profile),
                                            pageIndex: param.PageIndex,
                                            pageSize: param.PageSize,
                                            orderBy: orderBy,
                                            isDescending: param.IsDescending,
                                            cancellationToken: cancellationToken);

                var result = _mapper.Map<BasePaginatedList<GetListAccountResponse>>(pagingEntity);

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
