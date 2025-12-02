namespace ExpenseAssistant.Tests.Testing.Builders
{
	public class MembershipBuilder
    {
        private readonly Membership _membership;

        public MembershipBuilder()
        {
            var now = DateTimeOffset.UtcNow;
            _membership = new Membership
            {
                Id = Guid.NewGuid(),
                StartDate = now,
                EndDate = now.AddDays(30),
                IsAutoRenew = false,
                Source = "Test",
                CreatedTime = now,
                LastUpdatedTime = now
            };
        }

        public MembershipBuilder WithId(Guid id)
        {
            _membership.Id = id;
            return this;
        }

        public MembershipBuilder WithUserId(Guid userId)
        {
            _membership.UserId = userId;
            return this;
        }

        public MembershipBuilder WithSubscriptionId(Guid subscriptionId)
        {
            _membership.SubscriptionId = subscriptionId;
            return this;
        }

        public MembershipBuilder WithSubscription(Subscription subscription)
        {
            _membership.SubscriptionId = subscription.Id;
            _membership.Subscription = subscription;
            return this;
        }

        public MembershipBuilder WithUser(User user)
        {
            _membership.UserId = user.Id;
            _membership.User = user;
            return this;
        }

        public MembershipBuilder WithStartDate(DateTimeOffset? startDate)
        {
            _membership.StartDate = startDate;
            return this;
        }

        public MembershipBuilder WithEndDate(DateTimeOffset? endDate)
        {
            _membership.EndDate = endDate;
            return this;
        }

        public MembershipBuilder WithSource(string source)
        {
            _membership.Source = source;
            return this;
        }

        public MembershipBuilder WithIsAutoRenew(bool isAutoRenew)
        {
            _membership.IsAutoRenew = isAutoRenew;
            return this;
        }

        public MembershipBuilder WithCreatedTime(DateTimeOffset createdTime)
        {
            _membership.CreatedTime = createdTime;
            _membership.LastUpdatedTime = createdTime;
            return this;
        }

        public MembershipBuilder WithIsActive(bool isActive)
        {
            _membership.IsActive = isActive;
            return this;
        }

        public MembershipBuilder WithOcrUsageCount(int count)
        {
            _membership.OcrUsageCount = count;
            return this;
        }

        public MembershipBuilder WithBudgetUsageCount(int count)
        {
            _membership.BudgetUsageCount = count;
            return this;
        }

        public MembershipBuilder WithSavingGoalUsageCount(int count)
        {
            _membership.SavingGoalUsageCount = count;
            return this;
        }

        public MembershipBuilder WithCategoryUsageCount(int count)
        {
            _membership.CategoryUsageCount = count;
            return this;
        }

        public Membership Build() => _membership;
    }
}

