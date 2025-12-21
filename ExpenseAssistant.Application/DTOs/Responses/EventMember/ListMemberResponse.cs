namespace ExpenseAssistant.Application.DTOs.Responses.EventMember
{
    public class ListMemberResponse
    {
        public MemberInforDetail Owner { get; set; } = new MemberInforDetail();
        public List<MemberInforDetail> Members { get; set; } = new List<MemberInforDetail>();
        public bool IsOwner { get; set; }
    }

    public class MemberInforDetail
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string AvatarUrl { get; set; } = string.Empty;
    }
}
