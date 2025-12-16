using ExpenseAssistant.Application.DTOs.Responses.Gmail;

namespace ExpenseAssistant.Application.Queries.Gmails
{
	public record GetStoredMessageContentQuery(string MessageId) : IRequest<GmailMessageContentResponse>;
}

