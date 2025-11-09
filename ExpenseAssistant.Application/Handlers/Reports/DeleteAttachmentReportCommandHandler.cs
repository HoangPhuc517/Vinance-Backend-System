
using ExpenseAssistant.Domain.Enums.Report;

namespace ExpenseAssistant.Application.Handlers.Reports
{
    public class DeleteAttachmentReportCommandHandler : IRequestHandler<DeleteAttachmentReportCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICloudinaryService _cloudinaryService;
        private readonly IUserContextService _userContextService;
        private readonly ILogger<DeleteAttachmentReportCommandHandler> _logger;

        public DeleteAttachmentReportCommandHandler(
            IUnitOfWork unitOfWork,
            ICloudinaryService cloudinaryService,
            IUserContextService userContextService,
            ILogger<DeleteAttachmentReportCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _cloudinaryService = cloudinaryService;
            _userContextService = userContextService;
            _logger = logger;
        }

        public async Task Handle(DeleteAttachmentReportCommand request, CancellationToken cancellationToken)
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
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageCannotUpdateReport);
                }
                if (string.IsNullOrWhiteSpace(reportEntity.Attachment))
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageNoAttachmentToDelete);
                }

                await _cloudinaryService.DeleteFileAsync(reportEntity.Attachment);

                reportEntity.Attachment = null;

                reportEntity.UpdateModifiedProperties(null, userId.ToString());

                await repo.UpdateAsync(reportEntity);
                await _unitOfWork.SaveAsync();

            }
            catch(BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {loger}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while DELETING attachment from report");
                throw;
            }
        }
    }
}
