using ExpenseAssistant.Application.DTOs.Requests.SavingGoals;
using ExpenseAssistant.Application.DTOs.Responses.SavingGoals;

namespace ExpenseAssistant.Application.Queries.SavingGoals
{
	public class GetSavingTransactionsQuery : IRequest<BasePaginatedList<GetSavingTransactionsResponse>>
	{
		public Guid Id { get; set; }
		public GetSavingTransactionsRequest Filter { get; set; }

		public GetSavingTransactionsQuery(Guid id, GetSavingTransactionsRequest request)
		{
			Id = id;
			Filter = request;
		}
	}
}
