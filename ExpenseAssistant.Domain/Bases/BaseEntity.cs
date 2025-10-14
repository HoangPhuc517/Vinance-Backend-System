namespace ExpenseAssistant.Domain.Bases
{
	public abstract class BaseEntity
	{
		protected BaseEntity()
		{
			Id = Guid.NewGuid();
			CreatedTime = DateTimeOffset.UtcNow;
			LastUpdatedTime = CreatedTime;
		}

		public Guid Id { get; set; }
		public string? CreatedBy { get; set; }
		public DateTimeOffset CreatedTime { get; set; }
		public DateTimeOffset LastUpdatedTime { get; set; }
		public string? LastUpdatedBy { get; set; }
		public DateTimeOffset? DeletedTime { get; set; }
		public string? DeletedBy { get; set; }

		public bool IsDeleted => DeletedTime.HasValue;

		public virtual void UpdateIsDeleted(bool isDeleted, string? deletedBy = null)
		{
			if (isDeleted && !IsDeleted)
			{
				DeletedTime = DateTimeOffset.UtcNow;
				DeletedBy = deletedBy;
			}
			else if (!isDeleted && IsDeleted)
			{
				DeletedTime = null;
				DeletedBy = null;
			}
		}

		public virtual void UpdateModifiedProperties(DateTimeOffset? lastModifiedOn, string? lastModifiedBy)
		{
			if (lastModifiedOn.HasValue)
			{
				LastUpdatedTime = lastModifiedOn.Value;
			}
			else
			{
				LastUpdatedTime = DateTimeOffset.UtcNow;
			}

			LastUpdatedBy = lastModifiedBy;
		}
	}
}
