namespace ExpenseAssistant.Infrastructure.Persistence.Configurations
{
    public class BankConfiguration : IEntityTypeConfiguration<Bank>
    {
        public void Configure(EntityTypeBuilder<Bank> builder)
        {
            builder.ToTable("Banks");

            builder.HasKey(b => b.Id);

            builder.Property(b => b.Icon)
                .HasMaxLength(512);

            builder.Property(b => b.Logo)
                .HasMaxLength(512);

            builder.Property(b => b.BankName)
                .HasMaxLength(128)
                .IsRequired();

            builder.Property(b => b.FullBankName)
                .HasMaxLength(256)
                .IsRequired();

            builder.Property(b => b.BankNumber)
                .HasMaxLength(64)
                .IsRequired();

            builder.Property(b => b.HolderName)
                .HasMaxLength(128)
                .IsRequired();

            builder.Property(b => b.Accumulated)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(b => b.SubNumber)
                .HasMaxLength(64);

            builder.Property(b => b.AccessToken)
                .HasMaxLength(2048)
                .IsRequired();

            builder.Property(b => b.RefreshToken)
                .HasMaxLength(2048)
                .IsRequired();

            builder.HasOne(b => b.User)
                .WithMany(u => u.Banks)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(b => b.UserId);
            builder.HasIndex(b => b.BankNumber).IsUnique(false);
            builder.HasIndex(b => b.SubNumber);
        }
    }
}

