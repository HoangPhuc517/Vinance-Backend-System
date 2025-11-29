namespace ExpenseAssistant.Tests.Application.Utils
{
    public class BalanceUtilTest : BaseTest
    {
        private readonly BalanceUtil _balanceUtil;

        public BalanceUtilTest()
        {
            var logger = CreateLogger<BalanceUtil>();
            _balanceUtil = new BalanceUtil(UnitOfWork, logger);
        }

        [Fact]
        public async Task AdjustBalanceAsync_ShouldIncreaseBalance_WhenPlus()
        {
            var user = UserFactory.CreateDefault();
            Context.Users.Add(user);
            await SaveAndClearAsync();

            decimal amount = 200000;

            await _balanceUtil.AdjustBalanceAsync(user.Id, amount, BalanceEnum.Plus);

            var updated = await Context.Users.FindAsync(user.Id);
            Assert.NotNull(updated);
            Assert.Equal(user.Balance + amount, updated!.Balance);
        }

        [Fact]
        public async Task AdjustBalanceAsync_ShouldDecreaseBalance_WhenMinus()
        {
            var user = UserFactory.CreateDefault();
            Context.Users.Add(user);
            await SaveAndClearAsync();

            decimal amount = 150000;

            await _balanceUtil.AdjustBalanceAsync(user.Id, amount, BalanceEnum.Minus);

            var updated = await Context.Users.FindAsync(user.Id);
            Assert.NotNull(updated);
            Assert.Equal(user.Balance - amount, updated!.Balance);
        }

        [Fact]
        public async Task AdjustBalanceAsync_ShouldThrow_WhenUserNotFound()
        {
            var missingId = Guid.NewGuid();

            var ex = await Assert.ThrowsAsync<BaseException>(() =>
                _balanceUtil.AdjustBalanceAsync(missingId, 50000, BalanceEnum.Plus));

            Assert.Equal(StatusCodes.Status404NotFound, ex.ErrorCode);
            Assert.Equal(ErrorMessages.USER_NOT_FOUND, ex.ErrorMessage);
        }

        [Fact]
        public async Task AdjustBalanceAsync_ShouldThrow_WhenUnexpectedExceptionOccurs()
        {
            var user = UserFactory.CreateDefault();
            Context.Users.Add(user);
            await SaveAndClearAsync();

            Context.Dispose();

            var ex = await Record.ExceptionAsync(() =>
                _balanceUtil.AdjustBalanceAsync(user.Id, 1000, BalanceEnum.Plus));

            Assert.NotNull(ex);
            Assert.IsNotType<BaseException>(ex);
        }
    }
}
