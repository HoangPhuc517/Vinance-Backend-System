using ExpenseAssistant.Application.Services;
using ExpenseAssistant.Application.Utils.Interface;

namespace ExpenseAssistant.Tests.Presentation
{
	public class SubscriptionControllerTests : BaseTest
	{
		private Mock<ISender> CreateSenderMock()
		{
			return MockingHelper.CreateMock<ISender>();
		}

		private Mock<IFeaturePermissionUtil> CreateFeaturePermissionUtilMock()
		{
			return MockingHelper.CreateMock<IFeaturePermissionUtil>();
		}

		private Mock<IUserContextService> CreateUserContextServiceMock()
		{
			return MockingHelper.CreateMock<IUserContextService>();
		}

		private SubscriptionController CreateController(
			Mock<ISender>? senderMock = null,
			Mock<IFeaturePermissionUtil>? featurePermissionUtilMock = null,
			Mock<IUserContextService>? userContextServiceMock = null)
		{
			senderMock ??= CreateSenderMock();
			featurePermissionUtilMock ??= CreateFeaturePermissionUtilMock();
			userContextServiceMock ??= CreateUserContextServiceMock();

			var controller = new SubscriptionController(
				senderMock.Object,
				featurePermissionUtilMock.Object,
				userContextServiceMock.Object);

			// Setup HttpContext for controller
			var httpContext = new DefaultHttpContext();
			controller.ControllerContext = new ControllerContext
			{
				HttpContext = httpContext
			};

			return controller;
		}

		[Fact]
		public async Task GetSubscriptions_ShouldReturnPaginatedList()
		{
			// Arrange
			var senderMock = CreateSenderMock();
			var controller = CreateController(senderMock: senderMock);
			var request = new GetSubscriptionListRequest
			{
				PageIndex = 1,
				PageSize = 10
			};

			var expectedResult = new BasePaginatedList<SubscriptionResponse>(
				new List<SubscriptionResponse>
				{
					new SubscriptionResponse
					{
						Id = Guid.NewGuid(),
						Name = "Premium Plan",
						Price = 100000,
						DurationInDays = 30,
						IsActive = true
					}
				},
				1,
				1,
				10);

			senderMock
				.Setup(x => x.Send(It.IsAny<SubscriptionListQuery>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync(expectedResult);

			// Act
			var result = await controller.GetSubscriptions(request);

			// Assert
			var actionResult = Assert.IsType<ActionResult<BasePaginatedList<SubscriptionResponse>>>(result);
			var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
			Assert.Equal(expectedResult, okResult.Value);
		}

		[Fact]
		public async Task GetSubscriptions_ShouldReturnEmptyList_WhenNoSubscriptions()
		{
			// Arrange
			var senderMock = CreateSenderMock();
			var controller = CreateController(senderMock: senderMock);
			var request = new GetSubscriptionListRequest
			{
				PageIndex = 1,
				PageSize = 10
			};

			var expectedResult = new BasePaginatedList<SubscriptionResponse>(
				new List<SubscriptionResponse>(),
				0,
				1,
				10);

			senderMock
				.Setup(x => x.Send(It.IsAny<SubscriptionListQuery>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync(expectedResult);

			// Act
			var result = await controller.GetSubscriptions(request);

			// Assert
			var actionResult = Assert.IsType<ActionResult<BasePaginatedList<SubscriptionResponse>>>(result);
			var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
			var response = Assert.IsType<BasePaginatedList<SubscriptionResponse>>(okResult.Value);
			Assert.Empty(response.Items);
			Assert.Equal(0, response.TotalItems);
		}

		[Fact]
		public async Task GetSubscriptions_ShouldFilterByIsActive_WhenIsActiveIsProvided()
		{
			// Arrange
			var senderMock = CreateSenderMock();
			var controller = CreateController(senderMock: senderMock);
			var request = new GetSubscriptionListRequest
			{
				IsActive = true,
				PageIndex = 1,
				PageSize = 10
			};

			var expectedResult = new BasePaginatedList<SubscriptionResponse>(
				new List<SubscriptionResponse>
				{
					new SubscriptionResponse
					{
						Id = Guid.NewGuid(),
						Name = "Active Plan",
						Price = 100000,
						IsActive = true
					}
				},
				1,
				1,
				10);

			senderMock
				.Setup(x => x.Send(It.Is<SubscriptionListQuery>(q => q.Request.IsActive == true), It.IsAny<CancellationToken>()))
				.ReturnsAsync(expectedResult);

			// Act
			var result = await controller.GetSubscriptions(request);

			// Assert
			var actionResult = Assert.IsType<ActionResult<BasePaginatedList<SubscriptionResponse>>>(result);
			var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
			var response = Assert.IsType<BasePaginatedList<SubscriptionResponse>>(okResult.Value);
			Assert.All(response.Items, item => Assert.True(item.IsActive));
		}

		[Fact]
		public async Task GetSubscriptions_ShouldFilterByKeyword_WhenKeywordIsProvided()
		{
			// Arrange
			var senderMock = CreateSenderMock();
			var controller = CreateController(senderMock: senderMock);
			var request = new GetSubscriptionListRequest
			{
				Keyword = "Premium",
				PageIndex = 1,
				PageSize = 10
			};

			var expectedResult = new BasePaginatedList<SubscriptionResponse>(
				new List<SubscriptionResponse>
				{
					new SubscriptionResponse
					{
						Id = Guid.NewGuid(),
						Name = "Premium Plan",
						Price = 100000,
						IsActive = true
					}
				},
				1,
				1,
				10);

			senderMock
				.Setup(x => x.Send(It.Is<SubscriptionListQuery>(q => q.Request.Keyword == "Premium"), It.IsAny<CancellationToken>()))
				.ReturnsAsync(expectedResult);

			// Act
			var result = await controller.GetSubscriptions(request);

			// Assert
			var actionResult = Assert.IsType<ActionResult<BasePaginatedList<SubscriptionResponse>>>(result);
			var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
			var response = Assert.IsType<BasePaginatedList<SubscriptionResponse>>(okResult.Value);
			Assert.Contains(response.Items, item => item.Name.Contains("Premium", StringComparison.OrdinalIgnoreCase));
		}
	}
}

