using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace ExpenseAssistant.Domain.Enums.Account
{
	[JsonConverter(typeof(JsonStringEnumConverter))]
	public enum RoleEnum
	{
		Member,
		Admin,
	}
}
