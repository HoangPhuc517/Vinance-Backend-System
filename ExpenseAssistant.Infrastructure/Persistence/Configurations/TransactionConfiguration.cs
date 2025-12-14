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

            builder.Property(t => t.TransactionDate)
                .IsRequired();

            builder.Property(t => t.Note)
                .HasMaxLength(255);

            builder.HasOne(t => t.User)
                .WithMany(t => t.Transactions)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);

			builder.HasOne(t => t.Event)
				.WithMany(t => t.Transactions)
				.HasForeignKey(t => t.EventId)
				.OnDelete(DeleteBehavior.SetNull);

			builder.HasOne(sg => sg.SavingGoal)
			   .WithMany(t => t.Transactions)
			   .HasForeignKey(t => t.SavingGoalId)
			   .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(d => d.Debt)
               .WithMany(t => t.Transactions)
               .HasForeignKey(t => t.DebtId)
               .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(t => t.Wallet)
                .WithMany(t => t.Transactions)
                .HasForeignKey(t => t.WalletId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Property(t => t.CategoryId)
                .IsRequired();

            builder.HasIndex(t => t.UserId);
            builder.HasIndex(t => t.CategoryId);
            builder.HasIndex(t => t.TransactionDate);
        }
    }
}
