using ExpenseAssistant.Application.DTOs.Requests.AI;

namespace ExpenseAssistant.Application.Commands.AI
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
