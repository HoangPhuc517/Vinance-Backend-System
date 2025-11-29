using ExpenseAssistant.Application.Commands.Account;
using ExpenseAssistant.Application.DTOs.Requests.Auth;
using ExpenseAssistant.Application.Handlers.Account;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace ExpenseAssistant.Tests.Application.Account
{
	public class ConfirmEmailCommandHandlerTests : BaseTest
	{
		private Mock<UserManager<User>> CreateUserManager()
		{
			var userStoreMock = MockingHelper.CreateMock<IUserStore<User>>();
			var identityOptions = new IdentityOptions();
			var optionsAccessor = Options.Create(identityOptions);

			return new Mock<UserManager<User>>(
				userStoreMock.Object,
				optionsAccessor,
				null!, null!, null!, null!, null!, null!, null!);
		}

		private ConfirmEmailCommandHandler CreateHandler(Mock<UserManager<User>> userManagerMock)
		{
			var logger = CreateLogger<ConfirmEmailCommandHandler>();
			return new ConfirmEmailCommandHandler(userManagerMock.Object, logger);
		}

		[Fact]
		public async Task Handle_ShouldThrowBaseException_WhenEmailIsEmpty()
		{
			// Arrange
			var userManagerMock = CreateUserManager();
			var handler = CreateHandler(userManagerMock);

			var request = new ConfirmEmailRequest
			{
				email = "",
				token = "token123"
			};
			var command = new ConfirmEmailCommand(request);

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() =>
				handler.Handle(command, CancellationToken.None));

			ex.ErrorCode.Should().Be(StatusCodes.Status400BadRequest);
			ex.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageInvalidEmail);
		}

		[Fact]
		public async Task Handle_ShouldThrowBaseException_WhenUserNotFound()
		{
			// Arrange
			var userManagerMock = CreateUserManager();
			var handler = CreateHandler(userManagerMock);

			var request = new ConfirmEmailRequest
			{
				email = "notfound@example.com",
				token = "token123"
			};
			var command = new ConfirmEmailCommand(request);

			userManagerMock
				.Setup(x => x.FindByEmailAsync(request.email))
				.ReturnsAsync((User?)null);

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() =>
				handler.Handle(command, CancellationToken.None));

			ex.ErrorCode.Should().Be(StatusCodes.Status404NotFound);
			ex.ErrorMessage.Should().Be(ErrorMessages.USER_NOT_FOUND);
		}

		[Fact]
		public async Task Handle_ShouldThrowBaseException_WhenEmailAlreadyConfirmed()
		{
			// Arrange
			var userManagerMock = CreateUserManager();
			var handler = CreateHandler(userManagerMock);

			var request = new ConfirmEmailRequest
			{
				email = "test@example.com",
				token = "token123"
			};
			var command = new ConfirmEmailCommand(request);

			var user = UserFactory.CreateDefault();
			user.Email = request.email;
			user.EmailConfirmed = true;

			userManagerMock
				.Setup(x => x.FindByEmailAsync(request.email))
				.ReturnsAsync(user);

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() =>
				handler.Handle(command, CancellationToken.None));

			ex.ErrorCode.Should().Be(StatusCodes.Status404NotFound);
			ex.ErrorMessage.Should().Be(ErrorMessages.USER_NOT_FOUND);
		}

		[Fact]
		public async Task Handle_ShouldConfirmEmail_WhenRequestIsValid()
		{
			// Arrange
			var userManagerMock = CreateUserManager();
			var handler = CreateHandler(userManagerMock);

			var request = new ConfirmEmailRequest
			{
				email = "test@example.com",
				token = "valid-token"
			};
			var command = new ConfirmEmailCommand(request);

			var user = UserFactory.CreateDefault();
			user.Email = request.email;
			user.EmailConfirmed = false;

			userManagerMock
				.Setup(x => x.FindByEmailAsync(request.email))
				.ReturnsAsync(user);

			userManagerMock
				.Setup(x => x.ConfirmEmailAsync(user, request.token))
				.ReturnsAsync(IdentityResult.Success);

			userManagerMock
				.Setup(x => x.UpdateAsync(user))
				.ReturnsAsync(IdentityResult.Success);

			// Act
			var result = await handler.Handle(command, CancellationToken.None);

			// Assert
			result.Should().Be(SuccessMessages.SuccessMessageConfirmEmail);
			user.EmailConfirmed.Should().BeTrue();

			userManagerMock.VerifyCalled(
				x => x.ConfirmEmailAsync(user, request.token),
				Times.Once());

			userManagerMock.VerifyCalled(
				x => x.UpdateAsync(user),
				Times.Once());
		}

		[Fact]
		public async Task Handle_ShouldThrowBaseException_WhenTokenIsInvalid()
		{
			// Arrange
			var userManagerMock = CreateUserManager();
			var handler = CreateHandler(userManagerMock);

			var request = new ConfirmEmailRequest
			{
				email = "test@example.com",
				token = "invalid-token"
			};
			var command = new ConfirmEmailCommand(request);

			var user = UserFactory.CreateDefault();
			user.Email = request.email;
			user.EmailConfirmed = false;

			userManagerMock
				.Setup(x => x.FindByEmailAsync(request.email))
				.ReturnsAsync(user);

			var errors = new List<IdentityError>
			{
				new IdentityError { Description = "Invalid token" }
			};

			userManagerMock
				.Setup(x => x.ConfirmEmailAsync(user, request.token))
				.ReturnsAsync(IdentityResult.Failed(errors.ToArray()));

			// Act & Assert
			var ex = await Assert.ThrowsAsync<BaseException>(() =>
				handler.Handle(command, CancellationToken.None));

			ex.ErrorCode.Should().Be(StatusCodes.Status400BadRequest);
			ex.ErrorMessage.Should().NotBeNull();
			ex.ErrorMessage!.ToString().Should().Contain(ErrorMessages.ErrorMessageEmailConfirmationError);
			ex.ErrorMessage!.ToString().Should().Contain("Invalid token");
		}
	}
}

