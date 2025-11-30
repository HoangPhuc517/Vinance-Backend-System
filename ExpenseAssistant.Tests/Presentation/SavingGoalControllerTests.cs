using ExpenseAssistant.Application.Commands.SavingGoals;
using ExpenseAssistant.Application.DTOs.Commons;
using ExpenseAssistant.Application.DTOs.Requests.SavingGoals;
using ExpenseAssistant.Application.DTOs.Responses.SavingGoals;
using ExpenseAssistant.Application.Queries.SavingGoals;
using ExpenseAssistant.Domain.Bases;
using ExpenseAssistant.Domain.Enums.SavingGoal;
using ExpenseAssistant.Domain.Enums.SavingType;
using ExpenseAssistant.Presentation.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseAssistant.Tests.Presentation
{
	public class SavingGoalControllerTests : BaseTest
	{
		private Mock<ISender> CreateSenderMock()
		{
			return MockingHelper.CreateMock<ISender>();
		}

		private SavingGoalController CreateController(Mock<ISender>? senderMock = null)
		{
			senderMock ??= CreateSenderMock();

			var controller = new SavingGoalController(senderMock.Object);

			// Setup HttpContext for controller
			var httpContext = new DefaultHttpContext();
			controller.ControllerContext = new ControllerContext
			{
				HttpContext = httpContext
			};

			return controller;
		}

		[Fact]
		public async Task GetSavingGoals_ShouldReturnPaginatedList()
		{
			// Arrange
			var senderMock = CreateSenderMock();
			var controller = CreateController(senderMock: senderMock);
			var filter = new GetOwnSavingGoalRequest
			{
				PageIndex = 1,
				PageSize = 10
			};

			var expectedResult = new BasePaginatedList<GetOwnSavingGoalResponse>(
				new List<GetOwnSavingGoalResponse>(), 0, 1, 10);

			senderMock
				.Setup(x => x.Send(It.IsAny<GetOwnSavingGoalQuery>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync(expectedResult);

			// Act
			var result = await controller.GetSavingGoals(filter);

			// Assert
			var actionResult = Assert.IsType<ActionResult<BasePaginatedList<GetOwnSavingGoalResponse>>>(result);
			Assert.Equal(expectedResult, actionResult.Value);
		}

		[Fact]
		public async Task GetSavingTypes_ShouldReturnList()
		{
			// Arrange
			var senderMock = CreateSenderMock();
			var controller = CreateController(senderMock: senderMock);
			SavingTypeStatus? status = null;

			var expectedResult = new List<SavingTypeResponse>
			{
				new SavingTypeResponse
				{
					Id = Guid.NewGuid(),
					Name = "Test Type",
					Status = SavingTypeStatus.Active.ToString()
				}
			};

			senderMock
				.Setup(x => x.Send(It.IsAny<GetSavingTypesQuery>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync(expectedResult);

			// Act
			var result = await controller.GetSavingTypes(status);

			// Assert
			var actionResult = Assert.IsType<ActionResult<IEnumerable<SavingTypeResponse>>>(result);
			Assert.Equal(expectedResult, actionResult.Value);
		}

		[Fact]
		public async Task GetSavingTypes_ShouldFilterByStatus_WhenStatusIsProvided()
		{
			// Arrange
			var senderMock = CreateSenderMock();
			var controller = CreateController(senderMock: senderMock);
			var status = SavingTypeStatus.Active;

			var expectedResult = new List<SavingTypeResponse>
			{
				new SavingTypeResponse
				{
					Id = Guid.NewGuid(),
					Name = "Test Type",
					Status = SavingTypeStatus.Active.ToString()
				}
			};

			senderMock
				.Setup(x => x.Send(It.IsAny<GetSavingTypesQuery>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync(expectedResult);

			// Act
			var result = await controller.GetSavingTypes(status);

			// Assert
			var actionResult = Assert.IsType<ActionResult<IEnumerable<SavingTypeResponse>>>(result);
			Assert.Equal(expectedResult, actionResult.Value);
		}

		[Fact]
		public async Task GetSavingGoalById_ShouldReturnDetail()
		{
			// Arrange
			var senderMock = CreateSenderMock();
			var controller = CreateController(senderMock: senderMock);
			var id = Guid.NewGuid();

			var expectedResult = new GetSavingGoalDetailResponse
			{
				Sumaries = new SavingSumary
				{
					Id = id,
					TargetAmount = 1000000,
					AmountAvailable = 500000
				},
				Statistic = new StatisticS
				{
					MaxAmount = 100000,
					ChartValue = new List<ColumnValue>()
				}
			};

			senderMock
				.Setup(x => x.Send(It.IsAny<GetSavingGoalDetailQuery>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync(expectedResult);

			// Act
			var result = await controller.GetSavingGoalById(id);

			// Assert
			var actionResult = Assert.IsType<ActionResult<GetSavingGoalDetailResponse>>(result);
			Assert.Equal(expectedResult, actionResult.Value);
		}

		[Fact]
		public async Task GetSavingGoalTransactions_ShouldReturnPaginatedList()
		{
			// Arrange
			var senderMock = CreateSenderMock();
			var controller = CreateController(senderMock: senderMock);
			var id = Guid.NewGuid();
			var filter = new GetSavingTransactionsRequest
			{
				PageIndex = 1,
				PageSize = 10
			};

			var expectedResult = new BasePaginatedList<GetSavingTransactionsResponse>(
				new List<GetSavingTransactionsResponse>(), 0, 1, 10);

			senderMock
				.Setup(x => x.Send(It.IsAny<GetSavingTransactionsQuery>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync(expectedResult);

			// Act
			var result = await controller.GetSavingGoalTransactions(id, filter);

			// Assert
			var actionResult = Assert.IsType<ActionResult<BasePaginatedList<GetSavingTransactionsResponse>>>(result);
			Assert.Equal(expectedResult, actionResult.Value);
		}

		[Fact]
		public async Task CreateSavingGoalTransaction_ShouldReturnGuid()
		{
			// Arrange
			var senderMock = CreateSenderMock();
			var controller = CreateController(senderMock: senderMock);
			var id = Guid.NewGuid();
			var request = new CreateSavingTransactionRequest
			{
				Amount = 100000
			};
			var expectedGuid = Guid.NewGuid();

			senderMock
				.Setup(x => x.Send(It.IsAny<CreateSavingTransactionCommand>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync(expectedGuid);

			// Act
			var result = await controller.CreateSavingGoalTransaction(id, request);

			// Assert
			var actionResult = Assert.IsType<ActionResult<Guid>>(result);
			Assert.Equal(expectedGuid, actionResult.Value);
		}

		[Fact]
		public async Task CreateSavingGoal_ShouldReturnGuid()
		{
			// Arrange
			var senderMock = CreateSenderMock();
			var controller = CreateController(senderMock: senderMock);
			var request = new CreateSavingGoalRequest
			{
				SavingTypeId = Guid.NewGuid(),
				TargetAmount = 1000000,
				StartDate = DateTimeOffset.UtcNow.AddDays(1),
				EndDate = DateTimeOffset.UtcNow.AddDays(30)
			};
			var expectedGuid = Guid.NewGuid();

			senderMock
				.Setup(x => x.Send(It.IsAny<CreateSavingGoalCommand>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync(expectedGuid);

			// Act
			var result = await controller.CreateSavingGoal(request);

			// Assert
			var actionResult = Assert.IsType<ActionResult<Guid>>(result);
			Assert.Equal(expectedGuid, actionResult.Value);
		}

		[Fact]
		public async Task UpdateSavingGoal_ShouldReturnNoContent()
		{
			// Arrange
			var senderMock = CreateSenderMock();
			var controller = CreateController(senderMock: senderMock);
			var id = Guid.NewGuid();
			var request = new UpdateSavingGoalRequest
			{
				TargetAmount = 2000000
			};

			senderMock
				.Setup(x => x.Send(It.IsAny<UpdateSavingGoalCommand>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync(Unit.Value);

			// Act
			var result = await controller.UpdateSavingGoal(id, request);

			// Assert
			Assert.IsType<NoContentResult>(result);
		}
	}
}

