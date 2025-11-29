namespace ExpenseAssistant.Infrastructure.Persistence.Configurations
{
	public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.ToTable("Memberships");

            builder.HasKey(m => m.Id);

            builder.Property(m => m.StartDate)
                .IsRequired();

            builder.Property(m => m.EndDate)
                .IsRequired();

            builder.Property(m => m.IsAutoRenew)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(m => m.Source)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(m => m.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.HasOne(m => m.User)
                .WithMany(m => m.Memberships)
                .HasForeignKey(m => m.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(m => m.Subscription)
                .WithMany(m => m.Memberships)
                .HasForeignKey(m => m.SubscriptionId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(m => m.UserId);
            builder.HasIndex(m => m.SubscriptionId);
            builder.HasIndex(m => m.StartDate);
            builder.HasIndex(m => m.EndDate);
            builder.HasIndex(m => m.Source);
        }
    }
}
