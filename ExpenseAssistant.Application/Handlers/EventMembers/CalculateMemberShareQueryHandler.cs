using System.Text.RegularExpressions;

namespace ExpenseAssistant.Application.Handlers.EventMembers
{
    public class CalculateMemberShareQueryHandler : IRequestHandler<CalculateMemberShareQuery, MemberShareResponse>
    {
        private readonly ILogger<CalculateMemberShareQueryHandler> _logger;
        private readonly IUserContextService _userContextService;
        private readonly IUnitOfWork _unitOfWork;

        public CalculateMemberShareQueryHandler(ILogger<CalculateMemberShareQueryHandler> logger, IUserContextService userContextService, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _userContextService = userContextService;
            _unitOfWork = unitOfWork;
        }

        public async Task<MemberShareResponse> Handle(CalculateMemberShareQuery request, CancellationToken cancellationToken)
        {
            var userId = _userContextService.GetUserId()
                ?? throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            // Lấy event đã hoàn thành cùng với thành viên chưa bị xóa
            var existingEvent = await _unitOfWork.GetRepository<Event>()
                .FirstOrDefaultWithIncludesAsync(s =>
                    s.Id == request.Id &&
                    s.Status == EventStatus.Completed.ToString() &&
                    !s.DeletedTime.HasValue,
                    includes: s => s.Include(e => e.EventMembers.Where(em => !em.DeletedTime.HasValue))) 
                ?? throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidData);

            // List thành viên còn hoạt động trong sự kiện
            var activeEventMembers = existingEvent.EventMembers;

            // Chuyển kết quả sang Dictionary để truy xuất nhanh
            Dictionary<Guid, decimal> memberTotalExpenses = activeEventMembers
                .ToDictionary(x => x.UserId, _ => 0m);

            var allMemberExpenses = await _unitOfWork.GetRepository<Transaction>()
                .Entities
                .Where(s => s.EventId == request.Id && !s.DeletedTime.HasValue)
                .GroupBy(s => s.UserId)
                .Select(g => new
                {
                    UserId = g.Key,
                    TotalExpense = g.Sum(s => s.Amount)
                })
                .ToListAsync(cancellationToken);

            foreach (var e in allMemberExpenses)
            {
                if (memberTotalExpenses.ContainsKey(e.UserId))
                {
                    memberTotalExpenses[e.UserId] = e.TotalExpense;
                }
            }

            var totalEventExpense = memberTotalExpenses.Values.Sum();

            var eventMembersCount = activeEventMembers.Count;

            // Xử lý trường hợp không có thành viên hoặc không có chi phí
            if (eventMembersCount == 0)
            {
                return new MemberShareResponse();
            }

            var averageExpense = totalEventExpense / eventMembersCount;

            if (totalEventExpense == 0)
            {
                var resultNoTransaction = new MemberShareResponse
                {
                    TotalExpense = 0,
                    AverageExpense = 0
                };

                var allMembersIds = activeEventMembers.Select(em => em.UserId).ToList();

                var membersDetails = await _unitOfWork.GetRepository<User>()
                    .Entities
                    .Where(u => allMembersIds.Contains(u.Id))
                    .ToDictionaryAsync(u => u.Id);

                foreach (var member in activeEventMembers)
                {
                    membersDetails.TryGetValue(member.UserId, out var user);

                    resultNoTransaction.Members.Add(new MemberInEvent
                    {
                        UserId = member.UserId,
                        FullName = userId == member.UserId 
                                        ? user?.FullName + " (Bạn)" 
                                        : user?.FullName 
                                   ?? "Unknown",
                        AvatarUrl = user?.AvatarUrl ?? string.Empty,
                        TotalPersonExpense = 0,
                        DebtList = new List<MemberDebt>()
                    });
                }

                return resultNoTransaction;
            }

            // Khởi tạo các danh sách nợ và thừa ròng
            List<Tuple<Guid, decimal>> debtors = new List<Tuple<Guid, decimal>>(); // Người nợ (Thiếu tiền)
            List<Tuple<Guid, decimal>> creditors = new List<Tuple<Guid, decimal>>(); // Người thừa (Thừa tiền)

            // 3. Vòng lặp tính nợ/thừa
            foreach (var member in activeEventMembers)
            {
                var memberId = member.UserId;

                // Sử dụng Dictionary đã tính toán từ trước (O(1) lookup)
                var amountPaid = memberTotalExpenses.GetValueOrDefault(memberId);

                if (amountPaid > averageExpense)
                {
                    // Người Thừa (Creditor): Số tiền cần nhận lại
                    decimal credit = amountPaid - averageExpense;
                    creditors.Add(new Tuple<Guid, decimal>(memberId, credit));
                }
                else if (amountPaid < averageExpense)
                {
                    // Người Nợ (Debtor): Số tiền cần trả
                    decimal debt = averageExpense - amountPaid;
                    debtors.Add(new Tuple<Guid, decimal>(memberId, debt));
                }
            }

            // --- Bắt đầu thuật toán Tối ưu hóa Giao dịch ---

            List<PaymentObligationDTO> optimizedTransactions = new List<PaymentObligationDTO>();

            int debtorIndex = 0;
            int creditorIndex = 0;

            // Sắp xếp để tăng tốc độ hội tụ
            debtors = debtors.OrderByDescending(t => t.Item2).ToList(); // O(N log N)
            creditors = creditors.OrderByDescending(t => t.Item2).ToList(); // O(N log N)

            while (debtorIndex < debtors.Count && creditorIndex < creditors.Count)
            {
                var debtor = debtors[debtorIndex];
                var creditor = creditors[creditorIndex];

                // Khoản tiền cần giao dịch: MIN(Nợ, Thừa)
                decimal paymentAmount = Math.Min(debtor.Item2, creditor.Item2);

                if (paymentAmount > 0)
                {
                    // Giao dịch: Debtor (người nợ) trả cho Creditor (người thừa)
                    optimizedTransactions.Add(new PaymentObligationDTO
                    {
                        PayerId = debtor.Item1,
                        RecipientId = creditor.Item1,
                        Amount = paymentAmount
                    });

                    // Cập nhật lại khoản dư/thiếu cho hai bên
                    // Tạo Tuple mới để cập nhật trong List<Tuple>
                    debtors[debtorIndex] = new Tuple<Guid, decimal>(debtor.Item1, debtor.Item2 - paymentAmount);
                    creditors[creditorIndex] = new Tuple<Guid, decimal>(creditor.Item1, creditor.Item2 - paymentAmount);
                }

                // Di chuyển con trỏ nếu tài khoản đã cân bằng (khoản dư/thiếu bằng 0)
                if (debtors[debtorIndex].Item2 == 0)
                {
                    debtorIndex++;
                }

                if (creditors[creditorIndex].Item2 == 0)
                {
                    creditorIndex++;
                }
            }

            // --- Kết thúc thuật toán Tối ưu hóa Giao dịch ---

            // 4. Ánh xạ kết quả tối ưu (optimizedTransactions) sang MemberShareResponse

            MemberShareResponse result = new MemberShareResponse();

            // Lấy thông tin chi tiết của tất cả thành viên trong Event
            // Tối ưu: Sử dụng danh sách activeEventMembers đã có
            var allMemberIds = activeEventMembers.Select(em => em.UserId).ToList();

            var membersDetail = await _unitOfWork.GetRepository<User>() // Giả định có Repo cho User
                .Entities
                .Where(u => allMemberIds.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id);

            // Xử lý kết quả cho TỪNG thành viên
            foreach (var member in activeEventMembers)
            {
                var memberId = member.UserId;

                // Lấy thông tin User chi tiết
                membersDetail.TryGetValue(memberId, out var userDetail);

                // Tạo đối tượng MemberInEvent cho thành viên hiện tại
                var memberShare = new MemberInEvent
                {
                    UserId = memberId,
                    FullName = userDetail?.FullName ?? "Unknown", // Điền thông tin User
                    AvatarUrl = userDetail?.AvatarUrl ?? string.Empty,
                    // Lấy TotalPersonExpense đã tính toán (O(1) lookup)
                    TotalPersonExpense = memberTotalExpenses.GetValueOrDefault(memberId)
                };

                // DebtList cần được khởi tạo trước khi Add
                memberShare.DebtList = new List<MemberDebt>();

                // Tìm các khoản nợ: Thành viên hiện tại PHẢI TRẢ cho người khác
                // Tối ưu: Việc lọc trên optimizedTransactions (kích thước ~2N) là O(N) cho mỗi lần lặp.
                var debtsToPay = optimizedTransactions
                    .Where(t => t.PayerId == memberId)
                    .ToList();

                foreach (var debt in debtsToPay)
                {
                    membersDetail.TryGetValue(debt.RecipientId, out var recipientDetail);
                    memberShare.DebtList.Add(new MemberDebt
                    {
                        UserId = debt.RecipientId,
                        FullName = recipientDetail?.FullName ?? "Unknown",
                        AvatarUrl = recipientDetail?.AvatarUrl ?? string.Empty,
                        Amount = debt.Amount // Số tiền phải trả cho Recipient
                    });
                }

                // Tìm các khoản được bồi hoàn: Thành viên hiện tại CẦN NHẬN từ người khác
                var creditsToReceive = optimizedTransactions
                    .Where(t => t.RecipientId == memberId)
                    .ToList();

                foreach (var credit in creditsToReceive)
                {
                    membersDetail.TryGetValue(credit.PayerId, out var payerDetail);
                    memberShare.DebtList.Add(new MemberDebt
                    {
                        UserId = credit.PayerId,
                        FullName = payerDetail?.FullName ?? "Unknown",
                        AvatarUrl = payerDetail?.AvatarUrl ?? string.Empty,
                        Amount = -credit.Amount
                    });
                }

                result.Members.Add(memberShare);
            }

            result.AverageExpense = averageExpense;
            result.TotalExpense = totalEventExpense;

            return result;
        }
    }
}