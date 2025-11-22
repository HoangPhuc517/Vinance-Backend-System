using ExpenseAssistant.Application.DTOs.Requests.Account;

namespace ExpenseAssistant.Presentation.Controllers
{
    [Authorize]
    [Route("api/account")]
    [ApiController]
    public class AccountController(ISender sender) : ControllerBase
    {
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<ActionResult<BasePaginatedList<GetListAccountResponse>>> GetAccountList([FromQuery] AccountRequest request)
        {
            var query = new AccountListQuery(request);
            var result = await sender.Send(query);
            return result;
        }

        [HttpGet("current")]
        public async Task<ActionResult<AccountResponse>> GetAccountDetail()
        {
            var query = new AccountDetailQurery();
            var result = await sender.Send(query);
            return result;
        }

        [HttpPut("current")]
        public async Task UpdateAccountDetail([FromBody] UpdateAccountRequest updateRequest)
        {
            var command = new UpdateAccountCommand(updateRequest);
            await sender.Send(command);
        }

        [HttpPut("current/avatar")]
        public async Task UploadAvatar(IFormFile avatar)
        {
            var command = new UploadAvatarCommand(avatar);
            await sender.Send(command);
        }
    }
}
