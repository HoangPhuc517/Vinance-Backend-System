using ExpenseAssistant.Application.DTOs.Responses.Gmail;

namespace ExpenseAssistant.Application.Services
{
    public interface IGeminiService
	{
		Task<string> ClassifyExpensesAsync(string prompt, string emotion, List<CategoryDefine> categories);
		Task<InvoiceClassificationResponse> ClassifyInvoiceAsync(string subject, string snippet, string? body = null, List<CategoryDefine>? categories = null);
	}
}
