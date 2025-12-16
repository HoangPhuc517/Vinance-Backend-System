using ExpenseAssistant.Application.DTOs.Responses.Gmail;

namespace ExpenseAssistant.Application.Queries.Gmails
{
	public record GetGmailMessagesQuery(Guid GmailId) : IRequest<List<GmailMessageListItemResponse>>;
}

