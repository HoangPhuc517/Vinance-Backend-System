namespace ExpenseAssistant.Infrastructure.Persistence.Configurations
{
	public class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
    {
        public void Configure(EntityTypeBuilder<UserProfile> builder)
        {
            builder.ToTable("UserProfiles");

            builder.HasKey(up => up.Id);

            builder.Property(up => up.DOB)
                .IsRequired();

            builder.Property(up => up.Gender)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(up => up.Salary)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(up => up.Location)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(up => up.Job)
                .IsRequired()
                .HasMaxLength(255);

            builder.HasOne(up => up.User)
                .WithOne(u => u.Profile)
				.HasForeignKey<UserProfile>(sp => sp.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(up => up.UserId)
                .IsUnique();
        }
    }
}
