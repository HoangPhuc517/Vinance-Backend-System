using ExpenseAssistant.Application.DTOs.Responses.SePay;

namespace ExpenseAssistant.Application.Queries.SePay
{
    public class GenerateQRCodeQuery : IRequest<string>
    {
        public decimal Amount { get; }
        public Guid SavingGoalId { get; }

        public GenerateQRCodeQuery(decimal amount, Guid savingGoalId)
        {
            Amount = amount;
            SavingGoalId = savingGoalId;
        }
    }
}

