
using Microsoft.Extensions.Logging;

namespace ExpenseAssistant.Application.Handlers.ReportTypes
{
    public class DeleteReportTypeCommandHandler : IRequestHandler<DeleteReportTypeCommand>
    {
        private readonly ILogger<DeleteReportTypeCommandHandler> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;

        public DeleteReportTypeCommandHandler(IUnitOfWork unitOfWork, ILogger<DeleteReportTypeCommandHandler> logger, IUserContextService userContextService)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
        }

        public async Task Handle(DeleteReportTypeCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = _userContextService.GetUserId();
                if (userId == null)
                {
                    throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);
                }
                var repo = _unitOfWork.GetRepository<ReportType>();

                var reportType = await repo.Entities
                                           .FirstOrDefaultAsync(_ => _.Id == request.Id,
                                                                       cancellationToken);
                if (reportType == null)
                {
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);
                }


                reportType.UpdateIsDeleted(true, userId.ToString());
                await repo.UpdateAsync(reportType);
                await _unitOfWork.SaveAsync();

            }

            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {loger}", ex.ErrorMessage);
                throw;
            }

            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while DELETE report type");
                throw;
            }

        }
    }
}
