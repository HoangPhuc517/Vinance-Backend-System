namespace ExpenseAssistant.Infrastructure.Persistence.Configurations
{
	public class CurrencyConfiguration : IEntityTypeConfiguration<Currency>
	{
		public void Configure(EntityTypeBuilder<Currency> builder)
		{
			
			builder.ToTable("Currencies");

			builder.HasKey(c => c.Id);

			builder.Property(c => c.Name)
			   .IsRequired()
			   .HasMaxLength(100);

			builder.Property(c => c.ExchangeRate)
				.IsRequired()
				.HasPrecision(18, 6);

			builder.Property(c => c.IsActive)
				.IsRequired()
				.HasDefaultValue(true);

			builder.HasIndex(c => c.Name).IsUnique();
		}
	}
}
