using ExpenseAssistant.Application.DTOs.Requests.SePay;

namespace ExpenseAssistant.Application.Commands.SePay
{
    public class HandleSePayTransactionWebhookCommand : IRequest<string>
    {
        public SePayTransactionWebhookRequest WebhookRequest { get; }

        public HandleSePayTransactionWebhookCommand(SePayTransactionWebhookRequest webhookRequest)
        {
            WebhookRequest = webhookRequest;
        }
    }
}

