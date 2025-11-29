using ExpenseAssistant.Application.Queries.SavingGoals;
using ExpenseAssistant.Application.Handlers.SavingGoals;
using ExpenseAssistant.Application.DTOs.Requests.SavingGoals;
using ExpenseAssistant.Domain.Enums.SavingType;

namespace ExpenseAssistant.Tests.Application.SavingGoals
{
	public class GetSavingTypesQueryHandlerTests : BaseTest
	{
		private GetSavingTypesQueryHandler CreateHandler()
		{
			var logger = LoggerFactory.CreateLogger<GetSavingTypesQueryHandler>();

			return new GetSavingTypesQueryHandler(
				UnitOfWork,
				Mapper,
				logger);
		}

		[Fact]
		public async Task Handle_ShouldReturnEmptyList_WhenNoSavingTypesExist()
		{
			// Arrange
			var handler = CreateHandler();
			var query = new GetSavingTypesQuery();

			// Act
			var result = await handler.Handle(query, CancellationToken.None);

			// Assert
			Assert.NotNull(result);
			Assert.Empty(result);
		}

		[Fact]
		public async Task Handle_ShouldReturnAllNonDeletedSavingTypes_WhenStatusIsNull()
		{
			// Arrange
			var savingType1 = new SavingType
			{
				Id = Guid.NewGuid(),
				Name = "Type A",
				Status = SavingTypeStatus.Active.ToString()
			};

			var savingType2 = new SavingType
			{
				Id = Guid.NewGuid(),
				Name = "Type B",
				Status = SavingTypeStatus.Active.ToString()
			};

			var savingType3 = new SavingType
			{
				Id = Guid.NewGuid(),
				Name = "Type C",
				Status = SavingTypeStatus.InActive.ToString()
			};

			await Context.SavingTypes.AddRangeAsync(savingType1, savingType2, savingType3);
			await Context.SaveChangesAsync();

			var handler = CreateHandler();
			var query = new GetSavingTypesQuery();

			// Act
			var result = await handler.Handle(query, CancellationToken.None);

			// Assert
			Assert.NotNull(result);
			Assert.Equal(3, result.Count);
		}

		[Fact]
		public async Task Handle_ShouldReturnFilteredByStatus_WhenStatusIsProvided()
		{
			// Arrange
			var savingType1 = new SavingType
			{
				Id = Guid.NewGuid(),
				Name = "Type A",
				Status = SavingTypeStatus.Active.ToString()
			};

			var savingType2 = new SavingType
			{
				Id = Guid.NewGuid(),
				Name = "Type B",
				Status = SavingTypeStatus.InActive.ToString()
			};

			await Context.SavingTypes.AddRangeAsync(savingType1, savingType2);
			await Context.SaveChangesAsync();

			var handler = CreateHandler();
			var query = new GetSavingTypesQuery(SavingTypeStatus.InActive);

			// Act
			var result = await handler.Handle(query, CancellationToken.None);

			// Assert
			Assert.NotNull(result);
			Assert.Single(result);
			Assert.Equal(SavingTypeStatus.InActive.ToString(), result[0].Status);
		}

		[Fact]
		public async Task Handle_ShouldExcludeDeletedTypes()
		{
			// Arrange
			var savingType1 = new SavingType
			{
				Id = Guid.NewGuid(),
				Name = "Type A",
				Status = SavingTypeStatus.Active.ToString()
			};

			var savingType2 = new SavingType
			{
				Id = Guid.NewGuid(),
				Name = "Type B",
				Status = SavingTypeStatus.Active.ToString(),
				DeletedTime = DateTimeOffset.UtcNow
			};

			await Context.SavingTypes.AddRangeAsync(savingType1, savingType2);
			await Context.SaveChangesAsync();

			var handler = CreateHandler();
			var query = new GetSavingTypesQuery();

			// Act
			var result = await handler.Handle(query, CancellationToken.None);

			// Assert
			Assert.NotNull(result);
			Assert.Single(result);
			Assert.Equal("Type A", result[0].Name);
		}

		[Fact]
		public async Task Handle_ShouldReturnOrderedByName()
		{
			// Arrange
			var savingType1 = new SavingType
			{
				Id = Guid.NewGuid(),
				Name = "Zebra",
				Status = SavingTypeStatus.Active.ToString()
			};

			var savingType2 = new SavingType
			{
				Id = Guid.NewGuid(),
				Name = "Alpha",
				Status = SavingTypeStatus.Active.ToString()
			};

			var savingType3 = new SavingType
			{
				Id = Guid.NewGuid(),
				Name = "Beta",
				Status = SavingTypeStatus.Active.ToString()
			};

			await Context.SavingTypes.AddRangeAsync(savingType1, savingType2, savingType3);
			await Context.SaveChangesAsync();

			var handler = CreateHandler();
			var query = new GetSavingTypesQuery();

			// Act
			var result = await handler.Handle(query, CancellationToken.None);

			// Assert
			Assert.NotNull(result);
			Assert.Equal(3, result.Count);
			Assert.Equal("Alpha", result[0].Name);
			Assert.Equal("Beta", result[1].Name);
			Assert.Equal("Zebra", result[2].Name);
		}
	}
}

