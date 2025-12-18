

namespace ExpenseAssistant.Infrastructure.Persistence.Configurations
{
	public class SystemConfiguration : IEntityTypeConfiguration<SystemConfig>
	{
		public void Configure(EntityTypeBuilder<SystemConfig> builder)
		{
			builder.ToTable("SystemConfigurations");

			builder.HasKey(s => s.Id);

			builder.Property(s => s.Key)
				.IsRequired();

			builder.Property(s => s.Value)
				.IsRequired();

			builder.Property(s => s.ValueType)
				.IsRequired();

			builder.Property(s => s.Category)
				.IsRequired();

			builder.Property(s => s.Description);

			builder.HasIndex(s => s.Key).IsUnique();

		}
	}
}
