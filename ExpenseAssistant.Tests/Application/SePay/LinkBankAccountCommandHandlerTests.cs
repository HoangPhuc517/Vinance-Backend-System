using ExpenseAssistant.Application.Commands.SePay;
using ExpenseAssistant.Application.DTOs.Requests.SePay;
using ExpenseAssistant.Application.DTOs.Responses.SePay;
using ExpenseAssistant.Application.Handlers.SePay;
using FluentAssertions;

namespace ExpenseAssistant.Tests.Application.SePay
{
	public class LinkBankAccountCommandHandlerTests : BaseTest
	{
		private LinkBankAccountCommandHandler CreateHandler(
			Mock<ISePayService>? sePayServiceMock = null,
			Mock<IUserContextService>? userContextServiceMock = null)
		{
			sePayServiceMock ??= MockingHelper.CreateMock<ISePayService>();
			userContextServiceMock ??= MockingHelper.CreateMock<IUserContextService>();

			var logger = LoggerFactory.CreateLogger<LinkBankAccountCommandHandler>();

			return new LinkBankAccountCommandHandler(
				sePayServiceMock.Object,
				UnitOfWork,
				userContextServiceMock.Object,
				logger);
		}

		[Fact]
		public async Task Handle_ShouldThrowBaseException_WhenUserNotAuthenticated()
		{
			// Arrange
			var userContextServiceMock = MockingHelper.CreateMock<IUserContextService>();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns((Guid?)null);

			var handler = CreateHandler(userContextServiceMock: userContextServiceMock);
			var request = new SePayLinkBankAccountRequest
			{
				AccessToken = "access_token",
				RefreshToken = "refresh_token",
				BankAccountId = 1
			};
			var command = new LinkBankAccountCommand(request);

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));
			Assert.Equal(StatusCodes.Status401Unauthorized, ex.ErrorCode);
			Assert.Equal("User is not authenticated.", ex.ErrorMessage);
		}

		[Fact]
		public async Task Handle_ShouldThrowBaseException_WhenBankAccountNotFound()
		{
			// Arrange
			var userId = Guid.NewGuid();
			var userContextServiceMock = MockingHelper.CreateMock<IUserContextService>();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns(userId);

			var sePayServiceMock = MockingHelper.CreateMock<ISePayService>();
			sePayServiceMock
				.Setup(x => x.GetBankAccountDetailsAsync(It.IsAny<string>(), It.IsAny<int>()))
				.ReturnsAsync((SePayBankAccountDetailResponse?)null);

			var handler = CreateHandler(sePayServiceMock: sePayServiceMock, userContextServiceMock: userContextServiceMock);
			var request = new SePayLinkBankAccountRequest
			{
				AccessToken = "access_token",
				RefreshToken = "refresh_token",
				BankAccountId = 1
			};
			var command = new LinkBankAccountCommand(request);

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));
			Assert.Equal(StatusCodes.Status404NotFound, ex.ErrorCode);
			ex.ErrorMessage.Should().NotBeNull();
			ex.ErrorMessage.ToString().Should().Contain("Bank account not found on SePay");
		}

		[Fact]
		public async Task Handle_ShouldCreateNewBank_WhenBankDoesNotExist()
		{
			// Arrange
			var userId = Guid.NewGuid();
			var userContextServiceMock = MockingHelper.CreateMock<IUserContextService>();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns(userId);

			var bankAccountId = 123;
			var accountNumber = "1234567890";
			var bankDetailResponse = new SePayBankAccountDetailResponse
			{
				Status = "success",
				Data = new BankAccountDto
				{
					Id = bankAccountId,
					AccountNumber = accountNumber,
					AccountHolderName = "Test User",
					Accumulated = 1000000,
					Bank = new BankDto
					{
						ShortName = "Test Bank",
						FullName = "Test Bank Full Name",
						IconUrl = "https://example.com/icon.png",
						LogoUrl = "https://example.com/logo.png"
					}
				}
			};

			var subAccountsResponse = new SePaySubAccountsResponse
			{
				Status = "success",
				Data = new List<SubAccountDto>
				{
					new SubAccountDto
					{
						Id = 1,
						AccountNumber = "9876543210"
					}
				}
			};

			var sePayServiceMock = MockingHelper.CreateMock<ISePayService>();
			sePayServiceMock
				.Setup(x => x.GetBankAccountDetailsAsync(It.IsAny<string>(), bankAccountId))
				.ReturnsAsync(bankDetailResponse);
			sePayServiceMock
				.Setup(x => x.GetSubAccountsAsync(It.IsAny<string>(), bankAccountId, 1, 1))
				.ReturnsAsync(subAccountsResponse);

			var handler = CreateHandler(sePayServiceMock: sePayServiceMock, userContextServiceMock: userContextServiceMock);
			var request = new SePayLinkBankAccountRequest
			{
				AccessToken = "access_token",
				RefreshToken = "refresh_token",
				BankAccountId = bankAccountId
			};
			var command = new LinkBankAccountCommand(request);

			// Act
			var result = await handler.Handle(command, CancellationToken.None);

			// Assert
			Assert.NotNull(result);
			Assert.NotEqual(Guid.Empty, result.BankId);
			Assert.Equal(bankAccountId, result.BankAccountId);
			Assert.Equal("Test Bank", result.BankName);
			Assert.Equal(accountNumber, result.AccountNumber);
			Assert.Equal("Test User", result.HolderName);
			Assert.Equal("9876543210", result.SubNumber);

			var bank = await Context.Banks.FindAsync(result.BankId);
			Assert.NotNull(bank);
			Assert.Equal(userId, bank.UserId);
			Assert.Equal(accountNumber, bank.BankNumber);
			Assert.Equal("access_token", bank.AccessToken);
			Assert.Equal("refresh_token", bank.RefreshToken);
		}

		[Fact]
		public async Task Handle_ShouldUpdateExistingBank_WhenBankExists()
		{
			// Arrange
			var userId = Guid.NewGuid();
			var userContextServiceMock = MockingHelper.CreateMock<IUserContextService>();
			userContextServiceMock.Setup(x => x.GetUserId()).Returns(userId);

			var existingBank = new Bank
			{
				Id = Guid.NewGuid(),
				UserId = userId,
				BankNumber = "1234567890",
				BankName = "Old Bank Name",
				AccessToken = "old_access_token",
				RefreshToken = "old_refresh_token"
			};
			await Context.Banks.AddAsync(existingBank);
			await Context.SaveChangesAsync();

			var bankAccountId = 123;
			var accountNumber = "1234567890";
			var bankDetailResponse = new SePayBankAccountDetailResponse
			{
				Status = "success",
				Data = new BankAccountDto
				{
					Id = bankAccountId,
					AccountNumber = accountNumber,
					AccountHolderName = "Updated User",
					Accumulated = 2000000,
					Bank = new BankDto
					{
						ShortName = "Updated Bank",
						FullName = "Updated Bank Full Name",
						IconUrl = "https://example.com/new-icon.png",
						LogoUrl = "https://example.com/new-logo.png"
					}
				}
			};

			var sePayServiceMock = MockingHelper.CreateMock<ISePayService>();
			sePayServiceMock
				.Setup(x => x.GetBankAccountDetailsAsync(It.IsAny<string>(), bankAccountId))
				.ReturnsAsync(bankDetailResponse);
			sePayServiceMock
				.Setup(x => x.GetSubAccountsAsync(It.IsAny<string>(), bankAccountId, 1, 1))
				.ThrowsAsync(new Exception("No sub accounts"));

			var handler = CreateHandler(sePayServiceMock: sePayServiceMock, userContextServiceMock: userContextServiceMock);
			var request = new SePayLinkBankAccountRequest
			{
				AccessToken = "new_access_token",
				RefreshToken = "new_refresh_token",
				BankAccountId = bankAccountId
			};
			var command = new LinkBankAccountCommand(request);

			// Act
			var result = await handler.Handle(command, CancellationToken.None);

			// Assert
			Assert.NotNull(result);
			Assert.Equal(existingBank.Id, result.BankId);
			Assert.Equal("Updated Bank", result.BankName);
			Assert.Equal("Updated User", result.HolderName);

			var updatedBank = await Context.Banks.FindAsync(existingBank.Id);
			Assert.NotNull(updatedBank);
			Assert.Equal("Updated Bank", updatedBank.BankName);
			Assert.Equal("new_access_token", updatedBank.AccessToken);
			Assert.Equal("new_refresh_token", updatedBank.RefreshToken);
		}
	}
}

