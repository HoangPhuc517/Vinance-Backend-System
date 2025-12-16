using ExpenseAssistant.Application.DTOs.Responses.Gmail;

namespace ExpenseAssistant.Application.Queries.Gmails
{
	public record GetGmailListQuery() : IRequest<List<GmailSummaryResponse>>;
}

