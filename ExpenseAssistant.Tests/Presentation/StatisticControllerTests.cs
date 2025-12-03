namespace ExpenseAssistant.Tests.Presentation
{
    public class StatisticControllerTests
    {
        private readonly StatisticController _controller;
        private readonly Mock<ISender> _senderMock;

        public StatisticControllerTests()
        {
            _senderMock = new Mock<ISender>();
            _controller = new StatisticController(_senderMock.Object);
        }

        // =====================================================================
        // 1. TEST: /api/statistic/overview
        // =====================================================================

        [Fact]
        public async Task GetStatisticOverview_ReturnsOkWithData()
        {
            // Arrange
            var request = new OverviewRequest();

            var response = new OverviewResponse
            {
                IncomeTotal = 1000,
                ExpenseTotal = 500,
                MaxIncome = 300,
                MaxExpense = 200,
                Periods =
                {
                    new Period { Index = 1, Income = 100, Expense = 50 },
                    new Period { Index = 2, Income = 200, Expense = 100 }
                }
            };

            _senderMock
                .Setup(s => s.Send(It.IsAny<OverviewStatisticQuery>(), default))
                .ReturnsAsync(response);

            // Act
            var actionResult = await _controller.GetStatisticOverview(request);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(actionResult.Result);
            var data = Assert.IsType<OverviewResponse>(ok.Value);

            Assert.Equal(1000, data.IncomeTotal);
            Assert.Equal(500, data.ExpenseTotal);
            Assert.Equal(300, data.MaxIncome);
            Assert.Equal(200, data.MaxExpense);
            Assert.Equal(2, data.Periods.Count);

            _senderMock.Verify(
                s => s.Send(It.IsAny<OverviewStatisticQuery>(), default),
                Times.Once
            );
        }

        // =====================================================================
        // 2. TEST: /api/statistic/transaction-state
        // =====================================================================

        [Fact]
        public async Task GetTransactionStateStatistic_ReturnsOkWithData()
        {
            // Arrange
            var request = new TransactionStateRequest();

            var response = new TransactionStateResponse
            {
                Total = 1500,
                AveragePerDay = 50,
                TransactionCount = 30,
                Max = 300,
                CategoryTotal =
                {
                    new CategoryTotal { Id = Guid.NewGuid(), Name = "Food", AmountTotal = 500 },
                    new CategoryTotal { Id = Guid.NewGuid(), Name = "Transport", AmountTotal = 200 }
                }
            };

            _senderMock
                .Setup(s => s.Send(It.IsAny<TransactionStateStatisticQuery>(), default))
                .ReturnsAsync(response);

            // Act
            var actionResult = await _controller.GetTransactionStateStatistic(request);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(actionResult.Result);
            var data = Assert.IsType<TransactionStateResponse>(ok.Value);

            Assert.Equal(1500, data.Total);
            Assert.Equal(50, data.AveragePerDay);
            Assert.Equal(30, data.TransactionCount);
            Assert.Equal(300, data.Max);
            Assert.Equal(2, data.CategoryTotal.Count);

            _senderMock.Verify(
                s => s.Send(It.IsAny<TransactionStateStatisticQuery>(), default),
                Times.Once
            );
        }

        // =====================================================================
        // 3. TEST: /api/statistic/transaction-category
        // =====================================================================

        [Fact]
        public async Task GetTransactionCategoryStatistic_ReturnsOkWithData()
        {
            // Arrange
            var request = new TransactionCategoryStatisticRequest();

            var response = new TransactionCategoryStatisticResponse
            {
                Total = 1000,
                Average = 200,
                Max = 400,
                Periods =
                {
                    new PeriodOfTran { Index = 1, Total = 200 },
                    new PeriodOfTran { Index = 2, Total = 300 }
                }
            };

            _senderMock
                .Setup(s => s.Send(It.IsAny<TransactionCategoryStatisticQuery>(), default))
                .ReturnsAsync(response);

            // Act
            var actionResult = await _controller.GetTransactionCategoryStatistic(request);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(actionResult.Result);
            var data = Assert.IsType<TransactionCategoryStatisticResponse>(ok.Value);

            Assert.Equal(1000, data.Total);
            Assert.Equal(200, data.Average);
            Assert.Equal(400, data.Max);
            Assert.Equal(2, data.Periods.Count);

            _senderMock.Verify(
                s => s.Send(It.IsAny<TransactionCategoryStatisticQuery>(), default),
                Times.Once
            );
        }

        // =====================================================================
        // 4. TEST: /api/statistic/home
        // =====================================================================

        [Fact]
        public async Task GetHomeStatistic_ReturnsOkWithData()
        {
            // Arrange
            var response = new HomeStatisticResponse
            {
                TotalBalance = 5000,
                IncomeThisMonth = 2000,
                ExpenseThisMonth = 1500,
                MaxAmount = 3000,
                SavingGoals =
                {
                    new SavingGoalRender
                    {
                        Id = Guid.NewGuid(),
                        TargetAmount = 1000,
                        AmountAvailable = 400
                    }
                },
                Chart =
                {
                    new PeriodOfDate { Index = 1, Income = 100, Expense = 50 }
                },
                CategoriesTops =
                {
                    new CategoriesTop { Id = Guid.NewGuid(), Name = "Food", TotalAmount = 300 }
                },
                ExpenseResponses =
                {
                    new ExpenseResponse { /* bạn có thể bỏ trống nếu không cần assert */ }
                }
            };

            _senderMock
                .Setup(s => s.Send(It.IsAny<HomeStatisticQuery>(), default))
                .ReturnsAsync(response);

            // Act
            var actionResult = await _controller.GetHomeStatistic();

            // Assert
            var ok = Assert.IsType<OkObjectResult>(actionResult.Result);
            var data = Assert.IsType<HomeStatisticResponse>(ok.Value);

            Assert.Equal(5000, data.TotalBalance);
            Assert.Equal(2000, data.IncomeThisMonth);
            Assert.Equal(1500, data.ExpenseThisMonth);
            Assert.Equal(1, data.SavingGoals.Count);
            Assert.Equal(1, data.Chart.Count);
            Assert.Equal(1, data.CategoriesTops.Count);
            Assert.Equal(3000, data.MaxAmount);

            _senderMock.Verify(
                s => s.Send(It.IsAny<HomeStatisticQuery>(), default),
                Times.Once
            );
        }
    }
}
