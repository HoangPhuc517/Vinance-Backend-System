using ExpenseAssistant.Application.Utils.Implements;
using ExpenseAssistant.Application.Utils.Interface;
using ExpenseAssistant.Infrastructure.Serialization;
using ExpenseAssistant.Infrastructure.Services;
using Net.payOS;
using System.Text.Json;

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

			services.AddScoped<IUnitOfWork, UnitOfWork>();
			services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));


			services.AddScoped<IJwtTokenService, JwtTokenService>();
			services.AddScoped<ISMSService, SMSService>();
			services.AddScoped<IEmailService, EmailService>();
			services.AddScoped<IWhisperService, WhisperService>();
			services.AddScoped<IGeminiService, GeminiService>();
			services.AddScoped<IUserContextService, UserContextService>();
			services.AddScoped<IRsaService, RsaService>();
			services.AddScoped<ICategoryUtil, CategoryUtil>();
			services.AddScoped<IOcrService, OcrService>();
            services.AddHttpClient<ISePayService, SePayService>();
			services.AddScoped<ICloudinaryService, CloudinaryService>();
			services.AddScoped<IBalanceUtil, BalanceUtil>();
			services.AddScoped<IConfigSystemUtil, ConfigSystemUtil>();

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
    }
}
