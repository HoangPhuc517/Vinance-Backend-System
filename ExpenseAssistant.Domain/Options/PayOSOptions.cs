using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseAssistant.Domain.Options
{
	public class PayOSOptions
	{
		public const string SectionName = "PayOS";
		public string ClientId { get; set; }
		public string ApiKey { get; set; }
		public string ChecksumKey { get; set; }
		public string BaseUrl { get; set; }
	}
}
