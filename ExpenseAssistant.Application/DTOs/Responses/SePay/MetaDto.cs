using System.Text.Json.Serialization;

namespace ExpenseAssistant.Application.DTOs.Responses.SePay
{
    public class MetaDto
    {
        [JsonPropertyName("pagination")]
        public PaginationDto Pagination { get; set; } = new PaginationDto();
    }
}
