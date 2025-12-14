namespace ExpenseAssistant.Application.Commands.Gmails
{
	public class CreateGmailCommand : IRequest<Guid>
	{
		public string Code { get; set; } = string.Empty;
		public string State { get; set; } = string.Empty;

		public CreateGmailCommand(string code, string state)
		{
			Code = code;
			State = state;
		}
	}
}
