namespace ExpenseAssistant.Application.DTOs.Requests.SystemConfigs
{
    public class SystemConfigResponse
    {
        public string Id { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
        public string ValueType { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public DateTimeOffset LastUpdatedTime { get; set; }
    }
}
