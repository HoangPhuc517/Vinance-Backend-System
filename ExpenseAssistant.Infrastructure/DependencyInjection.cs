
using ExpenseAssistant.Infrastructure.Services;

namespace ExpenseAssistant.Infrastructure
{
	public static class DependencyInjection
	{
		public static IServiceCollection AddInfrastructureDI(this IServiceCollection services)
		{
			services.AddHttpContextAccessor();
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
			services.AddScoped<ICategoryLookupService, CategoryLookupService>();


			return services;
		}
	}
}
