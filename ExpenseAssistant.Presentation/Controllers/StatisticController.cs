namespace ExpenseAssistant.Presentation.Controllers
{
    [Authorize]
    [Route("api/statistic")]
    [ApiController]
    public class StatisticController(ISender sender) : ControllerBase
    {
        [HttpGet("overview")]
        public async Task<ActionResult<OverviewResponse>> GetStatisticOverview([FromQuery] OverviewRequest request)
        {
            var query = new OverviewStatisticQuery(request);
            var result = await sender.Send(query);
            return Ok(result);
        }

        [HttpGet("transaction-state")]
        public async Task<ActionResult<TransactionStateResponse>> GetTransactionStateStatistic([FromQuery] TransactionStateRequest request)
        {
            var query = new TransactionStateStatisticQuery(request);
            var result = await sender.Send(query);
            return Ok(result);
        }

        [HttpGet("transaction-category")]
        public async Task<ActionResult<TransactionCategoryStatisticResponse>> GetTransactionCategoryStatistic([FromQuery] TransactionCategoryStatisticRequest request)
        {
            var query = new TransactionCategoryStatisticQuery(request);
            var result = await sender.Send(query);
            return Ok(result);
        }

        [HttpGet("home")]
        public async Task<ActionResult<HomeStatisticResponse>> GetHomeStatistic()
        {
            var query = new HomeStatisticQuery();
            var result = await sender.Send(query);
            return Ok(result);
        }

        [HttpGet("export-excel")]
        public async Task<IActionResult> ExportTransactionHistory(string? startDate, string? endDate)
        {
            // 1. Tạo Query object
            var query = new ExportTransactionHistoryQuery(startDate, endDate);
            // Nếu query của bạn có tham số (ví dụ từ ngày - đến ngày), hãy truyền vào đây

            // 2. Gửi Query đến Handler thông qua Mediator
            // Handler bạn vừa viết sẽ xử lý và trả về byte[]
            var fileContent = await sender.Send(query);

            // 3. Đặt tên file (kèm ngày tháng cho dễ quản lý)
            string fileName = $"LichSuGiaoDich_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

            // 4. Định nghĩa loại file (MIME Type của Excel .xlsx)
            string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            // 5. Trả về file cho người dùng tải xuống
            return File(fileContent, contentType, fileName);
        }
    }
}
