namespace ExpenseAssistant.Application.Handlers.ReportTypes
{
    public class ReportTypeQueryHandler : IRequestHandler<ReportTypeQuery, BasePaginatedList<ReportTypeResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<ReportTypeQueryHandler> _logger;
        public ReportTypeQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<ReportTypeQueryHandler> logger)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<BasePaginatedList<ReportTypeResponse>> Handle(ReportTypeQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var param = request.GetReportTypeRequest;
                var reportTypePagging = await _unitOfWork.GetRepository<ReportType>()
                                             .GetPaginationWithIncludesAsync
                                             (
                                                keyword: param.KeyWord,
                                                predicate: _ => !_.DeletedTime.HasValue,
                                                includes: null,
                                                pageSize: param.PageSize,
                                                pageIndex: param.PageIndex,
                                                orderBy: param.OrderByName == true ? (_ => _.Name) : null,
                                                isDescending: param.OrderByName == null ? false : false,
                                                cancellationToken: cancellationToken
                                             );
                var result = _mapper.Map<BasePaginatedList<ReportTypeResponse>>(reportTypePagging);

                return result;
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {loger}", ex.ErrorMessage);
                throw;
            }

            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while GETTING report type");
                throw;
            }
        }
    }
}
