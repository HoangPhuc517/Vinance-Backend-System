using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseAssistant.Domain.Options
{
	public class JwtOptions
	{
		public const string SectionName = "JWT";
		public string ValidIssuer { get; set; } = null!;
		public string ValidAudience { get; set; } = null!;
		public string Secret { get; set; } = null!;
		public int AccessTokenExpirationMinutes { get; set; }
		public int RefreshTokenExpirationDays { get; set; }
		public int RememberMeRefreshTokenExpirationDays { get; set; }
	}
}
