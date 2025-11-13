namespace ExpenseAssistant.Application.DTOs.Requests.SystemConfigs
{
    public class GetSystemConfigRequest : BaseGetListRequest
    {
        public string? KeyWord { get; set; }
    }
}
