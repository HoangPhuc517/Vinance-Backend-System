namespace ExpenseAssistant.Infrastructure.Persistence.Configurations
{
    public class PeriodicTransactionConfiguration : IEntityTypeConfiguration<PeriodicTransaction>
    {
        public void Configure(EntityTypeBuilder<PeriodicTransaction> builder)
        {
            builder.ToTable("PeriodicTransactions");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.Amount)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(t => t.StartDate);

            builder.Property(t => t.TransactionDate);

            builder.Property(t => t.Note)
                .HasMaxLength(255);

            builder.Property(t => t.TypeOfPeriod)
                .HasMaxLength(20);

            builder.Property(t => t.NumberOfPeriods)
                .IsRequired();

            builder.Property(t => t.DayOfWeeks)
                .IsRequired(false);

            builder.Property(t => t.EndDate)
                .IsRequired(false);

            builder.Property(t => t.NumberOfRepetitions)
                .IsRequired(false);

            builder.Property(t => t.CurrentRepetitionCount)
                .IsRequired(true);

            builder.Property(t => t.IsActive)
                .IsRequired();

            builder.HasOne(t => t.User)
                .WithMany(t => t.PeriodicTransactions)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(t => t.CategoryId)
                .IsRequired();

            builder.HasIndex(t => t.UserId);
            builder.HasIndex(t => t.CategoryId);
            builder.HasIndex(t => t.TransactionDate);
        }
    }
}
