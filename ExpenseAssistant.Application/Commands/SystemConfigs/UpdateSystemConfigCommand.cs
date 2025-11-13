namespace ExpenseAssistant.Application.Commands.SystemConfigs
{
    public class UpdateSystemConfigCommand : IRequest
    {
        public string Key { get; set; }
        public string Value { get; set; }
        public UpdateSystemConfigCommand(string key, string value)
        {
            Key = key;
            Value = value;
        }
    }
}
