
namespace ExpenseAssistant.Application.Utils.Interface
{
    public interface IFeaturePermissionUtil
    {
        Task<bool> HasFeatureAsync(Guid userId, FeatureType featureType);

        Task<(bool HasPermission, string? ErrorMessage)> CanUseFeatureAsync(Guid userId, FeatureType featureType);

        Task IncrementFeatureUsageAsync(Guid userId, FeatureType featureType);

        Task<MembershipFeatureInfo?> GetUserMembershipInfoAsync(Guid userId);
    }

   
}

