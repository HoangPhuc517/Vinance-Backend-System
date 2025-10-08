using System.Text.Json.Serialization;

namespace ExpenseAssistant.Domain.Enums.Account
{
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum GenderEnum
	{
		Male = 0,
		Female = 1,
		Other = 2
	}
}
