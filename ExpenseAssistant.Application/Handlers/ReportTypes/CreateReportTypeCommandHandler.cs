namespace ExpenseAssistant.Application.Handlers.ReportTypes
{
    public class CreateReportTypeCommandHandler : IRequestHandler<CreateReportTypeCommand, Guid>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateReportTypeCommandHandler> _logger;
        private readonly IMapper _mapper;
        public CreateReportTypeCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateReportTypeCommandHandler> logger, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(CreateReportTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var repo = _unitOfWork.GetRepository<ReportType>();

                var checkDub = await repo.Entities
                                        .FirstOrDefaultAsync(_ => _.Name == request.reportTypeRequest.Name,
                                                             cancellationToken);

                if (checkDub != null)
                {
                    throw new BaseException(StatusCodes.Status409Conflict, ErrorMessages.ErrorMessageAlreadyReportTypeName);
                }

                var reportTypeEntity = _mapper.Map<ReportType>(request.reportTypeRequest);
                await repo.InsertAsync(reportTypeEntity);
                await _unitOfWork.SaveAsync();
                return reportTypeEntity.Id;
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {loger}", ex.ErrorMessage);
                throw;
            }

            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while CREATING report type");
                throw;
            }
        }
    }
}
