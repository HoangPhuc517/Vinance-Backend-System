using ExpenseAssistant.Application.Utils.Interface;
using ExpenseAssistant.Domain.Enums.Account;

namespace ExpenseAssistant.Presentation.MiddleWares
{
    public class MaintenanceMiddleware
    {
        private readonly RequestDelegate _next;

        public MaintenanceMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IConfigSystemUtil configService, IUserContextService userContext)
        {
            var path = context.Request.Path.Value?.ToLower();

            // ====== BYPASS những API không cần kiểm tra ======
            var bypassPaths = new[]
            {
                "/api/auth/login"
            };

            // Nếu API nằm trong danh sách bypass → cho đi qua luôn
            if (bypassPaths.Any(p => path!.StartsWith(p)))
            {
                await _next(context);
                return;
            }

            // ====== KIỂM TRA BẢO TRÌ ======
            var isMaintenance = await configService.GetAsync<bool>("SystemMaintenanceMode", false);

            if (isMaintenance)
            {
                var roles = userContext.GetRoles();
                var isAdmin = roles.Contains(RoleEnum.Admin.ToString());

                if (!isAdmin)
                {
                    context.Response.StatusCode = 503;
                    context.Response.ContentType = "application/json";

                    var result = new
                    {
                        success = false,
                        message = "Hệ thống đang bảo trì."
                    };

                    await context.Response.WriteAsync(
                        System.Text.Json.JsonSerializer.Serialize(result)
                    );

                    return;
                }

            }

            await _next(context);
        }
    }
}
