namespace ExpenseAssistant.Application.Handlers.Reports
{
    public class ReportQueryHandler : IRequestHandler<ReportQuery, BasePaginatedList<ReportResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IUserContextService _userContextService;
        private readonly ILogger<ReportQueryHandler> _logger;

        public ReportQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, IUserContextService userContextService, ILogger<ReportQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _userContextService = userContextService;
            _logger = logger;
        }

        public async Task<BasePaginatedList<ReportResponse>> Handle(ReportQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var param = request.GetReportRequest;
                var role = _userContextService.GetRoles().FirstOrDefault();
                if (role == null)
                {
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
                }

                if (role != RoleEnum.Admin.ToString() && param.UserId.HasValue)
                {
                    throw new BaseException(StatusCodes.Status403Forbidden, ErrorMessages.ErrorMessageNoPermission);
                }

                var userId = _userContextService.GetUserId();

                if (role == RoleEnum.Admin.ToString())
                {
                    userId = param.UserId;
                }

                var repo = _unitOfWork.GetRepository<Report>();

                var paginatedList = await repo.GetPaginationWithIncludesAsync(
                    keyword: param.Keyword,
                    predicate: r => (userId == null || r.UserId == userId)
                                 && (param.ReportTypeId == null || r.ReportTypeId == param.ReportTypeId)
                                 && (param.ReportId == null || r.Id == param.ReportId)
                                 && (param.IsReply == null
                                      || (param.IsReply == true && r.Reply != null)
                                      || (param.IsReply == false && r.Reply == null)
                                    )
                                 && (param.Status == null || r.Status == param.Status.ToString())
                                 && (!r.DeletedTime.HasValue),
                    includes: r => r.Include(x => x.ReportType)
                                    .Include(x => x.User),
                    pageSize: param.PageSize,
                    pageIndex: param.PageIndex,
                    orderBy: param.OrderByDateDesc != null ? (r => r.LastUpdatedTime) : null,
                    isDescending: param.OrderByDateDesc ?? false,
                    cancellationToken: cancellationToken
                );

                var mappedList = _mapper.Map<BasePaginatedList<ReportResponse>>(paginatedList);

                return mappedList;

            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {loger}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while FETCHING reports");
                throw;
            }
        }
    }
}
