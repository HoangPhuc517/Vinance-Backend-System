using ExpenseAssistant.Application.DTOs.Requests.Subscription;
using ExpenseAssistant.Application.DTOs.Responses.Subscription;

namespace ExpenseAssistant.Application.Queries.Subscriptions
{
    public class SubscriptionListQuery : IRequest<BasePaginatedList<SubscriptionResponse>>
    {
        public GetSubscriptionListRequest Request { get; set; }
        
        public SubscriptionListQuery(GetSubscriptionListRequest request)
        {
            Request = request;
        }
    }
}

