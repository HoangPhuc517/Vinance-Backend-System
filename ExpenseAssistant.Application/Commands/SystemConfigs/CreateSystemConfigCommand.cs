namespace ExpenseAssistant.Application.Commands.SystemConfigs
{
    public class CreateSystemConfigCommand : IRequest
    {
        public SystemConfigRequest ConfigSystemRequest { get; set; }

        public CreateSystemConfigCommand(SystemConfigRequest configSystemRequest)
        {
            ConfigSystemRequest = configSystemRequest;
        }
    }
}
