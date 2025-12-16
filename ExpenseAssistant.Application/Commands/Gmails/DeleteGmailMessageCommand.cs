namespace ExpenseAssistant.Application.Commands.Gmails
{
	public class DeleteGmailMessageCommand : IRequest<bool>
	{
		public string MessageId { get; set; }

		public DeleteGmailMessageCommand(string messageId)
		{
			MessageId = messageId;
		}
	}
}

