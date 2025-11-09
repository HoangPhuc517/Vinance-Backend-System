
namespace ExpenseAssistant.Application.Handlers.ReportTypes
{
    public class UpdateReportTypeCommandHandler : IRequestHandler<UpdateReportTypeCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateReportTypeCommandHandler> _logger;
        private readonly IMapper _mapper;
        private readonly IUserContextService _userContextService;
        public UpdateReportTypeCommandHandler(IUnitOfWork unitOfWork, ILogger<UpdateReportTypeCommandHandler> logger, IMapper mapper , IUserContextService userContextService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
            _userContextService = userContextService;
        }
        public async Task Handle(UpdateReportTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var repo = _unitOfWork.GetRepository<ReportType>();

                var reportTypeEntity = await repo.Entities
                                                 .FirstOrDefaultAsync(_ => _.Id == request.Id,
                                                                            cancellationToken);
                if (reportTypeEntity == null)
                {
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);
                }

                var checkName = await repo.Entities
                                    .FirstOrDefaultAsync(_ => _.Name == request.reportTypeRequest.Name
                                                           && _.Id != request.Id,
                                                           cancellationToken);

                if (checkName != null)
                {
                    throw new BaseException(StatusCodes.Status409Conflict, ErrorMessages.ErrorMessageAlreadyReportTypeName);
                }

                var userId = _userContextService.GetUserId();
                if (userId == null)
                {
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
                }

                _mapper.Map(request.reportTypeRequest, reportTypeEntity);
                reportTypeEntity.UpdateModifiedProperties(null, userId.ToString());

                await repo.UpdateAsync(reportTypeEntity);
                await _unitOfWork.SaveAsync();
            }

            catch(BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {loger}", ex.ErrorMessage);
                throw;
            }

            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while UPDATING report type");
                throw;
            }
        }
    }
}
