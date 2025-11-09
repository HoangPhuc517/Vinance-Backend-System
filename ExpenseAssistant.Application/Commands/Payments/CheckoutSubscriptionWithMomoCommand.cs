namespace ExpenseAssistant.Application.Commands.Payments
{
	public class CheckoutSubscriptionWithMomoCommand : IRequest<string>
	{
		public Guid SubscriptionId { get; set; }

		public CheckoutSubscriptionWithMomoCommand(Guid subscriptionId)
		{
			SubscriptionId = subscriptionId;
		}
	}
}

