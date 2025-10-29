namespace ExpenseAssistant.Infrastructure.Persistence.Configurations
{
	public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
	{
		public void Configure(EntityTypeBuilder<Invoice> builder)
		{
			builder.ToTable("Invoices");

			builder.HasKey(m => m.Id);

			builder.Property(m => m.ImageByte)
				.HasColumnType("bytea");

			builder.Property(m => m.Type)
				.IsRequired();
			builder.Property(m => m.AESKey)
				.IsRequired();

			builder.Property(t => t.SizeNumberKb)
				.HasColumnType("decimal(18,2)")
				.IsRequired();

			builder.HasOne(m => m.Transaction)
				.WithOne(t => t.Invoice)
				.HasForeignKey<Invoice>(m => m.TransactionId)
				.OnDelete(DeleteBehavior.Cascade);

			builder.HasIndex(t => t.TransactionId);
		}
	}
}
