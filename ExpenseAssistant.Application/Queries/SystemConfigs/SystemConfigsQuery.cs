namespace ExpenseAssistant.Application.Queries.SystemConfigs
{
    public class SystemConfigsQuery : IRequest<BasePaginatedList<SystemConfigResponse>>
    {
        public GetSystemConfigRequest Request { get; set; }
        public SystemConfigsQuery(GetSystemConfigRequest request)
        {
            Request = request;
        }
    }
}
