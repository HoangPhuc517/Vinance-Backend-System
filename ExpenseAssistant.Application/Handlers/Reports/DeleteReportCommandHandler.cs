namespace ExpenseAssistant.Application.Handlers.Reports
{
    public class DeleteReportCommandHandler : IRequestHandler<DeleteReportCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICloudinaryService _cloudinaryService;
        private readonly IUserContextService _userContextService;
        private readonly ILogger<DeleteReportCommandHandler> _logger;
        public DeleteReportCommandHandler(IUnitOfWork unitOfWork, IUserContextService userContextService, ILogger<DeleteReportCommandHandler> logger, ICloudinaryService cloudinaryService)
        {
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
            _logger = logger;
            _cloudinaryService = cloudinaryService;
        }
        public async Task Handle(DeleteReportCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = _userContextService.GetUserId();
                if (userId == null)
                {
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
                }
                var repo = _unitOfWork.GetRepository<Report>();
                var reportEntity = await repo.Entities
                                       .FirstOrDefaultAsync(_ => _.Id == request.ReportId
                                                          && _.UserId == userId
                                                          && !_.DeletedTime.HasValue,
                                                          cancellationToken);
                if (reportEntity == null)
                {
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);
                }

                if (reportEntity.Status != ReportStatus.Pending.ToString())
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageCannotDeleteReport);
                }

                if (!string.IsNullOrWhiteSpace(reportEntity.Attachment))
                {
                    await _cloudinaryService.DeleteFileAsync(reportEntity.Attachment);
                }

                await repo.DeleteAsync(reportEntity.Id);

                await _unitOfWork.SaveAsync();
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {GmailMessage}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while DELETING report");
                throw;
            }
        }
    }
}
