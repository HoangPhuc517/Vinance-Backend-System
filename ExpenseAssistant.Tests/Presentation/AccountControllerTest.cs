namespace ExpenseAssistant.Tests.Presentation
{
    public class AccountControllerTest
    {
        private readonly Mock<ISender> _sender;
        private readonly AccountController _controller;

        public AccountControllerTest()
        {
            _sender = new Mock<ISender>();
            _controller = new AccountController(_sender.Object);
        }

        // ---------------------------------------------------------
        // 1. GET ACCOUNT LIST
        // ---------------------------------------------------------
        [Fact]
        public async Task GetAccountList_ReturnsOk()
        {
            var request = new AccountRequest();
            var expected = new BasePaginatedList<GetListAccountResponse>();

            _sender.Setup(x => x.Send(It.IsAny<AccountListQuery>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(expected);

            var result = await _controller.GetAccountList(request);

            var ok = Assert.IsType<ActionResult<BasePaginatedList<GetListAccountResponse>>>(result);
            Assert.Equal(expected, ok.Value);

            _sender.Verify(x => x.Send(It.IsAny<AccountListQuery>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        // ---------------------------------------------------------
        // 2. GET CURRENT ACCOUNT DETAIL
        // ---------------------------------------------------------
        [Fact]
        public async Task GetAccountDetail_ReturnsOk()
        {
            var expected = new AccountResponse();

            _sender.Setup(x => x.Send(It.IsAny<AccountDetailQurery>(), It.IsAny<CancellationToken>()))
                   .ReturnsAsync(expected);

            var result = await _controller.GetAccountDetail();

            var ok = Assert.IsType<ActionResult<AccountResponse>>(result);
            Assert.Equal(expected, ok.Value);

            _sender.Verify(x => x.Send(It.IsAny<AccountDetailQurery>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        // ---------------------------------------------------------
        // 3. UPDATE CURRENT ACCOUNT
        // ---------------------------------------------------------
        [Fact]
        public async Task UpdateAccountDetail_ReturnsNoContent()
        {
            var request = new UpdateAccountRequest();

            _sender.Setup(x => x.Send(It.IsAny<UpdateAccountCommand>(), It.IsAny<CancellationToken>()))
                   .Returns(Task.FromResult(Unit.Value));

            await _controller.UpdateAccountDetail(request);

            _sender.Verify(x => x.Send(It.Is<UpdateAccountCommand>(cmd => cmd.UpdateAccountRequest == request),
                                       It.IsAny<CancellationToken>()),
                           Times.Once);
        }

        // ---------------------------------------------------------
        // 4. UPLOAD AVATAR
        // ---------------------------------------------------------
        [Fact]
        public async Task UploadAvatar_ReturnsNoContent()
        {
            var fileMock = new Mock<IFormFile>();

            _sender.Setup(x => x.Send(It.IsAny<UpdateAccountCommand>(), It.IsAny<CancellationToken>()))
                   .Returns(Task.FromResult(Unit.Value));

            await _controller.UploadAvatar(fileMock.Object);

            _sender.Verify(x => x.Send(It.Is<UploadAvatarCommand>(cmd => cmd.AvatarFile == fileMock.Object),
                                       It.IsAny<CancellationToken>()),
                           Times.Once);
        }
    }
}
