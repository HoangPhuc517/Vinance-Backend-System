using ExpenseAssistant.Application.DTOs.Requests.UserDevice;

namespace ExpenseAssistant.Application.Commands.UserDevice
{
    public class RegisterDeviceTokenCommand : IRequest<Guid>
    {
        public RegisterDeviceTokenRequest RegisterDeviceTokenRequest { get; set; }

        public RegisterDeviceTokenCommand(RegisterDeviceTokenRequest registerDeviceTokenRequest)
        {
            RegisterDeviceTokenRequest = registerDeviceTokenRequest;
        }

    }
}
