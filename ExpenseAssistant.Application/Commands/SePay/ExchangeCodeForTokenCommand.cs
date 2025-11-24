using ExpenseAssistant.Application.DTOs.Responses.SePay;

namespace ExpenseAssistant.Application.Commands.SePay
{
    public class ExchangeCodeForTokenCommand : IRequest<string>
    {
        public string Code { get; }
        public string? State { get; }

        public ExchangeCodeForTokenCommand(string code, string? state = null)
        {
            Code = code;
            State = state;
        }
    }
}

