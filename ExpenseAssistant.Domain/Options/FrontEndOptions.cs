using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseAssistant.Domain.Options
{
	public class FrontEndOptions
	{
		public const string SectionName = "Frontend";
		public string BaseUrl { get; set; } = string.Empty;
		public string SuccessUrl { get; set; } = string.Empty;
		public string CancelUrl { get; set; } = string.Empty;
	}
}
