using ExpenseAssistant.Application.DTOs.Requests.Statistics;
using ExpenseAssistant.Application.DTOs.Responses.Statistics;

namespace ExpenseAssistant.Application.Queries.AdminStatistic
{
	public class RevenueStatisticQuery : IRequest<RevenueStatisticResponse>
	{
		public RevenueStatisticRequest Request { get; set; }

		public RevenueStatisticQuery(RevenueStatisticRequest request)
		{
			Request = request;
		}
	}
}
