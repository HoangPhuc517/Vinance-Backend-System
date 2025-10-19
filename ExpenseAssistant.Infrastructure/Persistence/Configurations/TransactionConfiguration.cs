namespace ExpenseAssistant.Infrastructure.Persistence.Configurations
{
	public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.ToTable("Transactions");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.Amount)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(t => t.TransactionDate);

            builder.Property(t => t.Note)
                .HasMaxLength(255);

            builder.Property(t => t.Invoice)
                .HasColumnType("bytea"); 

            builder.Property(t => t.IsEvent)
                .IsRequired()
                .HasDefaultValue(false);

            builder.HasOne(t => t.User)
                .WithMany(t => t.Transactions)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Property(t => t.CategoryId);

            builder.HasOne(t => t.SavingGoal)
                .WithMany(sg => sg.Transactions)
                .HasForeignKey(t => t.SavingGoalId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(t => t.UserId);
            builder.HasIndex(t => t.CategoryId);
            builder.HasIndex(t => t.SavingGoalId);
            builder.HasIndex(t => t.TransactionDate);
            builder.HasIndex(t => t.IsEvent);
        }
    }
}
