using ExpenseAssistant.Application.DTOs.Responses.SavingGoals;
using ExpenseAssistant.Domain.Enums.SavingType;
using MediatR;

namespace ExpenseAssistant.Application.Queries.SavingGoals
{
	public class GetSavingTypesQuery : IRequest<List<SavingTypeResponse>>
	{
		public SavingTypeStatus? Status { get; }

		public GetSavingTypesQuery(SavingTypeStatus? status)
		{
			Status = status;
		}

		public GetSavingTypesQuery()
		{
		}
	}
}

