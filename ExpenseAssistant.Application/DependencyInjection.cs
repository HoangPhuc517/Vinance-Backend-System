
using ExpenseAssistant.Application.Mappers;

namespace ExpenseAssistant.Application
{
	public static class DependencyInjection
	{
		public static IServiceCollection AddApplicationDI(this IServiceCollection services)
		{
			services.AddMediatR(cfg =>
			{
				cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
				cfg.NotificationPublisher = new TaskWhenAllPublisher();
			});

			services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

			return services;
		}
	}
}
