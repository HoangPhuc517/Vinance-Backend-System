using ExpenseAssistant.Domain.Enums.Feature;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ExpenseAssistant.Presentation.Attributes
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class RequireFeatureAttribute : AuthorizeAttribute, IAsyncAuthorizationFilter
    {
        private readonly FeatureType _featureType;

        public RequireFeatureAttribute(FeatureType featureType)
        {
            _featureType = featureType;
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            var featurePermissionUtil = context.HttpContext.RequestServices
                .GetRequiredService<IFeaturePermissionUtil>();

            var userContextService = context.HttpContext.RequestServices
                .GetRequiredService<IUserContextService>();

            var userId = userContextService.GetUserId();

            var (hasPermission, errorMessage) = await featurePermissionUtil.CanUseFeatureAsync(userId.Value, _featureType);

            if (!hasPermission)
            {
                context.Result = new ForbidObjectResult(new 
                { 
                    code = StatusCodes.Status403Forbidden, 
                    message = errorMessage ?? ErrorMessages.ErrorMessageNoPermission 
                });
            }
        }
    }

    public class ForbidObjectResult : ObjectResult
    {
        public ForbidObjectResult(object value) : base(value)
        {
            StatusCode = StatusCodes.Status403Forbidden;
        }
    }
}

