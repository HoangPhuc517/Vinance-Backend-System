
namespace ExpenseAssistant.Tests.Testing.Builders
{
    public class AdvertiseBuilder : BaseEntityBuilder<Advertise>
	{
		public AdvertiseBuilder()
		{
			var now = DateTimeOffset.UtcNow;
			Entity = new Advertise
			{
				Title = "Test Advertise",
				Description = "Test Description",
				ImageUrl = "https://example.com/image.jpg",
				RedirectUrl = "https://example.com",
				StartDate = now,
				EndDate = now.AddDays(30),
				Status = AdvertiseStatus.Active.ToString(),
				ClickCount = 0
			};
		}

		public AdvertiseBuilder WithTitle(string title)
		{
			Entity.Title = title;
			return this;
		}

		public AdvertiseBuilder WithDescription(string description)
		{
			Entity.Description = description;
			return this;
		}

		public AdvertiseBuilder WithImageUrl(string imageUrl)
		{
			Entity.ImageUrl = imageUrl;
			return this;
		}

		public AdvertiseBuilder WithRedirectUrl(string redirectUrl)
		{
			Entity.RedirectUrl = redirectUrl;
			return this;
		}

		public AdvertiseBuilder WithStartDate(DateTimeOffset startDate)
		{
			Entity.StartDate = startDate;
			return this;
		}

		public AdvertiseBuilder WithEndDate(DateTimeOffset endDate)
		{
			Entity.EndDate = endDate;
			return this;
		}

		public AdvertiseBuilder WithStatus(string status)
		{
			Entity.Status = status;
			return this;
		}

		public AdvertiseBuilder WithClickCount(int clickCount)
		{
			Entity.ClickCount = clickCount;
			return this;
		}

		public override Advertise Build() => Entity;
	}
}

