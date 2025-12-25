namespace ExpenseAssistant.Application.DTOs.Responses.Statistics
{
    public class HomeStatisticResponse
    {
        public decimal TotalBalance { get; set; } = 0;
        public decimal IncomeThisMonth { get; set; } = 0;
        public decimal ExpenseThisMonth { get; set; } = 0;
        public decimal MaxAmount { get; set; } = 0;
        public WalletResponse WalletCash { get; set; } = new WalletResponse();
        public ProphetResult ProphetResults { get; set; } = new ProphetResult();
        public List<SavingGoalRender> SavingGoals { get; set; } = new List<SavingGoalRender>();
        public List<PeriodOfDate> Chart { get; set; } = new List<PeriodOfDate>();
        public List<CategoriesTop> CategoriesTops { get; set; } = new List<CategoriesTop>();
        public List<ExpenseResponse> ExpenseResponses { get; set; } = new List<ExpenseResponse>();
        public ExpenseEstimateResponse EstimateResponse { get; set; } = new ExpenseEstimateResponse();
    }

    public class PeriodOfDate
    {
        public int Index { get; set; }
        public DateTimeOffset Date { get; set; }
        public decimal Income { get; set; }
        public decimal DataOfIncome { get; set; }
        public decimal Expense { get; set; }
        public decimal DataOfExpense { get; set; }
        public decimal Estimate { get; set; }
        public decimal DataOfEstimate { get; set; }
    }

    public class SavingGoalRender
    {
        public Guid Id { get; set; }
        public decimal TargetAmount { get; set; }
        public decimal AmountAvailable { get; set; } = 0;
        public string? Note { get; set; }
        public DateTimeOffset StartDate { get; set; }
        public DateTimeOffset EndDate { get; set; }
        public decimal SavingToday { get; set; } = 0;
        public SavingTypeRender SavingType { get; set; } = new SavingTypeRender();
    }

    public class SavingTypeRender
    {
        public string Name { get; set; } = string.Empty;
        public string? Icon { get; set; }
    }

    public class CategoriesTop
    {
        public Guid Id { get; set; } = Guid.Empty;
        public string Name { get; set; } = null!;
        public string? Icon { get; set; }
        public string? Type { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class EstimateCategoryConfig
    {
        public string Name { get; set; }
        public string Jar { get; set; }
        public decimal PercentageOfIncome { get; set; }
    }

    public class ExpenseEstimateResult
    {
        public decimal EstimatedAmount { get; set; }
        public EstimateConfidence Confidence { get; set; }
        public CategoryInfo CategoryInfo { get; set; }
    }

    public class ExpenseEstimateResponse
    {
        public decimal MaxAmount { get; set; }
        public List<ExpenseEstimateResult> EstimateResults { get; set; } = new List<ExpenseEstimateResult>();
    }

    public class ProphetResult
    {
        public decimal MaxAmount { get; set; } = 0;
        public List<CategoryProphet> CategoryProphets { get; set; } = new List<CategoryProphet>();
    }

    public class CategoryProphet
    {
        public CategoryInfo Category { get; set; }
        public decimal EstimatedAmount { get; set; }
    }
}
