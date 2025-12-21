namespace ExpenseAssistant.Application.Utils.Interface
{
    public interface IEstimateCalculatorUltil
    {
        Task<Dictionary<int, decimal>> GetEstimate(IUnitOfWork unitOfWork, DateTime now, Guid userId, ICategoryUtil categoryUtil, IMapper map);
        Task<List<ExpenseEstimateResult>> EstimateMonthlyExpense(Guid userId);
    }
}
