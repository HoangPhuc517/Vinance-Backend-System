
namespace ExpenseAssistant.Tests.Testing.Builders.Base
{
    public abstract class BaseEntityBuilder<T> where T : BaseEntity
    {
        protected T Entity { get; set; } = null!;

        public BaseEntityBuilder<T> WithId(Guid id)
        {
            Entity.Id = id;
            return this;
        }

        public BaseEntityBuilder<T> WithCreatedBy(string? createdBy)
        {
            Entity.CreatedBy = createdBy;
            return this;
        }

        public BaseEntityBuilder<T> WithCreatedTime(DateTimeOffset createdTime)
        {
            Entity.CreatedTime = createdTime;
            Entity.LastUpdatedTime = createdTime;
            return this;
        }

        public BaseEntityBuilder<T> WithLastUpdatedBy(string? lastUpdatedBy)
        {
            Entity.LastUpdatedBy = lastUpdatedBy;
            return this;
        }

        public BaseEntityBuilder<T> WithLastUpdatedTime(DateTimeOffset lastUpdatedTime)
        {
            Entity.LastUpdatedTime = lastUpdatedTime;
            return this;
        }

        public BaseEntityBuilder<T> WithDeletedBy(string? deletedBy)
        {
            Entity.DeletedBy = deletedBy;
            return this;
        }

        public BaseEntityBuilder<T> WithDeletedTime(DateTimeOffset? deletedTime)
        {
            Entity.DeletedTime = deletedTime;
            return this;
        }

        public BaseEntityBuilder<T> WithIsDeleted(bool isDeleted, string? deletedBy = null)
        {
            Entity.UpdateIsDeleted(isDeleted, deletedBy);
            return this;
        }

        public abstract T Build();
    }
}

