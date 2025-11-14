using ExpenseAssistant.Application.Commands.SystemConfigs;
using ExpenseAssistant.Application.DTOs.Requests.SystemConfigs;
using ExpenseAssistant.Application.Queries.SystemConfigs;
using ExpenseAssistant.Application.Utils.Interface;

namespace ExpenseAssistant.Presentation.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/admin")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly ISender _sender;
        private readonly IConfigSystemUtil _configService;

        public AdminController(ISender sender, IConfigSystemUtil configService)
        {
            _sender = sender;
            _configService = configService;
        }

        [HttpGet("system-config")]
        public async Task<ActionResult<BasePaginatedList<SystemConfigResponse>>> GetSystemConfigListAsync([FromQuery] GetSystemConfigRequest request)
        {
            var query = new SystemConfigsQuery(request);
            var result = await _sender.Send(query);
            return Ok(result);
        }

        [HttpPost("system-config")]
        public async Task<ActionResult> CreateSystemConfigAsync([FromBody] SystemConfigRequest request)
        {
            var command = new CreateSystemConfigCommand(request);
            await _sender.Send(command);
            return NoContent();
        }

        [HttpPut("system-config")]
        public async Task<ActionResult> UpdateSystemConfigAsync(string key, string value)
        {
            var command = new UpdateSystemConfigCommand(key, value);
            await _sender.Send(command);
            return NoContent();
        }

        [HttpPost("maintenance")]
        public async Task<IActionResult> SetMaintenance([FromQuery] bool enabled)
        {
            await _configService.SetAsync("SystemMaintenanceMode", enabled.ToString().ToLower());
            return Ok(new
            {
                success = true,
                message = enabled ? "Hệ thống đang bảo trì" : "Đã mở lại hệ thống"
            });
        }
    }
}
