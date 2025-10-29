namespace ExpenseAssistant.Infrastructure.Persistence.Configurations
{
	public class BudgetConfiguration : IEntityTypeConfiguration<Budget>
	{
		public void Configure(EntityTypeBuilder<Budget> builder)
		{
			builder.ToTable("Budgets");

			builder.HasKey(b => b.Id);

			builder.Property(b => b.Amount)
				.HasColumnType("decimal(18,2)")
				.IsRequired();

			builder.Property(b => b.AmountUsed)
				.HasColumnType("decimal(18,2)")
				.IsRequired();

			builder.Property(b => b.StartDate)
				.IsRequired();

			builder.Property(b => b.EndDate)
				.IsRequired();

			builder.Property(b => b.Note)
				.HasMaxLength(500); 
			
			builder.Property(b => b.Status)
                .HasMaxLength(20)
                .IsRequired();

            builder.HasOne(b => b.User)
				.WithMany(u => u.Budgets)
				.HasForeignKey(b => b.UserId)
				.OnDelete(DeleteBehavior.Cascade);

			builder.Property(b => b.CategoryId)
				.IsRequired();


			builder.HasIndex(b => b.UserId);
			builder.HasIndex(b => b.CategoryId);
			builder.HasIndex(b => b.StartDate);
			builder.HasIndex(b => b.EndDate);
		}
	}
}
