using ExpenseAssistant.Application.DTOs.Requests.Momo;
using ExpenseAssistant.Application.DTOs.Responses.PayOS;

namespace ExpenseAssistant.Application.Commands.Payments
{
	public class HandleMomoIpnCommand : IRequest<HandleWebhookResponse>
	{
		public MomoIpnRequest IpnRequest { get; set; }

		public HandleMomoIpnCommand(MomoIpnRequest ipnRequest)
		{
			IpnRequest = ipnRequest;
		}
	}
}

