using Microsoft.Extensions.Logging;

namespace ExpenseAssistant.Application.Commands.Account
{
	public class ResendEmailConfirmationCommand : IRequest<bool>
	{
		public string Email { get; set; } = string.Empty;
	}

	public class ResendEmailConfirmationCommandHandler : IRequestHandler<ResendEmailConfirmationCommand, bool>
	{
		private readonly UserManager<User> _userManager;
		private readonly IEmailService _emailService;
		private readonly ILogger<ResendEmailConfirmationCommandHandler> _logger;

		public ResendEmailConfirmationCommandHandler(
			UserManager<User> userManager,
			IEmailService emailService,
			ILogger<ResendEmailConfirmationCommandHandler> logger)
		{
			_userManager = userManager;
			_emailService = emailService;
			_logger = logger;
		}

		public async Task<bool> Handle(ResendEmailConfirmationCommand request, CancellationToken cancellationToken)
		{
			return false;
		}
	}
}
