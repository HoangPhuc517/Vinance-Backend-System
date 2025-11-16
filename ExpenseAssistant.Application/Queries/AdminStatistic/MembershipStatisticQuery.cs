using ExpenseAssistant.Application.DTOs.Requests.Membership;

namespace ExpenseAssistant.Application.Queries.AdminStatistic
{
	public class MembershipStatisticQuery : IRequest<BasePaginatedList<MembershipStatisticResponse>>
	{
		public GetMembershipStatisticRequest filter { get; set; }

		public MembershipStatisticQuery(GetMembershipStatisticRequest req)
		{
			filter = req;
		}
	}
}
