using ExpenseAssistant.Application.Handlers.SePay;
using ExpenseAssistant.Application.Queries.SePay;
using FluentAssertions;

namespace ExpenseAssistant.Tests.Application.SePay
{
	public class GenerateQRCodeQueryHandlerTests : BaseTest
	{
		private GenerateQRCodeQueryHandler CreateHandler(
			Mock<IUserContextService>? userContextServiceMock = null)
		{
			userContextServiceMock ??= MockingHelper.CreateMock<IUserContextService>();

			var logger = LoggerFactory.CreateLogger<GenerateQRCodeQueryHandler>();

			return new GenerateQRCodeQueryHandler(
				UnitOfWork,
				userContextServiceMock.Object,
				logger);
		}

		[Fact]
		public async Task Handle_ShouldThrowBaseException_WhenAmountIsZero()
		{
			// Arrange
			var userId = Guid.NewGuid();
			var userContextServiceMock = MockingHelper.CreateMock<IUserContextService>();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns(userId);

			var handler = CreateHandler(userContextServiceMock: userContextServiceMock);
			var query = new GenerateQRCodeQuery(0, Guid.NewGuid());

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(query, CancellationToken.None));
			Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
			ex.ErrorMessage.Should().NotBeNull();
		}

		[Fact]
		public async Task Handle_ShouldThrowBaseException_WhenAmountIsNegative()
		{
			// Arrange
			var userId = Guid.NewGuid();
			var userContextServiceMock = MockingHelper.CreateMock<IUserContextService>();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns(userId);

			var handler = CreateHandler(userContextServiceMock: userContextServiceMock);
			var query = new GenerateQRCodeQuery(-100, Guid.NewGuid());

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(query, CancellationToken.None));
			Assert.Equal(StatusCodes.Status400BadRequest, ex.ErrorCode);
			ex.ErrorMessage.Should().NotBeNull();
		}

		[Fact]
		public async Task Handle_ShouldThrowBaseException_WhenBankNotFound()
		{
			// Arrange
			var userId = Guid.NewGuid();
			var userContextServiceMock = MockingHelper.CreateMock<IUserContextService>();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns(userId);

			var handler = CreateHandler(userContextServiceMock: userContextServiceMock);
			var query = new GenerateQRCodeQuery(100000, Guid.NewGuid());

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(query, CancellationToken.None));
			Assert.Equal(StatusCodes.Status404NotFound, ex.ErrorCode);
			ex.ErrorMessage.Should().NotBeNull();
		}

		[Fact]
		public async Task Handle_ShouldReturnQRUrl_WhenBankExists()
		{
			// Arrange
			var userId = Guid.NewGuid();
			var userContextServiceMock = MockingHelper.CreateMock<IUserContextService>();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns(userId);

			var bank = new Bank
			{
				Id = Guid.NewGuid(),
				UserId = userId,
				BankNumber = "1234567890",
				BankName = "Test Bank",
				SubNumber = null
			};
			await Context.Banks.AddAsync(bank);
			await Context.SaveChangesAsync();

			var handler = CreateHandler(userContextServiceMock: userContextServiceMock);
			var savingGoalId = Guid.NewGuid();
			var amount = 100000m;
			var query = new GenerateQRCodeQuery(amount, savingGoalId);

			// Act
			var result = await handler.Handle(query, CancellationToken.None);

			// Assert
			Assert.NotNull(result);
			Assert.Contains("qr.sepay.vn/img", result);
			Assert.Contains(Uri.EscapeDataString(bank.BankNumber), result);
			Assert.Contains(Uri.EscapeDataString(bank.BankName), result);
			Assert.Contains($"amount={(int)amount}", result);
		}

		[Fact]
		public async Task Handle_ShouldUseSubNumber_WhenSubNumberExists()
		{
			// Arrange
			var userId = Guid.NewGuid();
			var userContextServiceMock = MockingHelper.CreateMock<IUserContextService>();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns(userId);

			var bank = new Bank
			{
				Id = Guid.NewGuid(),
				UserId = userId,
				BankNumber = "1234567890",
				SubNumber = "9876543210",
				BankName = "Test Bank"
			};
			await Context.Banks.AddAsync(bank);
			await Context.SaveChangesAsync();

			var handler = CreateHandler(userContextServiceMock: userContextServiceMock);
			var savingGoalId = Guid.NewGuid();
			var amount = 100000m;
			var query = new GenerateQRCodeQuery(amount, savingGoalId);

			// Act
			var result = await handler.Handle(query, CancellationToken.None);

			// Assert
			Assert.NotNull(result);
			Assert.Contains(Uri.EscapeDataString(bank.SubNumber!), result);
			Assert.DoesNotContain(Uri.EscapeDataString(bank.BankNumber), result);
		}
	}
}

