using ExpenseAssistant.Domain.Enums.Report;

namespace ExpenseAssistant.Application.Handlers.Reports
{
    public class UpdateReportCommandHandler : IRequestHandler<UpdateReportCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateReportCommandHandler> _logger;
        private readonly ICloudinaryService cloudinaryService;
        public UpdateReportCommandHandler(IUnitOfWork unitOfWork, IUserContextService userContextService, IMapper mapper, ILogger<UpdateReportCommandHandler> logger, ICloudinaryService cloudinaryService)
        {
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
            _mapper = mapper;
            _logger = logger;
            this.cloudinaryService = cloudinaryService;
        }
        public async Task Handle(UpdateReportCommand request, CancellationToken cancellationToken)
        {
            string? link = null;
            try
            {
                var userId = _userContextService.GetUserId();
                if (userId == null)
                {
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
                }
                var param = request.UpdateReportRequest;
                var repo = _unitOfWork.GetRepository<Report>();

                var reportEntity = await repo.Entities
                                             .FirstOrDefaultAsync(_ => _.Id == request.Id 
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

                _mapper.Map(param, reportEntity);

                if (param.AttachmentFile != null)
                {
                    link = await cloudinaryService.UploadAttachmentAsync(param.AttachmentFile);
                    if (!string.IsNullOrWhiteSpace(reportEntity.Attachment))
                    {
                        await cloudinaryService.DeleteFileAsync(reportEntity.Attachment);
                    }
                    reportEntity.Attachment = link;
                }

                reportEntity.UpdateModifiedProperties(null, userId.ToString());

                await repo.UpdateAsync(reportEntity);
                await _unitOfWork.SaveAsync();
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {GmailMessage}", ex.ErrorMessage);
                if (link != null)
                {
                    await cloudinaryService.DeleteFileAsync(link);
                }
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while UPDATING report");
                if (link != null)
                {
                    await cloudinaryService.DeleteFileAsync(link);
                }
                throw;
            }
        }
    }
}
