using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseAssistant.Domain.Options
{
	internal class CloudinaryOptions
	{
		public string CloudName { get; set; }
		public string ApiKey { get; set; }
		public string ApiSecret { get; set; }

		public const string SectionName = "CloudinarySettings";
	}
}
