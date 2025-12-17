namespace ExpenseAssistant.Presentation.Controllers
{
    [Route("api/wallet")]
    [ApiController]
    [Authorize]
    public class WalletController(ISender sender) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<WalletResponse>>> GetWallets([FromQuery] GetWalletRequest request)
        {
            var query = new WalletQuery(request);
            var result = await sender.Send(query);
            return Ok(result);
        }

        [HttpGet("saving/unlinked")]
        public async Task<ActionResult<List<WalletResponse>>> GetUnlinkedSavingWallets()
        {
            var query = new UnlinkedSavingWalletsQuery();
            var result = await sender.Send(query);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateWallet([FromBody] CreateWalletRquest walletRequest)
        {
            var command = new CreateWalletCommand(walletRequest);
            await sender.Send(command);
            return Ok();
        }
        [HttpPut]
        public async Task<IActionResult> UpdateWallet(Guid id, [FromBody] UpdateWalletRequest walletRequest)
        {
            var command = new UpdateWalletCommand(id, walletRequest);
            await sender.Send(command);
            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteWallet(Guid id)
        {
            var command = new DeleteWalletCommand(id);
            await sender.Send(command);
            return Ok();
        }

        [HttpGet("types")]
        public async Task<ActionResult<List<WalletTypeResponse>>> GetWalletTypes(string? code)
        {
            var query = new WalletTypeQuery(code);
            var result = await sender.Send(query);
            return Ok(result);
        }

        [HttpPost("type")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateWalletType([FromBody] WalletTypeRequest walletTypeRequest)
        {
            var command = new CreateWalletTypeCommand(walletTypeRequest);
            await sender.Send(command);
            return Ok();
        }

        [HttpPut("type")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateWalletType(Guid id, [FromBody] WalletTypeRequest walletTypeRequest)
        {
            var command = new UpdateWalletTypeCommand(id, walletTypeRequest);
            await sender.Send(command);
            return Ok();
        }

        [HttpDelete("type")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteWalletType(Guid id)
        {
            var command = new DeleteWalletTypeCommand(id);
            await sender.Send(command);
            return Ok();
        }
    }
}
