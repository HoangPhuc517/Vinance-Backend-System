namespace ExpenseAssistant.Application.Commands.Expense
{
    public class OcrExpenseCommand : IRequest<ExpenseOcrResponse>
    {
        public IFormFile InvoiceFile { get; set; } = null!;
        public OcrExpenseCommand(IFormFile invoiceFile)
        {
            InvoiceFile = invoiceFile;
        }
    }
}
