
namespace ExpenseAssistant.Infrastructure.Persistence.Configurations
{
	public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(u => u.Id);
            builder.Property(u => u.FullName)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(u => u.AvatarUrl)
                .HasMaxLength(500);

            builder.Property(u => u.FacebookId)
                .HasMaxLength(255);

            builder.Property(u => u.GoogleId)
                .HasMaxLength(255);

            builder.Property(u => u.AvailablePlan)
                .IsRequired()
                .HasDefaultValue(0);

            builder.Property(u => u.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(u => u.CreatedTime)
                .IsRequired();

            builder.Property(u => u.LastUpdatedTime)
                .IsRequired();

            builder.HasIndex(u => u.FullName);
            builder.HasIndex(u => u.FacebookId);
            builder.HasIndex(u => u.GoogleId);
            builder.HasIndex(u => u.IsActive);
            builder.HasIndex(u => u.AvailablePlan);
        }
    }
}
