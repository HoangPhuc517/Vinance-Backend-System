namespace ExpenseAssistant.Application.Services
{
    public interface IOcrService
    {
        Task<ExpenseOcrResponse> ExpenseOcrProcess(IFormFile invoiceFile, List<CategoryLookupResponse> categories);
    }
}
