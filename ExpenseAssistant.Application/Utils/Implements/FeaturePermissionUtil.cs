namespace ExpenseAssistant.Application.Utils.Implements
{
	public class FeaturePermissionUtil : IFeaturePermissionUtil
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<FeaturePermissionUtil> _logger;

        public FeaturePermissionUtil(
            IUnitOfWork unitOfWork,
            ILogger<FeaturePermissionUtil> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> HasFeatureAsync(Guid userId, FeatureType featureType)
        {
            var (hasPermission, _) = await CanUseFeatureAsync(userId, featureType);
            return hasPermission;
        }

        public async Task<(bool HasPermission, string? ErrorMessage)> CanUseFeatureAsync(Guid userId, FeatureType featureType)
        {
            try
            {
                var membership = await GetActiveMembershipAsync(userId);
                
                if (membership == null)
                {
                    return (false, "Bạn chưa có gói đăng ký nào. Vui lòng đăng ký gói để sử dụng tính năng.");
                }

                if (!membership.IsActive)
                {
                    return (false, "Gói đăng ký của bạn đã hết hạn. Vui lòng gia hạn để tiếp tục sử dụng.");
                }

                var subscription = await _unitOfWork.GetRepository<Subscription>()
                    .Entities
                    .FirstOrDefaultAsync(s => s.Id == membership.SubscriptionId);

                if (subscription == null)
                {
                    return (false, "Không tìm thấy thông tin gói đăng ký.");
                }

                var featurePermission = subscription.FeaturePermissions
                    .FirstOrDefault(fp => fp.FeatureType == featureType);

                if (featurePermission == null || !featurePermission.IsEnabled)
                {
                    if (featureType == FeatureType.BudgetLimit)
                    {
                        featurePermission = subscription.FeaturePermissions
                            .FirstOrDefault(fp => fp.FeatureType == FeatureType.UnlimitedBudget);
                    }
                    else if (featureType == FeatureType.SavingsGoalLimit)
                    {
                        featurePermission = subscription.FeaturePermissions
                            .FirstOrDefault(fp => fp.FeatureType == FeatureType.UnlimitedSavingsGoal);
                    }
                    else if (featureType == FeatureType.OcrExpense)
                    {
                        featurePermission = subscription.FeaturePermissions
                            .FirstOrDefault(fp => fp.FeatureType == FeatureType.UnlimitedOcr);
                    }
                }

                if (featurePermission == null || !featurePermission.IsEnabled)
                {
                    return (false, $"Tính năng này không có trong gói {subscription.Name} của bạn.");
                }

                // Kiểm tra limit nếu có (skip nếu unlimited)
                if (featurePermission.MaxLimit.HasValue)
                {
                    // Xác định feature type thực tế để lấy usage
                    var actualFeatureType = featureType;
                    if (featureType == FeatureType.BudgetLimit && featurePermission.FeatureType == FeatureType.UnlimitedBudget)
                    {
                        actualFeatureType = FeatureType.UnlimitedBudget;
                    }
                    else if (featureType == FeatureType.SavingsGoalLimit && featurePermission.FeatureType == FeatureType.UnlimitedSavingsGoal)
                    {
                        actualFeatureType = FeatureType.UnlimitedSavingsGoal;
                    }
                    else if (featureType == FeatureType.OcrExpense && featurePermission.FeatureType == FeatureType.UnlimitedOcr)
                    {
                        actualFeatureType = FeatureType.UnlimitedOcr;
                    }

                    var currentUsage = await GetCurrentUsageAsync(userId, actualFeatureType, membership);
                    
                    if (currentUsage >= featurePermission.MaxLimit.Value)
                    {
                        return (false, $"Bạn đã sử dụng hết {featurePermission.MaxLimit.Value} lần cho tính năng này. Vui lòng nâng cấp gói để tiếp tục.");
                    }
                }

                return (true, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking feature permission for user {UserId}, feature {FeatureType}", userId, featureType);
                return (false, "Có lỗi xảy ra khi kiểm tra quyền sử dụng tính năng.");
            }
        }

        public async Task IncrementFeatureUsageAsync(Guid userId, FeatureType featureType)
        {
            try
            {
                var membership = await GetActiveMembershipAsync(userId);
                
                if (membership == null)
                {
                    _logger.LogWarning("Cannot increment feature usage: User {UserId} has no active membership", userId);
                    return;
                }
                
                if (featureType == FeatureType.OcrExpense || featureType == FeatureType.UnlimitedOcr)
                {
                    membership.OcrUsageCount++;
                }
                else if (featureType == FeatureType.BudgetLimit || featureType == FeatureType.UnlimitedBudget)
                {
                    membership.BudgetUsageCount++;
                }
                else if (featureType == FeatureType.SavingsGoalLimit || featureType == FeatureType.UnlimitedSavingsGoal)
                {
                    membership.SavingGoalUsageCount++;
                }
                else if (featureType == FeatureType.CategoryLimit)
                {
                    membership.CategoryUsageCount++;
                }

                await _unitOfWork.SaveAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error incrementing feature usage for user {UserId}, feature {FeatureType}", userId, featureType);
            }
        }

        public async Task<MembershipFeatureInfo?> GetUserMembershipInfoAsync(Guid userId)
        {
            try
            {
                var membership = await GetActiveMembershipAsync(userId);

                if (membership == null)
                {
                    return null;
                }

                var subscription = await _unitOfWork.GetRepository<Subscription>()
                    .Entities
                    .FirstOrDefaultAsync(s => s.Id == membership.SubscriptionId);

                if (subscription == null)
                {
                    return null;
                }

                var features = new Dictionary<FeatureType, FeaturePermissionInfo>();

                foreach (var fp in subscription.FeaturePermissions)
                {
                    var currentUsage = 0;
                    if (fp.FeatureType == FeatureType.OcrExpense || fp.FeatureType == FeatureType.UnlimitedOcr)
                    {
                        currentUsage = membership.OcrUsageCount;
                    }
                    else if (fp.FeatureType == FeatureType.BudgetLimit || fp.FeatureType == FeatureType.UnlimitedBudget)
                    {
                        currentUsage = membership.BudgetUsageCount;
                    }
                    else if (fp.FeatureType == FeatureType.SavingsGoalLimit || fp.FeatureType == FeatureType.UnlimitedSavingsGoal)
                    {
                        currentUsage = membership.SavingGoalUsageCount;
                    }
                    else if (fp.FeatureType == FeatureType.CategoryLimit)
                    {
                        currentUsage = membership.CategoryUsageCount;
                    }

                    features[fp.FeatureType] = new FeaturePermissionInfo
                    {
                        IsEnabled = fp.IsEnabled,
                        MaxLimit = fp.MaxLimit,
                        CurrentUsage = currentUsage
                    };
                }

                return new MembershipFeatureInfo
                {
                    MembershipId = membership.Id,
                    SubscriptionId = subscription.Id,
                    SubscriptionName = subscription.Name,
                    EndDate = membership.EndDate,
                    IsActive = membership.IsActive,
                    Features = features
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting membership info for user {UserId}", userId);
                return null;
            }
        }

        private async Task<Membership?> GetActiveMembershipAsync(Guid userId)
        {
            return await _unitOfWork.GetRepository<Membership>()
                .Entities
                .Include(m => m.Subscription)
                .Where(m => m.UserId == userId 
                    && m.IsActive 
                    && !m.DeletedTime.HasValue)
                .FirstOrDefaultAsync();
        }

        private async Task<int> GetCurrentUsageAsync(Guid userId, FeatureType featureType, Membership membership)
        {
            if (featureType == FeatureType.OcrExpense || featureType == FeatureType.UnlimitedOcr)
            {
                return membership.OcrUsageCount;
            }
            else if (featureType == FeatureType.BudgetLimit || featureType == FeatureType.UnlimitedBudget)
            {
                return membership.BudgetUsageCount;
            }
            else if (featureType == FeatureType.SavingsGoalLimit || featureType == FeatureType.UnlimitedSavingsGoal)
            {
                return membership.SavingGoalUsageCount;
            }
            else if (featureType == FeatureType.CategoryLimit)
            {
                return membership.CategoryUsageCount;
            }

            return 0;
        }
    }
}

