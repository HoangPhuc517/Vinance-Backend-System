namespace ExpenseAssistant.Application.Commands.UserDevice
{
    public class UnRegisterDeviceTokenCommand : IRequest<bool>
    {
        public string DeviceToken { get; set; }

        public UnRegisterDeviceTokenCommand(string deviceToken)
        {
            DeviceToken = deviceToken;
        }
    }
}
