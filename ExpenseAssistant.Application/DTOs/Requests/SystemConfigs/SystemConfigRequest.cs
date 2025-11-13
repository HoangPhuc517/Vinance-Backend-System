namespace ExpenseAssistant.Application.DTOs.Requests.SystemConfigs
{
    public class SystemConfigRequest
    {
        public string Key { get; set; } = null!;
        public string Value { get; set; } = null!;
        public string ValueType { get; set; } = "string";
        public string Category { get; set; } = "General";
        public string Description { get; set; } = string.Empty;
    }
}
