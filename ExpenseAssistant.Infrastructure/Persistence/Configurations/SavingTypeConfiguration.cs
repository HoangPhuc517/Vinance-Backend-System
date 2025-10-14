namespace ExpenseAssistant.Infrastructure.Persistence.Configurations
{
	public class SavingTypeConfiguration : IEntityTypeConfiguration<SavingType>
    {
        public void Configure(EntityTypeBuilder<SavingType> builder)
        {
            builder.ToTable("SavingTypes");

            builder.HasKey(st => st.Id);

            builder.Property(st => st.Name)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(st => st.Icon)
                .HasMaxLength(500); 

            builder.Property(st => st.Status)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(st => st.Name);
            builder.HasIndex(st => st.Status);
        }
    }
}
