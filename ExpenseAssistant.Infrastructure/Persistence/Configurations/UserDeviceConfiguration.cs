namespace ExpenseAssistant.Infrastructure.Persistence.Configurations
{
    public class UserDeviceConfiguration : IEntityTypeConfiguration<UserDevice>
    {
        public void Configure(EntityTypeBuilder<UserDevice> builder)
        {
            builder.ToTable("UserDevices");

            builder.HasKey(u => u.Id);
            builder.Property(u => u.DeviceToken)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(u => u.DeviceType)
                .HasMaxLength(50);

            builder.Property(u => u.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(u => u.CreatedTime)
                .IsRequired();

            builder.Property(u => u.LastUpdatedTime)
                .IsRequired();

            builder.HasIndex(u => u.DeviceToken);
            builder.HasIndex(u => u.IsActive);

            builder.HasOne(b => b.User)
                .WithMany(u => u.UserDevices)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(b => b.UserId);
        }
    }
}
