namespace ExpenseAssistant.Application.Commands.Gmails
{
	public record ProcessWebhookCommand(string Payload) : IRequest;
}
