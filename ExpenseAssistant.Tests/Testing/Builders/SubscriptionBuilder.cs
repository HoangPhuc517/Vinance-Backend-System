using ExpenseAssistant.Domain.Enums.Feature;
using ExpenseAssistant.Domain.ValueObjects;

namespace ExpenseAssistant.Tests.Testing.Builders
{
    public class SubscriptionBuilder
    {
        private readonly Subscription _subscription;

        public SubscriptionBuilder()
        {
            _subscription = new Subscription
            {
                Id = Guid.NewGuid(),
                Name = "Test Subscription",
                Price = 0,
                DurationInDays = 30,
                Description = "Test Description",
                Features = new List<string>(),
                IsActive = true,
                CreatedTime = DateTimeOffset.UtcNow,
                LastUpdatedTime = DateTimeOffset.UtcNow
            };
        }

        public SubscriptionBuilder WithId(Guid id)
        {
            _subscription.Id = id;
            return this;
        }

        public SubscriptionBuilder WithName(string name)
        {
            _subscription.Name = name;
            return this;
        }

        public SubscriptionBuilder WithPrice(decimal price)
        {
            _subscription.Price = price;
            return this;
        }

        public SubscriptionBuilder WithDurationInDays(int days)
        {
            _subscription.DurationInDays = days;
            return this;
        }

        public SubscriptionBuilder WithFeatures(List<string> features)
        {
            _subscription.Features = features;
            return this;
        }

        public SubscriptionBuilder WithIsActive(bool isActive)
        {
            _subscription.IsActive = isActive;
            return this;
        }

        public SubscriptionBuilder WithFeaturePermissions(List<FeaturePermission> featurePermissions)
        {
            _subscription.FeaturePermissions = featurePermissions;
            return this;
        }

        public SubscriptionBuilder WithDescription(string description)
        {
            _subscription.Description = description;
            return this;
        }

        public Subscription Build() => _subscription;
    }
}

