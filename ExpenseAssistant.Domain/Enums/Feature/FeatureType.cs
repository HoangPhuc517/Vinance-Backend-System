namespace ExpenseAssistant.Domain.Enums.Feature
{
    /// <summary>
    /// Các loại tính năng trong hệ thống
    /// </summary>
    public enum FeatureType
    {
        // Tính năng cơ bản - miễn phí
        ManualExpenseTracking,
        BasicAnalysis,
        CsvImportExport,
        MultiCurrency,
        BlogAccess,
        LightTheme,

        // Tính năng Premium
        OcrExpense,
        VoiceInput,
        ChatInput,
        BudgetLimit,
        SavingsGoalLimit,
        CategoryLimit,
        PushNotifications,
        BudgetAlerts,
        BasicForecast,
        DarkTheme,

        // Tính năng Pro
        UnlimitedOcr,
        PersonalizedAdvice,
        UnlimitedBudget,
        UnlimitedSavingsGoal,
    }
}

