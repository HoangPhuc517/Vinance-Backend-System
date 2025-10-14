using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseAssistant.Application.DTOs.Requests
{
    public class ExpenseRequest
    {
        public Guid? UserId { get; set; } = null;
        public string? Keyword { get; set; } = null;
        public decimal? MinAmount { get; set; } = null;
        public decimal? MaxAmount { get; set; } = null;
        public DateTimeOffset? StartDate { get; set; } = null;
        public DateTimeOffset? EndDate { get; set; } = null;
        public Guid? CategoryId { get; set; } = null;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public bool? orderByDate { get; set; } = null;  
    }
}
