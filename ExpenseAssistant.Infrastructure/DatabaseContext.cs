using ExpenseAssistant.Infrastructure.Persistence.Configurations;

namespace ExpenseAssistant.Infrastructure
{
	public class DatabaseContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options) { }

        #region Entities
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<UserDevice> UserDevices { get; set; }
        public virtual DbSet<UserProfile> UserProfiles { get; set; }
        public virtual DbSet<Subscription> Subscriptions { get; set; }
        public virtual DbSet<Membership> Memberships { get; set; }
        public virtual DbSet<DefaultCategory> DefaultCategories { get; set; }
        public virtual DbSet<PersonalCategory> PersonalCategories { get; set; }
        public virtual DbSet<Budget> Budgets { get; set; }
        public virtual DbSet<Transaction> Transactions { get; set; }
        public virtual DbSet<SavingType> SavingTypes { get; set; }
        public virtual DbSet<SavingGoal> SavingGoals { get; set; }
        public virtual DbSet<Event> Events { get; set; }
        public virtual DbSet<ReportType> ReportTypes { get; set; }
		public virtual DbSet<Report> Reports { get; set; }
		public virtual DbSet<Advertise> Advertises { get; set; }
        public virtual DbSet<Blog> Blogs { get; set; }
        public virtual DbSet<Invoice> Invoices { get; set; }
        public virtual DbSet<SystemConfig> SystemConfigs { get; set; }
        public virtual DbSet<Debt> Debts { get; set; }
        public virtual DbSet<PeriodicTransaction> PeriodicTransactions { get; set; }
        public virtual DbSet<Bank> Banks { get; set; }
        public virtual DbSet<Wallet> Wallets { get; set; }
        public virtual DbSet<WalletType> WalletTypes { get; set; }
        public virtual DbSet<EventMember> EventMembers { get; set; }
        public virtual DbSet<Gmail> Gmails{ get; set; }
        public virtual DbSet<GmailMessage> GmailMessages { get; set; }

        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            #region Remove the AspNet prefix
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                var tableName = entityType.GetTableName();
                if (tableName.StartsWith("AspNet"))
                {
                    entityType.SetTableName(tableName.Substring(6));
                }
            }
			#endregion

			#region Apply Entity Configurations
			modelBuilder.ApplyConfiguration(new UserConfiguration());
            modelBuilder.ApplyConfiguration(new UserDeviceConfiguration());
            modelBuilder.ApplyConfiguration(new BudgetConfiguration());
			modelBuilder.ApplyConfiguration(new TransactionConfiguration());
			modelBuilder.ApplyConfiguration(new EventConfiguration());
			modelBuilder.ApplyConfiguration(new MembershipConfiguration());
			modelBuilder.ApplyConfiguration(new PersonalCategoryConfiguration());
			modelBuilder.ApplyConfiguration(new ReportConfiguration());
			modelBuilder.ApplyConfiguration(new ReportTypeConfiguration());
			modelBuilder.ApplyConfiguration(new SavingGoalConfiguration());
			modelBuilder.ApplyConfiguration(new SavingTypeConfiguration());
			modelBuilder.ApplyConfiguration(new SubscriptionConfiguration());
			modelBuilder.ApplyConfiguration(new UserProfileConfiguration());
			modelBuilder.ApplyConfiguration(new DefaultCategoryConfiguration());
			modelBuilder.ApplyConfiguration(new AdvertiseConfiguration());
			modelBuilder.ApplyConfiguration(new BlogConfiguration());
			modelBuilder.ApplyConfiguration(new InvoiceConfiguration());
			modelBuilder.ApplyConfiguration(new SystemConfiguration());
			modelBuilder.ApplyConfiguration(new DebtConfiguration());
			modelBuilder.ApplyConfiguration(new PeriodicTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new BankConfiguration());
            modelBuilder.ApplyConfiguration(new WalletConfiguration());
            modelBuilder.ApplyConfiguration(new WalletTypeConfiguration());
            modelBuilder.ApplyConfiguration(new EventMemberConfiguration());
            modelBuilder.ApplyConfiguration(new GmailConfiguration());
            modelBuilder.ApplyConfiguration(new GmailMessageConfiguration());
			#endregion
		}
	}
}