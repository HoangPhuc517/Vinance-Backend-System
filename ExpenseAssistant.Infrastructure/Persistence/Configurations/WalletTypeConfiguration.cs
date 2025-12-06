namespace ExpenseAssistant.Infrastructure.Persistence.Configurations
{
    public class WalletTypeConfiguration : IEntityTypeConfiguration<WalletType>
    {
        public void Configure(EntityTypeBuilder<WalletType> builder)
        {
            builder.ToTable("WalletTypes");

            builder.HasKey(wt => wt.Id);

            builder.Property(wt => wt.Name)
               .IsRequired()
               .HasMaxLength(255);

            builder.Property(wt => wt.Icon)
                .HasMaxLength(500);

            builder.Property(wt => wt.Description)
                .HasMaxLength(500);

            builder.HasIndex(wt => wt.Id);
        }
    }
}
