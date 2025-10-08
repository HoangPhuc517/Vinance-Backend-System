namespace ExpenseAssistant.Domain.Stores
{
	public class RoleNames
	{
		public const string Member = "Member";
		public const string Partner = "Partner";
		public const string Admin = "Admin";

		public const string MemberOrPartner = Member + "," + Partner;
		public const string MemberOrAdmin = Member + "," + Admin;
		public const string PartnerOrAdmin = Partner + "," + Admin;
	}
}
