using ExpenseAssistant.Application.Commands.UserDevice;
using ExpenseAssistant.Application.DTOs.Requests.UserDevice;

namespace ExpenseAssistant.Presentation.Controllers
{
    [Route("api/fcm")]
    [ApiController]
    [Authorize]
    public class FcmController(ISender sender) : ControllerBase
    {
        [HttpPost("register-token")]
        public async Task<ActionResult<Guid>> RegisterDeviceToken(RegisterDeviceTokenRequest request)
        {
            var command = new RegisterDeviceTokenCommand(request);
            Guid result = await sender.Send(command);
            return result;
        }

        [HttpPost("unregister-token")]
        public async Task<ActionResult<bool>> UnRegisterDeviceToken(string request)
        {
            var command = new UnRegisterDeviceTokenCommand(request);
            bool result = await sender.Send(command);
            return result;
        }
    }
}
