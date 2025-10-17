namespace ExpenseAssistant.Application.Services
{
    public interface IBudgetService
    {
        Task<GetBudgetDetailResponse> GetBudgetDetail(Budget budget, CancellationToken cancellationToken);

        Task<decimal> CalculateAmountUsed(Budget budget);
    }
}
