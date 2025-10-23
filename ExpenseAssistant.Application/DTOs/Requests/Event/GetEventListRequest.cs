using ExpenseAssistant.Domain.Enums.Event;

namespace ExpenseAssistant.Application.DTOs.Requests.Event
{
    public class GetEventListRequest : BaseGetListRequest
    {
        public string? Name { get; set; }
        public EventStatus Status { get; set; } = EventStatus.Active;
        public string? StartDate { get; set; }
        public string? EndDate { get; set; }
    }
}
