using ExpenseAssistant.Application.Utils.Interface;

namespace ExpenseAssistant.Presentation.MiddleWares
{
    public class MaintenanceMiddleware
    {
        private readonly RequestDelegate _next;

        public MaintenanceMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IConfigSystemUtil configService)
        {
            var isMaintenance = await configService.GetAsync<bool>("SystemMaintenanceMode", false);

            if (isMaintenance && !context.Request.Path.StartsWithSegments("/api/admin"))
            {
                context.Response.StatusCode = (int)HttpStatusCode.ServiceUnavailable;
                await context.Response.WriteAsync("Hệ thống đang bảo trì. Vui lòng quay lại sau.");
                return;
            }

            await _next(context);
        }
    }

}
