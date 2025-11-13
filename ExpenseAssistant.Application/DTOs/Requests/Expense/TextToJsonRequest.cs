using ExpenseAssistant.Domain.Enums.AI;

namespace ExpenseAssistant.Application.DTOs.Requests.Expense
{
    public class TextToJsonRequest
    {
        [Required(ErrorMessage = "Dữ liệu là bắt buộc")]
        public string Promp { get; set; }
        public Emotion EmotionAI { get; set; } = Emotion.Neutral;
    }
}
