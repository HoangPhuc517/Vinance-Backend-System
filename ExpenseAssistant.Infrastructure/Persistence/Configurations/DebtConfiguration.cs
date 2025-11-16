namespace ExpenseAssistant.Infrastructure.Persistence.Configurations
{
    public class DebtConfiguration : IEntityTypeConfiguration<Debt>
    {
        public void Configure(EntityTypeBuilder<Debt> builder)
        {
            builder.ToTable("Debts");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.Amount)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(t => t.Remain)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(t => t.Owner)
                .HasMaxLength(100);

            builder.Property(t => t.Type)
                .HasMaxLength(20);

            builder.Property(t => t.EstimateDate)
                .IsRequired(false);

            builder.Property(t => t.IsPaid)
                .IsRequired();

            builder.Property(t => t.TransactionId)
                .IsRequired();

            builder.HasOne(t => t.User)
                .WithMany(t => t.Debts)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(t => t.TransactionId);
            builder.HasIndex(t => t.UserId);
            builder.HasIndex(t => t.Type);
            builder.HasIndex(t => t.IsPaid);
            builder.HasIndex(t => t.Owner);
        }
    }
}
