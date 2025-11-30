using ExpenseAssistant.Domain.Enums.Feature;

namespace ExpenseAssistant.Domain.ValueObjects
{
    public class FeaturePermission
    {
        public FeatureType FeatureType { get; set; }
        public bool IsEnabled { get; set; }
        public int? MaxLimit { get; set; } 
    }
}

