namespace ExpenseAssistant.Domain.Stores
{
	public class RoleNames
	{
		public const string Member = "Member";
		public const string Admin = "Admin";

		public const string MemberOrAdmin = Member + "," + Admin;
	}
}
