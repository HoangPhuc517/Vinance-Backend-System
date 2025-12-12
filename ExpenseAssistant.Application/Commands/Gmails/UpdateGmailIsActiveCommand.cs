namespace ExpenseAssistant.Application.Commands.Gmails
{
	public class UpdateGmailIsActiveCommand : IRequest<bool>
	{
		public Guid GmailId { get; set; }
		public bool IsActive { get; set; }

		public UpdateGmailIsActiveCommand(Guid gmailId, bool isActive)
		{
			GmailId = gmailId;
			IsActive = isActive;
		}
	}
}

