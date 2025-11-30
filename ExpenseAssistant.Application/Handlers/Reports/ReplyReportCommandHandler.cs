
namespace ExpenseAssistant.Application.Handlers.Reports
{
    public class ReplyReportCommandHandler : IRequestHandler<ReplyReportCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ReplyReportCommandHandler> _logger;
        public ReplyReportCommandHandler(IUnitOfWork unitOfWork, ILogger<ReplyReportCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task Handle(ReplyReportCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var param = request.ReplyReportRequest;
                var repo = _unitOfWork.GetRepository<Report>();
                var reportEntity = await repo.Entities
                                         .FirstOrDefaultAsync(_ => _.Id == param.ReportId
                                                                && !_.DeletedTime.HasValue,
                                                                cancellationToken);
                if (reportEntity == null)
                {
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);
                }
                if (reportEntity.Status != ReportStatus.Pending.ToString())
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageCannotReplyReport);
                }

                reportEntity.Status = param.Status.ToString();
                reportEntity.Reply = param.ReplyContent;
                reportEntity.ReplyDate = DateTimeOffset.UtcNow;

                await repo.UpdateAsync(reportEntity);
                await _unitOfWork.SaveAsync();
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {loger}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while REPLYING report");
                throw;
            }
        }
    }
}
