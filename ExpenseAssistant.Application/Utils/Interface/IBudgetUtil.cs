namespace ExpenseAssistant.Application.Utils.Interface
{
    public interface IBudgetUtil
    {
        Task<GetBudgetDetailResponse> GetBudgetDetail(Budget budget, CancellationToken cancellationToken);

        Task<decimal> CalculateAmountUsed(Budget budget);
    }
}
