using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using ExpenseAssistant.Domain.ValueObjects;

namespace ExpenseAssistant.Infrastructure.Persistence.Configurations
{
	public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
    {
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            Converters = { new JsonStringEnumConverter() },
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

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

            // Configure FeaturePermissions as JSON with string enum
            builder.Property(s => s.FeaturePermissions)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, JsonOptions),
                    v => JsonSerializer.Deserialize<List<FeaturePermission>>(v, JsonOptions) ?? new List<FeaturePermission>())
                .Metadata.SetValueComparer(new ValueComparer<List<FeaturePermission>>(
                    (c1, c2) => c1!.SequenceEqual(c2!),
                    c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                    c => c.ToList()));

            builder.Property(s => s.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.HasIndex(s => s.Name);
            builder.HasIndex(s => s.IsActive);
            builder.HasIndex(s => s.Price);
        }
    }
}
