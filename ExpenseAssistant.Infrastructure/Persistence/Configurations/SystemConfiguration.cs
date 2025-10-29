

namespace ExpenseAssistant.Infrastructure.Persistence.Configurations
{
	public class SystemConfiguration : IEntityTypeConfiguration<SystemConfig>
	{
		public void Configure(EntityTypeBuilder<SystemConfig> builder)
		{
			builder.ToTable("SystemConfigurations");

			builder.HasKey(s => s.Id);

			builder.Property(s => s.Key)
				.IsRequired()
				.HasMaxLength(100);

			builder.Property(s => s.Value)
				.IsRequired()
				.HasMaxLength(150);

			builder.Property(s => s.ValueType)
				.IsRequired()
				.HasMaxLength(150);

			builder.Property(s => s.Category)
				.IsRequired()
				.HasMaxLength(150);

			builder.Property(s => s.Description)
				.HasMaxLength(300);

			builder.HasIndex(s => s.Key).IsUnique();

		}
	}
}
