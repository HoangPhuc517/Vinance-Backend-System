using ExpenseAssistant.Domain.Bases;
using System.Text.Json.Nodes;

namespace ExpenseAssistant.Domain.Entities
{
    public class Blog : BaseEntity
    {
        public string Title { get; set; } = null!;
        public JsonObject ContentJson { get; set; } = null!;
        public string ContentHtml { get; set; } = null!;
        public bool IsPublished { get; set; } = false;
        public string ThumbnailUrl { get; set; } = null!;

        public Guid CategoryId { get; set;  }

        public DefaultCategory Category { get; set; } = null!;
    }
}
