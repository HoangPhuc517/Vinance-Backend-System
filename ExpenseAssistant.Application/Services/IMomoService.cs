using ExpenseAssistant.Application.DTOs.Requests.Momo;
using ExpenseAssistant.Application.DTOs.Responses.Momo;

namespace ExpenseAssistant.Application.Services
{
	public interface IMomoService
	{
		Task<CreateMomoPaymentLinkResponse> CreatePaymentLink(string orderId, long amount, string orderInfo, string requestId, List<MomoItem> items);
		Task<VerifiedMomoIpnData> VerifyIpnCallback(MomoIpnRequest ipnRequest);
	}
}

