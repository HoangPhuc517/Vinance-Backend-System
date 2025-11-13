namespace ExpenseAssistant.Application.Commands.Expense
{
    public class TextToTransactionCommand : IRequest<string>
    {
        public TextToJsonRequest data { get; set; }
        public TextToTransactionCommand(TextToJsonRequest data)
        {
            this.data = data;
        }
    }
}
