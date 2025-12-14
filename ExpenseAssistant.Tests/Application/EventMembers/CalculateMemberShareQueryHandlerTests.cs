using ExpenseAssistant.Application.Handlers.EventMembers;
using ExpenseAssistant.Application.Queries.EventMember;

namespace ExpenseAssistant.Tests.Application.EventMembers
{
    // Đổi tên class test để phù hợp với Handler đang test
    public class CalculateMemberShareQueryHandlerTests : BaseTest
    {
        // 1. Hàm tạo Handler cho CalculateMemberShareQueryHandler
        private static CalculateMemberShareQueryHandler CreateHandler(
            DatabaseContext context,
            Guid? userId)
        {
            var uowMock = MockingHelper.CreateMock<IUnitOfWork>();

            // Setup Repositories cần thiết
            uowMock.Setup(u => u.GetRepository<Event>()).Returns(new GenericRepository<Event>(context));
            uowMock.Setup(u => u.GetRepository<EventMember>()).Returns(new GenericRepository<EventMember>(context));
            uowMock.Setup(u => u.GetRepository<Transaction>()).Returns(new GenericRepository<Transaction>(context));
            uowMock.Setup(u => u.GetRepository<User>()).Returns(new GenericRepository<User>(context)); // Cần User để lấy FullName

            var userContextMock = MockingHelper.CreateMock<IUserContextService>();
            userContextMock.Setup(u => u.GetUserId()).Returns(userId);

            // CalculateMemberShareQueryHandler không cần IMapper hay ICloudinaryService
            return new CalculateMemberShareQueryHandler(
                Mock.Of<ILogger<CalculateMemberShareQueryHandler>>(),
                userContextMock.Object,
                uowMock.Object
            );
        }

        [Fact]
        public async Task Handle_ShouldReturnOptimizedTransactions_ForComplexSplitScenario()
        {
            // Arrange
            var eventId = Guid.NewGuid();
            var userAId = Guid.NewGuid(); // A: Trả 100K (Thừa 55K)
            var userBId = Guid.NewGuid(); // B: Trả 50K (Thừa 5K)
            var userCId = Guid.NewGuid(); // C: Trả 20K (Nợ 25K)
            var userDId = Guid.NewGuid(); // D: Trả 10K (Nợ 35K)
            var currentUserId = userAId; // Giả sử A là người gọi Query

            // Tổng chi phí: 100 + 50 + 20 + 10 = 180K
            // Số thành viên: 4
            // Chi phí trung bình (Average Expense): 180K / 4 = 45K

            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);


            // 1. Tạo dữ liệu User
            var userA = UserFactory.CreateDefault(userAId);
            var userB = UserFactory.CreateDefault(userBId);
            var userC = UserFactory.CreateDefault(userCId);
            var userD = UserFactory.CreateDefault(userDId);
            userA.FullName = "User A";
            userA.AvatarUrl = "url/a";
            userB.FullName = "User B";
            userB.AvatarUrl = "url/b";
            userC.FullName = "User C";
            userC.AvatarUrl = "url/c";
            userD.FullName = "User D";
            userD.AvatarUrl = "url/d";
            context.Users.AddRange(userA, userB, userC, userD);

            // 2. Tạo Event và Members
            var existingEvent = new Event
            {
                Id = eventId,
                Note = "Test Split",
                Amount = 0,
                EventMembers = new List<EventMember>
                {
                    new EventMember { Id = Guid.NewGuid(), EventId = eventId, UserId = userAId },
                    new EventMember { Id = Guid.NewGuid(), EventId = eventId, UserId = userBId },
                    new EventMember { Id = Guid.NewGuid(), EventId = eventId, UserId = userCId },
                    new EventMember { Id = Guid.NewGuid(), EventId = eventId, UserId = userDId },
                }
            };
            context.Events.Add(existingEvent);
            context.EventMembers.AddRange(existingEvent.EventMembers);

            // 3. Tạo Transactions (Giao dịch)
            var tranA = TransactionFactory.CreateDefault(userAId, Guid.NewGuid(), 100000);
            var tranB = TransactionFactory.CreateDefault(userBId, Guid.NewGuid(), 50000);
            var tranC = TransactionFactory.CreateDefault(userCId, Guid.NewGuid(), 20000);
            var tranD = TransactionFactory.CreateDefault(userDId, Guid.NewGuid(), 10000);
            tranA.EventId = eventId;
            tranB.EventId = eventId;
            tranC.EventId = eventId;
            tranD.EventId = eventId;
            context.Transactions.AddRange(tranA, tranB, tranC, tranD);

            await context.SaveChangesAsync();

            var handler = CreateHandler(context, currentUserId);
            var request = new CalculateMemberShareQuery(eventId);

            // Act
            var result = await handler.Handle(request, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(4, result.Members.Count); // 4 thành viên trong kết quả

            // 4. Kiểm tra tổng quát
            var totalExpense = result.TotalExpense;
            Assert.Equal(180000, totalExpense);
            var averageExpense = result.AverageExpense;
            Assert.Equal(45000, averageExpense);

            // 5. Kiểm tra Tình trạng từng thành viên và Giao dịch tối ưu (Dựa trên kết quả thuật toán đã tính: D->A 35K, C->A 20K, C->B 5K)

            // A (Recipient): Thừa 55K
            var resultA = result.Members.First(r => r.UserId == userAId);
            Assert.Equal(100000, resultA.TotalPersonExpense);
            Assert.Equal(2, resultA.DebtList.Count); // Nhận 2 khoản (35K từ D, 20K từ C)

            // D nợ A 35K
            var debtDToA = resultA.DebtList.FirstOrDefault(d => d.UserId == userDId);
            Assert.NotNull(debtDToA);
            Assert.Equal(-35000, debtDToA.Amount); // Giả định dùng số âm cho khoản nhận

            // C nợ A 20K
            var debtCToA = resultA.DebtList.FirstOrDefault(d => d.UserId == userCId);
            Assert.NotNull(debtCToA);
            Assert.Equal(-20000, debtCToA.Amount); // Giả định dùng số âm cho khoản nhận


            // D (Payer): Nợ 35K
            var resultD = result.Members.First(r => r.UserId == userDId);
            Assert.Equal(10000, resultD.TotalPersonExpense);
            Assert.Equal(1, resultD.DebtList.Count); // Trả 1 khoản (35K cho A)

            // D trả A 35K
            var payDToA = resultD.DebtList.FirstOrDefault(d => d.UserId == userAId);
            Assert.NotNull(payDToA);
            Assert.Equal(35000, payDToA.Amount); // Giả định dùng số dương cho khoản trả


            // C (Payer): Nợ 25K
            var resultC = result.Members.First(r => r.UserId == userCId);
            Assert.Equal(20000, resultC.TotalPersonExpense);
            Assert.Equal(2, resultC.DebtList.Count); // Trả 2 khoản (20K cho A, 5K cho B)

            // C trả A 20K
            var payCToA = resultC.DebtList.FirstOrDefault(d => d.UserId == userAId);
            Assert.NotNull(payCToA);
            Assert.Equal(20000, payCToA.Amount);

            // C trả B 5K
            var payCToB = resultC.DebtList.FirstOrDefault(d => d.UserId == userBId);
            Assert.NotNull(payCToB);
            Assert.Equal(5000, payCToB.Amount);


            // B (Recipient): Thừa 5K
            var resultB = result.Members.First(r => r.UserId == userBId);
            Assert.Equal(50000, resultB.TotalPersonExpense);
            Assert.Equal(1, resultB.DebtList.Count); // Nhận 1 khoản (5K từ C)

            // C nợ B 5K
            var debtCToB = resultB.DebtList.FirstOrDefault(d => d.UserId == userCId);
            Assert.NotNull(debtCToB);
            Assert.Equal(-5000, debtCToB.Amount);
        }

        [Fact]
        public async Task Handle_ShouldThrowUnauthorized_WhenUserNotLoggedIn()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            // Arrange
            var handler = CreateHandler(context, null);
            var request = new CalculateMemberShareQuery(Guid.NewGuid());

            // Act + Assert
            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                handler.Handle(request, CancellationToken.None));

            Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
        }

        [Fact]
        public async Task Handle_ShouldThrowInvalidData_WhenEventNotFound()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            // Arrange
            var handler = CreateHandler(context, Guid.NewGuid());
            var request = new CalculateMemberShareQuery(Guid.NewGuid());

            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                handler.Handle(request, CancellationToken.None));

            Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
        }

        [Fact]
        public async Task Handle_ShouldReturnEmptyResponse_WhenEventHasNoMembers()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var eventId = Guid.NewGuid();

            context.Events.Add(new Event { 
                Id = eventId,
                Note = "Test Split",
                Amount = 0,
            });
            await context.SaveChangesAsync();

            var handler = CreateHandler(context, Guid.NewGuid());

            var result = await handler.Handle(new CalculateMemberShareQuery(eventId), CancellationToken.None);

            Assert.Empty(result.Members);
            Assert.Equal(0, result.TotalExpense);
            Assert.Equal(0, result.AverageExpense);
        }

        [Fact]
        public async Task Handle_ShouldReturnZeroShare_WhenNoTransactions()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var eventId = Guid.NewGuid();
            var uid = Guid.NewGuid();

            context.Users.Add(UserFactory.CreateDefault(uid));

            context.Events.Add(new Event
            {
                Id = eventId,
                Note = "Test Split",
                Amount = 0,
                EventMembers = new List<EventMember>
                {
                    new EventMember { Id = Guid.NewGuid(), EventId = eventId, UserId = uid }
                }
            });

            await context.SaveChangesAsync();

            var handler = CreateHandler(context, uid);

            var result = await handler.Handle(new CalculateMemberShareQuery(eventId), CancellationToken.None);

            Assert.Single(result.Members);
            Assert.Equal(0, result.TotalExpense);
            Assert.Equal(0, result.AverageExpense);
            Assert.Empty(result.Members[0].DebtList);
        }

        [Fact]
        public async Task Handle_ShouldHaveNoDebts_WhenAllPaidEqually()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var eventId = Guid.NewGuid();

            var u1 = Guid.NewGuid();
            var u2 = Guid.NewGuid();
            var u3 = Guid.NewGuid();

            context.Users.AddRange(
                UserFactory.CreateDefault(u1),
                UserFactory.CreateDefault(u2),
                UserFactory.CreateDefault(u3)
            );

            context.Events.Add(new Event
            {
                Id = eventId,
                Note = "Test Split",
                Amount = 0,
                EventMembers =
        {
            new EventMember { UserId = u1, EventId = eventId },
            new EventMember { UserId = u2, EventId = eventId },
            new EventMember { UserId = u3, EventId = eventId },
        }
            });

            context.Transactions.AddRange(
                TransactionFactory.CreateDefault(u1, eventId, 10000),
                TransactionFactory.CreateDefault(u2, eventId, 10000),
                TransactionFactory.CreateDefault(u3, eventId, 10000)
            );

            await context.SaveChangesAsync();

            var handler = CreateHandler(context, u1);
            var result = await handler.Handle(new CalculateMemberShareQuery(eventId), CancellationToken.None);

            Assert.All(result.Members, m => Assert.Empty(m.DebtList));
        }

        [Fact]
        public async Task Handle_ShouldSplitEvenly_WhenOnePersonPaysAll()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new DatabaseContext(options);

            var eventId = Guid.NewGuid();

            var a = Guid.NewGuid();
            var b = Guid.NewGuid();
            var c = Guid.NewGuid();

            context.Users.AddRange(
                UserFactory.CreateDefault(a),
                UserFactory.CreateDefault(b),
                UserFactory.CreateDefault(c)
            );

            context.Events.Add(new Event
            {
                Id = eventId,
                Note = "Test Split",
                Amount = 0,
                EventMembers =
                {
                    new EventMember { UserId = a, EventId = eventId },
                    new EventMember { UserId = b, EventId = eventId },
                    new EventMember { UserId = c, EventId = eventId }
                }
            });

            var tran = TransactionFactory.CreateDefault(a, Guid.NewGuid(), 90000);
            tran.EventId = eventId;

            context.Transactions.Add(tran);

            await context.SaveChangesAsync();

            var handler = CreateHandler(context, a);
            var result = await handler.Handle(new CalculateMemberShareQuery(eventId), CancellationToken.None);

            var avg = 30000;

            var memberB = result.Members.First(x => x.UserId == b);
            var memberC = result.Members.First(x => x.UserId == c);

            Assert.Equal(avg, result.AverageExpense);

            Assert.Single(memberB.DebtList);
            Assert.Single(memberC.DebtList);
        }
    }
}