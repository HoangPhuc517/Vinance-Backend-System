namespace ExpenseAssistant.Application.Services
{
	public interface IGeminiService
	{
		Task<string> ClassifyExpensesAsync(string prompt);
	}
}
