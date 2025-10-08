namespace ExpenseAssistant.Application.Commands.Account
{
	public class Verify2FACommand : IRequest<AuthenResponse>
	{
		public VerifyTwoFactorRequest twoFA { get; set; } = default!;

		public Verify2FACommand(VerifyTwoFactorRequest twoFA)
		{
			this.twoFA = twoFA;
		}
	}
}
