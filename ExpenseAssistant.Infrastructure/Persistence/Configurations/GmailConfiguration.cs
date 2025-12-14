
namespace ExpenseAssistant.Infrastructure.Persistence.Configurations
{
	public class GmailConfiguration : IEntityTypeConfiguration<Gmail>
	{
		public void Configure(EntityTypeBuilder<Gmail> builder)
		{
			builder.ToTable("Gmails");
			builder.HasKey(e => e.Id);

			builder.Property(e => e.Address)
				.IsRequired()
				.HasMaxLength(255);

				builder.Property(e => e.LastHistoryId)
				.HasMaxLength(50);

			builder.Property(e => e.FullName)
				.HasMaxLength(255);

			builder.Property(e => e.AvatarUrl)
				.HasMaxLength(500);

			builder.Property(e => e.AccessToken)
				.IsRequired();

			builder.Property(e => e.RefreshToken)
				.IsRequired();

			builder.HasIndex(e => new { e.UserId, e.Address }).IsUnique();

			builder.HasOne(e => e.User)
				.WithMany(u => u.Gmails)
				.HasForeignKey(e => e.UserId)
				.OnDelete(DeleteBehavior.Cascade);

			builder.HasIndex(b => b.UserId);
		}
	}
}
