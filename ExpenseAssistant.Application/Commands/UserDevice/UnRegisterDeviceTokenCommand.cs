namespace ExpenseAssistant.Application.Commands.UserDevice
{
    public class UnRegisterDeviceTokenCommand(string deviceToken) : IRequest<bool>
    {
        public string DeviceToken => deviceToken;
    }
}
