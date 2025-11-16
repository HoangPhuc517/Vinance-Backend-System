using System.Text.Json;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace ExpenseAssistant.Infrastructure.Persistence.Configurations
{
	public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
    {
        public void Configure(EntityTypeBuilder<Subscription> builder)
        {
            builder.ToTable("Subscriptions");

            builder.HasKey(s => s.Id);

            builder.Property(s => s.Name)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(s => s.Price)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(s => s.DurationInDays)
                .IsRequired();

            builder.Property(s => s.Description)
                .HasMaxLength(500);

            builder.Property(s => s.Features)
                .IsRequired();

            builder.Property(s => s.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.HasIndex(s => s.Name);
            builder.HasIndex(s => s.IsActive);
            builder.HasIndex(s => s.Price);
        }
    }
}
