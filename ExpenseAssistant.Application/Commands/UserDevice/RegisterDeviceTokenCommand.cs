using ExpenseAssistant.Application.DTOs.Requests.UserDevice;

namespace ExpenseAssistant.Application.Commands.UserDevice
{
    public class RegisterDeviceTokenCommand(RegisterDeviceTokenRequest registerDeviceTokenRequest) : IRequest<Guid>
    {
        public RegisterDeviceTokenRequest RegisterDeviceTokenRequest => registerDeviceTokenRequest;

    }
}
