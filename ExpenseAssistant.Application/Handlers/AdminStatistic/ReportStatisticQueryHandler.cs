using ExpenseAssistant.Application.DTOs.Responses.AdminStatistic;
using ExpenseAssistant.Application.Queries.AdminStatistic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseAssistant.Application.Handlers.AdminStatistic
{
    public class ReportStatisticQueryHandler(ILogger<ReportStatisticQueryHandler> logger, IUnitOfWork unitOfWork) : IRequestHandler<ReportStatisticQuery, ReportStatisticResponse>
    {
        private ILogger<ReportStatisticQueryHandler> Logger => logger;
        private IUnitOfWork UnitOfWork => unitOfWork;

        public async Task<ReportStatisticResponse> Handle(ReportStatisticQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var totalReports = await UnitOfWork.GetRepository<Report>().
                    Entities.
                    Where(r => !r.DeletedTime.HasValue).
                    CountAsync(cancellationToken);
                var unresolvedReports = await UnitOfWork.GetRepository<Report>().
                    Entities.
                    Where(r => !r.DeletedTime.HasValue && r.Status == ReportStatus.Pending.ToString()).
                    CountAsync(cancellationToken);

                var resolvedReports = totalReports - unresolvedReports;

                var response = new ReportStatisticResponse
                {
                    TotalReports = totalReports,
                    ResolvedReports = resolvedReports,
                    UnresolvedReports = unresolvedReports
                };

                return response;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error occurred while handling ReportStatisticQuery");
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.INTERNAL_SERVER_ERROR);
            }
        }
    }
}
