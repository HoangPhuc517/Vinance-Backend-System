namespace ExpenseAssistant.Infrastructure.Persistence.Configurations
{
	public class ReportTypeConfiguration : IEntityTypeConfiguration<ReportType>
    {
        public void Configure(EntityTypeBuilder<ReportType> builder)
        {
            builder.ToTable("ReportTypes");

            builder.HasKey(rt => rt.Id);

            builder.Property(rt => rt.Name)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(rt => rt.Description)
                .HasMaxLength(500);

            builder.HasIndex(rt => rt.Name);
        }
    }
}
