using OfficeOpenXml.Drawing.Chart;
using OfficeOpenXml;
using ExpenseAssistant.Application.Utils.Interface;
using OfficeOpenXml.Style;
using System.Drawing;
using AutoMapper.Configuration.Annotations;

namespace ExpenseAssistant.Application.Handlers.Expense
{
    public class ExportTransactionHistoryQueryHandler : IRequestHandler<ExportTransactionHistoryQuery, byte[]>
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICategoryUtil _categoryLookupService;
        private readonly IUserContextService _userContextService;
        private readonly ILogger<ExportTransactionHistoryQueryHandler> _logger;

        public ExportTransactionHistoryQueryHandler(
            IMapper mapper,
            IUnitOfWork unitOfWork,
            IUserContextService userContextService,
            ILogger<ExportTransactionHistoryQueryHandler> logger,
            ICategoryUtil categoryUtil)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
            _logger = logger;
            _categoryLookupService = categoryUtil;
        }

        public async Task<byte[]> Handle(ExportTransactionHistoryQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var userId = _userContextService.GetUserId();

                var startDate = DateTimeHelper.ParseToUtc(request.StartDate);
                var endDate = DateTimeHelper.ParseToUtc(request.EndDate);

                var wallets = await _unitOfWork.GetRepository<Wallet>()
                                               .Entities
                                               .Include(_ => _.WalletType)
                                               .Include(_ => _.Bank)
                                               .Where(w => w.UserId == userId && !w.DeletedTime.HasValue)
                                               .ToListAsync(cancellationToken);

                ExcelPackage.License.SetNonCommercialPersonal("Vinance");

                using (var package = new ExcelPackage())
                {
                    foreach (var wallet in wallets)
                    {
                        var walletParse = _mapper.Map<WalletExcel>(wallet);

                        var transactionHistories = await _unitOfWork.GetRepository<Transaction>()
                                                        .Entities
                                                        .Where(t => t.WalletId == wallet.Id 
                                                                 && !t.DeletedTime.HasValue
                                                                 && (startDate == null || t.TransactionDate >= startDate)
                                                                 && (endDate == null || t.TransactionDate <= endDate))
                                                        .ToListAsync(cancellationToken);
                        var transactionHistoryParse = _mapper.Map<List<TransactionHistoryExcel>>(transactionHistories);

                        var categoryIds = transactionHistoryParse.Select(e => e.CategoryInfo.Id).Distinct().ToList();
                        var categories = await _categoryLookupService.GetCategoriesAsync(categoryIds, null);

                        foreach (var ex in transactionHistoryParse)
                        {
                            if (categories.TryGetValue(ex.CategoryInfo.Id, out var cate))
                            {
                                ex.CategoryInfo.Name = cate.Name;
                                ex.CategoryInfo.Icon = cate.Icon;
                                ex.CategoryInfo.Type = cate.Type;
                            }
                            else
                            {
                                ex.CategoryInfo.Name = "Không xác định";
                                ex.CategoryInfo.Type = "Không xác định"; // Tránh null
                            }
                            ex.TransactionDate = ex.TransactionDate.ToOffset(TimeSpan.FromHours(7));
                        }

                        // Sắp xếp theo ngày tăng dần để vẽ biểu đồ
                        transactionHistoryParse = transactionHistoryParse.OrderBy(x => x.TransactionDate).ToList();

                        var sheet = package.Workbook.Worksheets.Add(GetSafeSheetName(wallet.Name));

                        // ==========================================
                        // 1. CẤU HÌNH CỘT
                        // ==========================================
                        sheet.Column(4).Width = 40;
                        sheet.Column(4).Style.WrapText = true;

                        // Định nghĩa màu sắc chủ đạo
                        var primaryColor = ColorTranslator.FromHtml("#1E3A5F");      // Xanh navy đậm
                        var secondaryColor = ColorTranslator.FromHtml("#2E5077");    // Xanh navy nhạt
                        var accentColor = ColorTranslator.FromHtml("#4DA8DA");       // Xanh dương sáng
                        var headerTextColor = Color.White;
                        var incomeColor = ColorTranslator.FromHtml("#28A745");       // Xanh lá tươi
                        var expenseColor = ColorTranslator.FromHtml("#DC3545");      // Đỏ tươi
                        var alternateRowColor = ColorTranslator.FromHtml("#F8F9FA"); // Xám rất nhạt

                        // ==========================================
                        // BẢNG 1: THÔNG TIN VÍ
                        // ==========================================
                        sheet.Cells["A1"].Value = "💰 THÔNG TIN VÍ";
                        sheet.Cells["A1:B1"].Merge = true;
                        sheet.Cells["A1"].Style.Font.Bold = true;
                        sheet.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        sheet.Cells["A1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        sheet.Cells["A1"].Style.Font.Size = 14;
                        sheet.Cells["A1"].Style.Font.Color.SetColor(headerTextColor);
                        sheet.Cells["A1"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        sheet.Cells["A1"].Style.Fill.BackgroundColor.SetColor(primaryColor);
                        sheet.Row(1).Height = 30;

                        sheet.Cells["A2"].Value = "📛 Tên Ví"; sheet.Cells["B2"].Value = walletParse.Name;
                        sheet.Cells["A3"].Value = "💵 Số Dư"; 
                        sheet.Cells["B3"].Value = walletParse.Balance; 
                        sheet.Cells["B3"].Style.Numberformat.Format = "#,##0\" VNĐ\"";

                        sheet.Cells["B3"].Style.Font.Bold = true;
                        sheet.Cells["B3"].Style.Font.Color.SetColor(incomeColor);
                        sheet.Cells["A4"].Value = "📁 Loại Ví"; sheet.Cells["B4"].Value = walletParse.WalletTypeName;

                        sheet.Cells["A5"].Value = "🏦 Ngân Hàng"; sheet.Cells["B5"].Value = walletParse.Bank?.BankName ?? "—";
                        sheet.Cells["A6"].Value = "🔢 Số Tài Khoản"; sheet.Cells["B6"].Value = walletParse.Bank?.BankNumber ?? "—";
                        sheet.Cells["A7"].Value = "👤 Chủ Tài Khoản"; sheet.Cells["B7"].Value = walletParse.Bank?.HolderName ?? "—";

                        // Style Bảng Ví - Label column
                        using (var range = sheet.Cells["A2:A7"])
                        {
                            range.Style.Font.Bold = true;
                            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            range.Style.Fill.BackgroundColor.SetColor(secondaryColor);
                            range.Style.Font.Color.SetColor(headerTextColor);
                            range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                            range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        }
                        
                        // Style Bảng Ví - Value column
                        using (var range = sheet.Cells["B2:B7"])
                        {
                            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            range.Style.Fill.BackgroundColor.SetColor(Color.White);
                            range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                            range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        }

                        // Set row height cho Bảng Ví
                        for (int r = 2; r <= 7; r++)
                        {
                            sheet.Row(r).Height = 22;
                        }

                        // Kẻ khung Bảng Ví với viền đẹp
                        var infoTableRange = sheet.Cells["A1:B7"];
                        infoTableRange.Style.Border.Top.Style = ExcelBorderStyle.Medium;
                        infoTableRange.Style.Border.Bottom.Style = ExcelBorderStyle.Medium;
                        infoTableRange.Style.Border.Left.Style = ExcelBorderStyle.Medium;
                        infoTableRange.Style.Border.Right.Style = ExcelBorderStyle.Medium;
                        infoTableRange.Style.Border.Top.Color.SetColor(primaryColor);
                        infoTableRange.Style.Border.Bottom.Color.SetColor(primaryColor);
                        infoTableRange.Style.Border.Left.Color.SetColor(primaryColor);
                        infoTableRange.Style.Border.Right.Color.SetColor(primaryColor);

                        // Viền trong nhẹ
                        sheet.Cells["A2:B7"].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        sheet.Cells["A2:B7"].Style.Border.Top.Color.SetColor(Color.LightGray);

                        // AutoFit cho cột A và B để hiển thị đầy đủ nội dung
                        sheet.Column(1).AutoFit();
                        sheet.Column(2).AutoFit();


                        // ==========================================
                        // BẢNG 2: LỊCH SỬ GIAO DỊCH
                        // ==========================================
                        int startRow = 10; // Cách ra một chút

                        sheet.Cells[startRow, 1].Value = "📊 LỊCH SỬ GIAO DỊCH";
                        sheet.Cells[startRow, 1, startRow, 5].Merge = true;
                        sheet.Cells[startRow, 1].Style.Font.Bold = true;
                        sheet.Cells[startRow, 1].Style.Font.Size = 14;
                        sheet.Cells[startRow, 1].Style.Font.Color.SetColor(headerTextColor);
                        sheet.Cells[startRow, 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        sheet.Cells[startRow, 1].Style.Fill.BackgroundColor.SetColor(primaryColor);
                        sheet.Cells[startRow, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        sheet.Cells[startRow, 1].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        sheet.Row(startRow).Height = 30;

                        int headerRow = startRow + 1;
                        
                        // Header Table với icon
                        sheet.Cells[headerRow, 1].Value = "📅 Ngày";
                        sheet.Cells[headerRow, 2].Value = "🏷️ Danh Mục";
                        sheet.Cells[headerRow, 3].Value = "📌 Loại";
                        sheet.Cells[headerRow, 4].Value = "📝 Ghi Chú";
                        sheet.Cells[headerRow, 5].Value = "💰 Số Tiền";

                        // Style Header Table
                        using (var range = sheet.Cells[headerRow, 1, headerRow, 5])
                        {
                            range.Style.Font.Bold = true;
                            range.Style.Font.Size = 11;
                            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            range.Style.Fill.BackgroundColor.SetColor(secondaryColor);
                            range.Style.Font.Color.SetColor(headerTextColor);
                            range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                            range.Style.Border.Bottom.Style = ExcelBorderStyle.Medium;
                            range.Style.Border.Bottom.Color.SetColor(accentColor);
                        }
                        sheet.Row(headerRow).Height = 28;

                        int currentRow = headerRow + 1;

                        if (transactionHistoryParse != null && transactionHistoryParse.Count > 0)
                        {
                            int rowIndex = 0;
                            foreach (var item in transactionHistoryParse)
                            {
                                // Alternating row colors
                                if (rowIndex % 2 == 1)
                                {
                                    sheet.Cells[currentRow, 1, currentRow, 5].Style.Fill.PatternType = ExcelFillStyle.Solid;
                                    sheet.Cells[currentRow, 1, currentRow, 5].Style.Fill.BackgroundColor.SetColor(alternateRowColor);
                                }

                                sheet.Cells[currentRow, 1].Value = item.TransactionDate.DateTime;
                                sheet.Cells[currentRow, 1].Style.Numberformat.Format = "dd/MM/yyyy";
                                sheet.Cells[currentRow, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                                sheet.Cells[currentRow, 2].Value = item.CategoryInfo.Name;
                                sheet.Cells[currentRow, 2].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;

                                // Hiển thị loại với style đặc biệt
                                var typeValue = item.CategoryInfo.Type ?? "";
                                sheet.Cells[currentRow, 3].Value = typeValue;
                                sheet.Cells[currentRow, 3].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                sheet.Cells[currentRow, 3].Style.Font.Bold = true;
                                
                                // Tô màu dựa trên CategoryType
                                if (typeValue == "Expense" || typeValue == "Lend" || typeValue == "Repay")
                                    sheet.Cells[currentRow, 3].Style.Font.Color.SetColor(expenseColor);
                                else if (typeValue == "Income" || typeValue == "DebtCollection" || typeValue == "Borrow")
                                    sheet.Cells[currentRow, 3].Style.Font.Color.SetColor(incomeColor);
                                else
                                    sheet.Cells[currentRow, 3].Style.Font.Color.SetColor(Color.Gray);

                                sheet.Cells[currentRow, 4].Value = item.Note ?? ""; // WrapText đã bật ở đầu

                                sheet.Cells[currentRow, 5].Value = item.Amount;
                                sheet.Cells[currentRow, 5].Style.Numberformat.Format = "#,##0\" VNĐ\"";
                                sheet.Cells[currentRow, 5].Style.Font.Bold = true;
                                sheet.Cells[currentRow, 5].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;

                                // Tô màu số tiền dựa trên CategoryType
                                var catType = item.CategoryInfo.Type ?? "";
                                if (catType == "Expense" || catType == "Lend" || catType == "Repay")
                                    sheet.Cells[currentRow, 5].Style.Font.Color.SetColor(expenseColor);
                                else if (catType == "Income" || catType == "DebtCollection" || catType == "Borrow")
                                    sheet.Cells[currentRow, 5].Style.Font.Color.SetColor(incomeColor);
                                else
                                    sheet.Cells[currentRow, 5].Style.Font.Color.SetColor(Color.Gray);

                                sheet.Row(currentRow).Height = 22;
                                currentRow++;
                                rowIndex++;
                            }

                            // Kẻ khung đẹp
                            var tableRange = sheet.Cells[startRow, 1, currentRow - 1, 5];
                            tableRange.Style.Border.Top.Style = ExcelBorderStyle.Medium;
                            tableRange.Style.Border.Bottom.Style = ExcelBorderStyle.Medium;
                            tableRange.Style.Border.Left.Style = ExcelBorderStyle.Medium;
                            tableRange.Style.Border.Right.Style = ExcelBorderStyle.Medium;
                            tableRange.Style.Border.Top.Color.SetColor(primaryColor);
                            tableRange.Style.Border.Bottom.Color.SetColor(primaryColor);
                            tableRange.Style.Border.Left.Color.SetColor(primaryColor);
                            tableRange.Style.Border.Right.Color.SetColor(primaryColor);

                            // Viền trong nhẹ
                            sheet.Cells[headerRow + 1, 1, currentRow - 1, 5].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                            sheet.Cells[headerRow + 1, 1, currentRow - 1, 5].Style.Border.Top.Color.SetColor(Color.LightGray);

                            // AutoFit các cột (trừ cột Note đã fix)
                            sheet.Column(1).AutoFit(18);
                            sheet.Column(2).AutoFit(25);
                            sheet.Column(3).AutoFit(15);
                            sheet.Column(5).AutoFit(20);
                            sheet.Cells[headerRow, 1, currentRow - 1, 5].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        }
                        else
                        {
                            sheet.Cells[currentRow, 1].Value = "📭 Chưa có giao dịch nào.";
                            sheet.Cells[currentRow, 1, currentRow, 5].Merge = true;
                            sheet.Cells[currentRow, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            sheet.Cells[currentRow, 1].Style.Font.Italic = true;
                            sheet.Cells[currentRow, 1].Style.Font.Color.SetColor(Color.Gray);
                            currentRow++;
                        }


                        // ==========================================
                        // BIỂU ĐỒ (LINE CHART) NHIỀU ĐƯỜNG - THIẾT KẾ ĐẸP
                        // ==========================================
                        if (transactionHistoryParse != null && transactionHistoryParse.Count > 0)
                        {
                            // 1. Chuẩn bị dữ liệu Pivot: Đặt ở cột AA (27) để không hiển thị cùng view
                            var uniqueTypes = transactionHistoryParse
                                                .Select(x => x.CategoryInfo.Type ?? "Other")
                                                .Distinct().OrderBy(x => x).ToList();

                            var uniqueDates = transactionHistoryParse
                                                .Select(x => x.TransactionDate.Date)
                                                .Distinct().OrderBy(x => x).ToList();

                            int dataColStart = 21; // Cột U - bên phải biểu đồ, cách 2 cột
                            int dataRowStart = 2;

                            // Header Pivot với style
                            sheet.Cells[dataRowStart, dataColStart].Value = "📅 Ngày";
                            sheet.Cells[dataRowStart, dataColStart].Style.Font.Bold = true;
                            sheet.Cells[dataRowStart, dataColStart].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            sheet.Cells[dataRowStart, dataColStart].Style.Fill.BackgroundColor.SetColor(primaryColor);
                            sheet.Cells[dataRowStart, dataColStart].Style.Font.Color.SetColor(headerTextColor);
                            
                            for (int i = 0; i < uniqueTypes.Count; i++)
                            {
                                sheet.Cells[dataRowStart, dataColStart + 1 + i].Value = uniqueTypes[i];
                                sheet.Cells[dataRowStart, dataColStart + 1 + i].Style.Font.Bold = true;
                                sheet.Cells[dataRowStart, dataColStart + 1 + i].Style.Fill.PatternType = ExcelFillStyle.Solid;
                                sheet.Cells[dataRowStart, dataColStart + 1 + i].Style.Fill.BackgroundColor.SetColor(primaryColor);
                                sheet.Cells[dataRowStart, dataColStart + 1 + i].Style.Font.Color.SetColor(headerTextColor);
                            }

                            // Đổ dữ liệu Pivot với cumulative sum (tích lũy)
                            int pivotRow = dataRowStart + 1;
                            
                            // Dictionary để lưu giá trị tích lũy của mỗi type
                            var cumulativeValues = new Dictionary<string, decimal>();
                            foreach (var type in uniqueTypes)
                            {
                                cumulativeValues[type] = 0;
                            }
                            
                            foreach (var date in uniqueDates)
                            {
                                sheet.Cells[pivotRow, dataColStart].Value = date;
                                sheet.Cells[pivotRow, dataColStart].Style.Numberformat.Format = "dd/MM/yyyy";

                                for (int i = 0; i < uniqueTypes.Count; i++)
                                {
                                    var type = uniqueTypes[i];
                                    
                                    // Tính tổng của ngày hiện tại
                                    var dailyAmount = transactionHistoryParse
                                        .Where(x => x.TransactionDate.Date == date && (x.CategoryInfo.Type ?? "Other") == type)
                                        .Sum(x => x.Amount);
                                    
                                    // Cộng vào giá trị tích lũy
                                    cumulativeValues[type] += Math.Abs(dailyAmount);
                                    
                                    // Hiển thị giá trị tích lũy (nếu không có transaction, giữ nguyên giá trị cũ)
                                    sheet.Cells[pivotRow, dataColStart + 1 + i].Value = cumulativeValues[type];
                                    sheet.Cells[pivotRow, dataColStart + 1 + i].Style.Numberformat.Format = "#,##0";
                                }
                                pivotRow++;
                            }
                            int lastPivotRow = pivotRow - 1;


                            // 2. Vẽ Biểu đồ đường mượt mà
                            var lineChart = (ExcelLineChart)sheet.Drawings.AddChart($"Chart_{GetSafeSheetName(wallet.Name)}", eChartType.Line);
                            lineChart.Title.Text = "BIẾN ĐỘNG GIAO DỊCH THEO THỜI GIAN";
                            lineChart.Title.Font.Size = 14;
                            lineChart.Title.Font.Bold = true;

                            // Vị trí: Cột G (Index 6), Dòng 2 - tránh chồng lấn với bảng
                            lineChart.SetPosition(1, 5, 6, 5);
                            lineChart.SetSize(800, 400);

                            // Màu sắc đẹp cho các đường
                            var chartColors = new[] {
                                ColorTranslator.FromHtml("#4DA8DA"), // Xanh dương sáng
                                ColorTranslator.FromHtml("#28A745"), // Xanh lá
                                ColorTranslator.FromHtml("#DC3545"), // Đỏ
                                ColorTranslator.FromHtml("#FFC107"), // Vàng
                                ColorTranslator.FromHtml("#6F42C1"), // Tím
                                ColorTranslator.FromHtml("#17A2B8")  // Cyan
                            };

                            // Thêm từng đường (Series) với styling đẹp
                            for (int i = 0; i < uniqueTypes.Count; i++)
                            {
                                var series = (ExcelLineChartSerie)lineChart.Series.Add(
                                    sheet.Cells[dataRowStart + 1, dataColStart + 1 + i, lastPivotRow, dataColStart + 1 + i], // Y
                                    sheet.Cells[dataRowStart + 1, dataColStart, lastPivotRow, dataColStart]      // X
                                );

                                // Tên hiển thị
                                series.Header = uniqueTypes[i];

                                // Styling đường
                                var lineColor = chartColors[i % chartColors.Length];
                                series.Border.Fill.Color = lineColor;
                                series.Border.Width = 3;

                                // Marker (điểm trên đường) - làm nổi bật
                                series.Marker.Style = eMarkerStyle.Circle;
                                series.Marker.Size = 7;
                                series.Marker.Fill.Color = lineColor;

                                // Tắt Data Label để tránh chồng lấn
                                series.DataLabel.ShowValue = false;
                            }

                            // Cấu hình Legend đẹp
                            lineChart.Legend.Position = eLegendPosition.Bottom;

                            // Style chung cho chart
                            lineChart.Style = eChartStyle.Style2;
                        }
                    }
                    return package.GetAsByteArray();
                }
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {message}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while EXPORTING Transaction History.");
                throw;
            }
        }

        private string GetSafeSheetName(string name)
        {
            char[] invalidChars = { '\\', '/', '?', '*', '[', ']', ':' };
            string safeName = string.Join("", name.Split(invalidChars));
            if (safeName.Length > 31) return safeName.Substring(0, 31);
            return safeName;
        }
    }
}