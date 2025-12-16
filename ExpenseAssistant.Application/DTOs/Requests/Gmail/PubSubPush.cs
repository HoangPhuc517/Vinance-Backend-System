namespace ExpenseAssistant.Application.DTOs.Requests.Gmail
{
	public class PubSubPush
	{
		public PubSubMessage Message { get; set; }
	}

	public class PubSubMessage
	{
		public string Data { get; set; }
	}

	public class WebhookPayload
	{
		public string EmailAddress { get; set; }
		public long HistoryId { get; set; }
	}

}
