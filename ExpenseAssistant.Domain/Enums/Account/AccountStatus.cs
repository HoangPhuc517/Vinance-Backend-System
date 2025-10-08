using System.Text.Json.Serialization;

namespace ExpenseAssistant.Domain.Enums.Account
{
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum AccountStatus
	{
		Active,
		Pending,
		Banned,
		Deleted
	}
}
