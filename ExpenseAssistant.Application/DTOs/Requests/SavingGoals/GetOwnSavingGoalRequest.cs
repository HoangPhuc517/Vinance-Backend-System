using ExpenseAssistant.Domain.Enums.SavingGoal;

namespace ExpenseAssistant.Application.DTOs.Requests.SavingGoals
{
    public class GetOwnSavingGoalRequest : BaseGetListRequest
    {
        public TimeType? TimeType { get; set; }
        public SavingGoalStatus? Status { get; set; }
    }
}
