using Coravel;
using ExpenseAssistant.Application.Background;
using ExpenseAssistant.Application.Utils.Implements;
using ExpenseAssistant.Infrastructure.Background;
using ExpenseAssistant.Infrastructure.Background.Jobs;
using ExpenseAssistant.Infrastructure.Providers;
using ExpenseAssistant.Infrastructure.Serialization;
using ExpenseAssistant.Infrastructure.Services;
using Hangfire;
using Hangfire.PostgreSql;
using Net.payOS;

namespace ExpenseAssistant.Infrastructure
{
	public static class DependencyInjection
	{
		public static IServiceCollection AddInfrastructureDI(this IServiceCollection services)
		{
			services.AddHttpContextAccessor();
			services.AddMemoryCache();
			services.AddDbContext<DatabaseContext>((provider, options) =>
			{
				options.UseNpgsql(provider.GetRequiredService<IOptionsSnapshot<ConnectionStringOptions>>().Value.DefaultConnection);
			});

            services.AddHangfire((provider, config) =>
            {
                var conn = provider
                    .GetRequiredService<IOptions<ConnectionStringOptions>>()
                    .Value
                    .DefaultConnection;

                config
                    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                    .UseSimpleAssemblyNameTypeSerializer()
                    .UseRecommendedSerializerSettings()
                    .UsePostgreSqlStorage(
                        options =>
                        {
                            options.UseNpgsqlConnection(conn);
                        },
                        new PostgreSqlStorageOptions
                        {
                            SchemaName = "hangfire",
                            QueuePollInterval = TimeSpan.FromSeconds(15),
                            InvisibilityTimeout = TimeSpan.FromMinutes(5)
                        });
            });

            services.AddScoped<IUnitOfWork, UnitOfWork>();
			services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));


			services.AddScoped<IJwtTokenService, JwtTokenService>();
			services.AddScoped<ISMSService, SMSService>();
			services.AddScoped<IEmailService, EmailService>();
			services.AddScoped<IWhisperService, WhisperService>();
			services.AddScoped<IGeminiService, GeminiService>();
			services.AddScoped<IUserContextService, UserContextService>();
			services.AddScoped<IFeaturePermissionUtil, FeaturePermissionUtil>();
			services.AddScoped<IRsaService, RsaService>();
			services.AddScoped<ICategoryUtil, CategoryUtil>();
			services.AddScoped<IOcrService, OcrService>();
            services.AddHttpClient<ISePayService, SePayService>();
			services.AddScoped<ICloudinaryService, CloudinaryService>();
			services.AddScoped<IBalanceUtil, BalanceUtil>();
			services.AddScoped<IConfigSystemUtil, ConfigSystemUtil>();
			services.AddScoped<IBudgetUtil, BudgetUtil>();
			services.AddScoped<IAdvertiseUtil, AdvertiseUtil>();
			services.AddScoped<IEventUtil, EventUtil>();
			services.AddScoped<IPeriodicTransationUtil, PeriodicTransationUtil>();
			services.AddScoped<IUserUtil, UserUtil>();
			services.AddScoped<ITransactionHeuristicUtil, TransactionHeuristicUtil>();
            services.AddSingleton<IBackgroundTaskQueue, BackgroundTaskQueue>();
            services.AddHttpClient<IFirebaseService, FirebaseService>();
			services.AddScoped<IEventPublisher, EventPublisher>();
            services.AddScoped<IEstimateCalculatorUltil, EstimateCalculatorUltil>();
			services.AddScoped<ISavingGoalUtil, SavingGoalUtil>();
			services.AddScoped<IMembershipUtil, MembershipUtil>();
			services.AddScoped<IDebtUtil, DebtUtil>();
			services.AddHttpClient<IGmailScannerService, GmailScannerService>();
            services.AddHostedService<BackgroundWorker>();
            services.AddSingleton<TimeProvider, ConfigurableTimeProvider>();
			services.AddScoped<IForecastService, ForecastService>();
            services.AddTransient<TransactionBackgroundJob>();
			services.AddTransient<UpdateTransBackgroundJob>();

            services.AddSingleton(sp =>
			{
				var settings = sp.GetRequiredService<IOptions<PayOSOptions>>().Value;
				if (string.IsNullOrEmpty(settings.ClientId) ||
					string.IsNullOrEmpty(settings.ApiKey) ||
					string.IsNullOrEmpty(settings.ChecksumKey))
				{
					throw new InvalidOperationException("PayOS configuration is missing or incomplete");
				}
				return new PayOS(settings.ClientId, settings.ApiKey, settings.ChecksumKey);
			});

			services.AddScoped<IPayOSService, PayOSService>();

			services.AddHttpClient<IMomoService, MomoService>();

			services.AddJsonSerializerOptions();

			services.AddCoravelScheduler();

			return services;
		}

        public static void AddJsonSerializerOptions(this IServiceCollection services)
        {
            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters =
                {
                    new DateTimeOffsetJsonConverter()
                }
            };

            services.AddSingleton(jsonOptions);
        }

		public static void AddCoravelScheduler(this IServiceCollection services)
        {
            services.AddScheduler();
            services.AddTransient<CheckBudgetTimeJob>();
            services.AddTransient<CheckAdvertiseTimeJob>();
            services.AddTransient<CheckEventTimeJob>();
            services.AddTransient<CheckPeriodicTransactionJob>();
            services.AddTransient<CheckUserLastAccessTimeJob>();
			services.AddTransient<CheckMembershipTimeJob>();
			services.AddTransient<CheckSavingGoalTimeJob>();
			services.AddTransient<CheckDebtTimeJob>();
        }
    }
}
