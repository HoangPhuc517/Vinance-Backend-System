using ExpenseAssistant.Application.DTOs.Requests.AI;

namespace ExpenseAssistant.Application.Services
{
	public interface IGeminiService
	{
		Task<string> ClassifyExpensesAsync(string prompt, string emotion, List<CategoryDefine> categories);
	}
}
