namespace ExpenseAssistant.Application.Commands.Payments
{
    public class CheckoutSubscriptionWithPayOSCommand : IRequest<string>
    {
        public Guid SubscriptionId { get; set; }

        public CheckoutSubscriptionWithPayOSCommand(Guid subscriptionId)
        {
            SubscriptionId = subscriptionId;
        }
    }
}
