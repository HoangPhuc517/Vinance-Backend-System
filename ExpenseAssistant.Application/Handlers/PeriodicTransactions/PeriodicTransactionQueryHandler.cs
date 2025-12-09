namespace ExpenseAssistant.Application.Handlers.PeriodicTransactions
{
    public class PeriodicTransactionQueryHandler : IRequestHandler<PeriodicTransactionQuery, BasePaginatedList<PeriodicTransactionResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IUserContextService _userContextService;
        private readonly ICategoryUtil _categoryUtil;
        private readonly ILogger<PeriodicTransactionQueryHandler> _logger;
        public PeriodicTransactionQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, IUserContextService userContextService, ICategoryUtil categoryUtil, ILogger<PeriodicTransactionQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userContextService = userContextService;
            _categoryUtil = categoryUtil;
            _logger = logger;
        }
        public async Task<BasePaginatedList<PeriodicTransactionResponse>> Handle(PeriodicTransactionQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var param = request.QueryParameters;
                var userId = _userContextService.GetUserId();
                if (userId == null)
                {
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
                }
                var periodicTransactions = await _unitOfWork
                            .GetRepository<PeriodicTransaction>()
                            .GetPaginationWithIncludesAsync
                            (   keyword: param.Keyword,
                                predicate: p => p.UserId == userId
                                            && (param.Id == null || p.Id == param.Id)
                                            && (param.TypeOfPeriod == null || p.TypeOfPeriod == param.TypeOfPeriod.ToString())
                                            && (param.IsActive == null || p.IsActive == param.IsActive)
                                            && (param.CategoryId == null || p.CategoryId == param.CategoryId)
                                            && !p.DeletedTime.HasValue,
                                includes: null,
                                pageIndex: param.PageIndex,
                                pageSize: param.PageSize,
                                orderBy: _ => _.CreatedTime,
                                isDescending: param.OrderByTransactionDateDesc ?? false,
                                cancellationToken: cancellationToken
                            );
                var cateIdList = periodicTransactions.Items
                                                     .Select(pt => pt.CategoryId)
                                                     .Distinct()
                                                     .ToList();

                var cates = await _categoryUtil.GetCategoriesAsync(cateIdList, userId.Value);

                var result = _mapper.Map<BasePaginatedList<PeriodicTransactionResponse>>(periodicTransactions);

                foreach (var t in result.Items)
                {
                    if (cates.TryGetValue(t.Category.Id, out var category))
                    {
                        t.Category.Name = category.Name;
                        t.Category.Icon = category.Icon;
                        t.Category.Type = category.Type;
                    }
                    else
                    {
                        t.Category.Name = "Không xác định";
                        t.Category.Icon = null;
                        t.Category.Type = null;
                    }
                }
                return result;
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {message}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while GETTING periodic transactions.");
                throw;
            }
        }
    }
}
