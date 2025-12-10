using ExpenseAssistant.Application.DTOs.Responses.Event;

namespace ExpenseAssistant.Application.Queries.Event
{
    public class EventDetailQuery(Guid id, int pageIndex, int pageSize) : IRequest<GetEventDetailResponse>
    {
        public Guid Id => id;
        public int PageIndex => pageIndex;
        public int PageSize => pageSize;
    }
}
