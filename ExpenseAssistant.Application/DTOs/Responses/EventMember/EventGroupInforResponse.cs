namespace ExpenseAssistant.Application.DTOs.Responses.EventMember
{
    public class EventGroupInforResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? Note { get; set; }
        public DateTimeOffset? StartDate { get; set; }
        public DateTimeOffset? EndDate { get; set; }
        public MemberInfo Owner { get; set; }
        public List<MemberInfo> Members { get; set; }
        public int TotalMembers { get; set; }
        public bool IsJoined { get; set; }
    }

    public class MemberInfo
    {
        public string FullName { get; set; }
        public string AvatarUrl { get; set; }
    }
}
