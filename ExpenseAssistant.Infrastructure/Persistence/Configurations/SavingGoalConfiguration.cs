namespace ExpenseAssistant.Infrastructure.Persistence.Configurations
{
	public class SavingGoalConfiguration : IEntityTypeConfiguration<SavingGoal>
    {
        public void Configure(EntityTypeBuilder<SavingGoal> builder)
        {
            builder.ToTable("SavingGoals");

            builder.HasKey(sg => sg.Id);

            builder.Property(sg => sg.TargetAmount)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(sg => sg.AmountAvailable)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(sg => sg.Note)
                .HasMaxLength(500);

            builder.Property(sg => sg.StartDate)
                .IsRequired();

            builder.Property(sg => sg.EndDate)
                .IsRequired();

            builder.Property(sg => sg.Status)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasOne(sg => sg.User)
                .WithMany(sg => sg.SavingGoals)
                .HasForeignKey(sg => sg.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(sg => sg.SavingType)
                .WithMany(sg => sg.SavingGoals)
                .HasForeignKey(sg => sg.SavingTypeId)
                .OnDelete(DeleteBehavior.SetNull);

            // Relationship with Transactions (one-to-many)
            builder.HasMany(sg => sg.Transactions)
                .WithOne(t => t.SavingGoal)
                .HasForeignKey(t => t.SavingGoalId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(sg => sg.UserId);
            builder.HasIndex(sg => sg.SavingTypeId);
            builder.HasIndex(sg => sg.Status);
            builder.HasIndex(sg => sg.StartDate);
            builder.HasIndex(sg => sg.EndDate);
        }
    }
}
