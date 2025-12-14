using ExpenseAssistant.Application.Commands.Account;
using ExpenseAssistant.Application.DTOs.Requests.Auth;
using ExpenseAssistant.Application.Handlers.Account;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace ExpenseAssistant.Tests.Application.Account;

public class RegisterCommandHandlerTests
{
    private readonly Mock<IEmailService> _emailServiceMock;
    private readonly Mock<UserManager<User>> _userManagerMock;
    private readonly Mock<RoleManager<IdentityRole<Guid>>> _roleManagerMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IConfigSystemUtil> _configSystemMock;
    private readonly Mock<ILogger<RegisterCommandHandler>> _loggerMock;

    public RegisterCommandHandlerTests()
    {
        _emailServiceMock = MockingHelper.CreateMock<IEmailService>();

        var userStoreMock = MockingHelper.CreateMock<IUserStore<User>>();

        // Tạo IdentityOptions thực thay vì mock thuộc tính Options (Options không virtual nên Moq không setup được)
        var identityOptions = new IdentityOptions();
        var optionsAccessor = Options.Create(identityOptions);

        _userManagerMock = new Mock<UserManager<User>>(
            userStoreMock.Object,
            optionsAccessor,
            null!, null!, null!, null!, null!, null!, null!);

        var roleStoreMock = MockingHelper.CreateMock<IRoleStore<IdentityRole<Guid>>>();
        _roleManagerMock = new Mock<RoleManager<IdentityRole<Guid>>>(
            roleStoreMock.Object,
            null!, null!, null!, null!);

        _mapperMock = MockingHelper.CreateMock<IMapper>();
        _unitOfWorkMock = MockingHelper.CreateMock<IUnitOfWork>();
        _configSystemMock = MockingHelper.CreateMock<IConfigSystemUtil>();
        _loggerMock = MockingHelper.CreateMock<ILogger<RegisterCommandHandler>>();
    }

    private RegisterCommandHandler CreateHandler()
    {
        return new RegisterCommandHandler(
            _emailServiceMock.Object,
            _loggerMock.Object,
            _userManagerMock.Object,
            _roleManagerMock.Object,
            _mapperMock.Object,
            _unitOfWorkMock.Object,
            _configSystemMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldThrowEmailTaken_WhenEmailAlreadyExists()
    {
        // Arrange
        var request = new RegisterRequest
        {
            FullName = "Test User",
            Email = "test@example.com",
            PhoneNumber = "0123456789",
            Password = "Password1!"
        };
        var command = new RegisterCommand(request);

        var existingUser = new User { Email = request.Email };

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(request.Email))
            .ReturnsAsync(existingUser);

        var handler = CreateHandler();

        // Act
        var ex = await Assert.ThrowsAsync<BaseException>(() => handler.Handle(command, CancellationToken.None));

        // Assert
        ex.ErrorCode.Should().Be(StatusCodes.Status400BadRequest);
        ex.ErrorMessage.Should().Be(ErrorMessages.ErrorMessageEmailTaken);
    }

    [Fact]
    public async Task Handle_ShouldCreateUserAndSendConfirmation_WhenRequestIsValid()
    {
        // Arrange
        // Tạo InMemory Database để _userManager.Users.AnyAsync() có thể chạy được
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var context = new DatabaseContext(options);

        var request = new RegisterRequest
        {
            FullName = "Test User",
            Email = "test@example.com",
            PhoneNumber = "0123456789",
            Password = "Password1!"
        };
        var command = new RegisterCommand(request);

        _userManagerMock
            .Setup(x => x.FindByEmailAsync(request.Email))
            .ReturnsAsync((User?)null);

        // Setup _userManager.Users trả về DbSet thật từ InMemory DB (hỗ trợ async)
        _userManagerMock
            .Setup(x => x.Users)
            .Returns(context.Users);

        // Add basic subscription to in-memory database
        var basicSubscription = new Subscription
        {
            Id = Guid.NewGuid(),
            Price = 0,
            IsActive = true,
            DeletedTime = null
        };
        context.Subscriptions.Add(basicSubscription);
        await context.SaveChangesAsync();

        // Setup UnitOfWork to use real repositories with in-memory database
        _unitOfWorkMock
            .Setup(x => x.GetRepository<Subscription>())
            .Returns(new GenericRepository<Subscription>(context));

        _unitOfWorkMock
            .Setup(x => x.GetRepository<Membership>())
            .Returns(new GenericRepository<Membership>(context));

        // Config system defaults
        _configSystemMock
            .Setup(x => x.GetAsync<bool>("LockoutEnabled", true))
            .ReturnsAsync(true);
        _configSystemMock
            .Setup(x => x.GetAsync<int>("MaxFailedAttempts", 5))
            .ReturnsAsync(5);
        _configSystemMock
            .Setup(x => x.GetAsync<int>("LockoutMinutes", 5))
            .ReturnsAsync(5);

        // Mapping from RegisterRequest to User
        var mappedUser = new User
        {
            Id = Guid.NewGuid(),
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            FullName = request.FullName
        };
        _mapperMock
            .Setup(m => m.Map<User>(request))
            .Returns(mappedUser);

        _userManagerMock
            .Setup(x => x.CreateAsync(mappedUser, request.Password))
            .ReturnsAsync(IdentityResult.Success);

        _emailServiceMock
            .Setup(x => x.SendConfirmEmailAsync(mappedUser.Email!))
            .Returns(Task.CompletedTask);

        _userManagerMock
            .Setup(x => x.AddToRoleAsync(mappedUser, RoleEnum.Member.ToString()))
            .ReturnsAsync(IdentityResult.Success);

        _unitOfWorkMock
            .Setup(x => x.SaveAsync())
            .Returns(async () => await context.SaveChangesAsync());

        var handler = CreateHandler();

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().Be(mappedUser.Id.ToString());

        _emailServiceMock.VerifyCalled(
            x => x.SendConfirmEmailAsync(mappedUser.Email!),
            Times.Once());

        _userManagerMock.VerifyCalled(
            x => x.AddToRoleAsync(mappedUser, RoleEnum.Member.ToString()),
            Times.Once());

        _unitOfWorkMock.VerifyCalled(
            x => x.BeginTransaction(),
            Times.Once());

        _unitOfWorkMock.VerifyCalled(
            x => x.SaveAsync(),
            Times.Once());

        _unitOfWorkMock.VerifyCalled(
            x => x.CommitTransaction(),
            Times.Once());
    }
}


