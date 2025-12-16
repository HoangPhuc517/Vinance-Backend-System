namespace ExpenseAssistant.Application.Handlers.Reports
{
    public class CreateReportCommandHandler : IRequestHandler<CreateReportCommand, Guid>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateReportCommandHandler> _logger;
        private readonly ICloudinaryService _cloudinaryService;
        public CreateReportCommandHandler(IUnitOfWork unitOfWork, IUserContextService userContextService, IMapper mapper, ILogger<CreateReportCommandHandler> logger, ICloudinaryService cloudinaryService)
        {
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
            _mapper = mapper;
            _logger = logger;
            _cloudinaryService = cloudinaryService;
        }

        public async Task<Guid> Handle(CreateReportCommand request, CancellationToken cancellationToken)
        {
            string? link = null;

            try
            {
                var userId = _userContextService.GetUserId();
                if (userId == null)
                {
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
                }

                var param = request.CreateReportRequest;

                var repo = _unitOfWork.GetRepository<Report>();

                var reportEntity = _mapper.Map<Report>(param);

                if (param.AttachmentFile != null)
                {
                    link = await _cloudinaryService.UploadAttachmentAsync(param.AttachmentFile);
                    reportEntity.Attachment = link;
                }

                reportEntity.UserId = userId.Value;

                await repo.InsertAsync(reportEntity);
                await _unitOfWork.SaveAsync();

                return reportEntity.Id;

            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {GmailMessage}", ex.ErrorMessage);
                if (link != null)
                {
                    await _cloudinaryService.DeleteFileAsync(link);
                }
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while CREATING report.");
                if (link != null)
                {
                    await _cloudinaryService.DeleteFileAsync(link);
                }
                throw;
            }
        }
    }
}
