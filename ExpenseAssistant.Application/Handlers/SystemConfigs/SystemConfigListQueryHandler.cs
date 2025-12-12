namespace ExpenseAssistant.Application.Handlers.SystemConfigs
{
    public class SystemConfigListQueryHandler : IRequestHandler<SystemConfigsQuery, BasePaginatedList<SystemConfigResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<SystemConfigListQueryHandler> _logger;
        public SystemConfigListQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<SystemConfigListQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }
        public async Task<BasePaginatedList<SystemConfigResponse>> Handle(SystemConfigsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var param = request.Request;

                var systemConfigEntitys = await _unitOfWork.GetRepository<SystemConfig>()
                                                     .GetPaginationWithIncludesAsync
                                                     (
                                                             keyword: param.KeyWord,
                                                             predicate: _ => !_.DeletedTime.HasValue,
                                                             includes: null,
                                                             pageIndex: param.PageIndex,
                                                             pageSize: param.PageSize,
                                                             orderBy: _ => _.Key,
                                                             isDescending: false,
                                                             cancellationToken: cancellationToken
                                                     );
                                
                var result = _mapper.Map<BasePaginatedList<SystemConfigResponse>>(systemConfigEntitys);
                return result;

            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {GmailMessage}", ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while GETTING SystemConfigs");
                throw;
            }
        }
    }
}
