using AutoMapper;
using ExpenseAssistant.Application.Mappers;
using Microsoft.Extensions.DependencyInjection;

namespace ExpenseAssistant.Tests.Base
{
    public abstract class BaseTest : IDisposable
    {
        protected DatabaseContext Context { get; private set; }
        protected IUnitOfWork UnitOfWork { get; private set; }
        protected IMapper Mapper { get; private set; }
        protected ILoggerFactory LoggerFactory { get; private set; }

        protected BaseTest()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(databaseName: $"{GetType().Name}_{Guid.NewGuid()}")
                .Options;

            Context = new DatabaseContext(options);
            UnitOfWork = new UnitOfWork(Context);

            var services = new ServiceCollection();
            services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());
            services.AddLogging(builder =>
                builder.AddConsole().SetMinimumLevel(LogLevel.Warning));

            var serviceProvider = services.BuildServiceProvider();
            Mapper = serviceProvider.GetRequiredService<IMapper>();
            LoggerFactory = serviceProvider.GetRequiredService<ILoggerFactory>();

        }

        protected ILogger<T> CreateLogger<T>() => LoggerFactory.CreateLogger<T>();

        protected async Task SaveAndClearAsync()
        {
            await Context.SaveChangesAsync();
            Context.ChangeTracker.Clear();
        }

        protected async Task ClearDatabaseAsync()
        {
            Context.RemoveRange(Context.Users);
            Context.RemoveRange(Context.Memberships);
            Context.RemoveRange(Context.Subscriptions);
            Context.RemoveRange(Context.Transactions);
            Context.RemoveRange(Context.Budgets);
            Context.RemoveRange(Context.SavingGoals);
            Context.RemoveRange(Context.Events);
            Context.RemoveRange(Context.Debts);
            Context.RemoveRange(Context.PeriodicTransactions);
            await Context.SaveChangesAsync();
            Context.ChangeTracker.Clear();
        }

        public virtual void Dispose()
        {
            Context?.Dispose();
            UnitOfWork?.Dispose();
            LoggerFactory?.Dispose();
        }
    }
}

