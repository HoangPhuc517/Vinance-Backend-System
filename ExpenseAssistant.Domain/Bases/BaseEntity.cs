namespace ExpenseAssistant.Domain.Bases
{
	public abstract class BaseEntity
	{
		private static readonly TimeZoneInfo VietnamTimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");

		protected BaseEntity()
		{
			Id = Guid.NewGuid();
			var vietnamTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, VietnamTimeZone);
			CreatedTime = new DateTimeOffset(vietnamTime, TimeSpan.FromHours(7));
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
				var vietnamTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, VietnamTimeZone);
				DeletedTime = new DateTimeOffset(vietnamTime, TimeSpan.FromHours(7));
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
				var vietnamTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, VietnamTimeZone);
				LastUpdatedTime = new DateTimeOffset(vietnamTime, TimeSpan.FromHours(7));
			}

			LastUpdatedBy = lastModifiedBy;
		}
	}
}
