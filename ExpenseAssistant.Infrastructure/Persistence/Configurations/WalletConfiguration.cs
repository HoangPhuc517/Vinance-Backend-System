namespace ExpenseAssistant.Infrastructure.Persistence.Configurations
{
    public class WalletConfiguration : IEntityTypeConfiguration<Wallet>
    {
        public void Configure(EntityTypeBuilder<Wallet> builder)
        {
            builder.ToTable("Wallets");

            builder.HasKey(e => e.Id);

            builder.Property(b => b.Name)
                .IsRequired();

            builder.Property(b => b.Balance)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.HasOne(e => e.WalletType)
                .WithMany(e => e.Wallets)
                .HasForeignKey(e => e.WalletTypeId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.User)
                .WithMany(e => e.Wallets)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.Bank)
                .WithOne(e => e.Wallet)
                .HasForeignKey<Wallet>(w => w.BankId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(e => e.UserId);
            builder.HasIndex(e => e.WalletTypeId);
        }
    }
}
