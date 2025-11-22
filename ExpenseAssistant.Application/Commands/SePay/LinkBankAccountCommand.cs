using ExpenseAssistant.Application.DTOs.Requests.SePay;
using ExpenseAssistant.Application.DTOs.Responses.SePay;

namespace ExpenseAssistant.Application.Commands.SePay
{
    public class LinkBankAccountCommand : IRequest<SePayLinkBankAccountResponse>
    {
        public SePayLinkBankAccountRequest Request { get; }

        public LinkBankAccountCommand(SePayLinkBankAccountRequest request)
        {
            Request = request;
        }
    }
}

