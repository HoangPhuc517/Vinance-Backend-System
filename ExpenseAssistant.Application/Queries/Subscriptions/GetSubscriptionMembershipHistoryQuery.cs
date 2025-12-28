using ExpenseAssistant.Application.DTOs.Responses.Subscription;

namespace ExpenseAssistant.Application.Queries.Subscriptions
{
    public class GetSubscriptionMembershipHistoryQuery : IRequest<SubscriptionMembershipHistoryResponse>
    {
        public Guid SubscriptionId { get; set; }
        
        public GetSubscriptionMembershipHistoryQuery(Guid subscriptionId)
        {
            SubscriptionId = subscriptionId;
        }
    }
}

