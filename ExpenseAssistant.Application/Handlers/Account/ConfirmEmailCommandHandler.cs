using ExpenseAssistant.Domain.Bases;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace ExpenseAssistant.Application.Handlers.Account
{
	public class ConfirmEmailCommandHandler : IRequestHandler<ConfirmEmailCommand, string>
	{
		private readonly UserManager<User> _userManager;
		private readonly ILogger<ConfirmEmailCommandHandler> _logger;

		public ConfirmEmailCommandHandler(UserManager<User> userManager, ILogger<ConfirmEmailCommandHandler> logger)
		{
			_userManager = userManager;
			_logger = logger;
		}

		public async Task<string> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
		{
			if (string.IsNullOrWhiteSpace(request.ConfirmEmailRequest.email))
			{
				throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidEmail);
			}

			var user = await _userManager.FindByEmailAsync(request.ConfirmEmailRequest.email);
			if (user == null)
			{
				_logger.LogWarning("ConfirmEmail: User with email {Email} not found.", request.ConfirmEmailRequest.email);
				throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.USER_NOT_FOUND);
			}

			if (user.EmailConfirmed)
			{
				_logger.LogInformation("ConfirmEmail: Email {Email} is already confirmed.", request.ConfirmEmailRequest.email);
				throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.USER_NOT_FOUND);
			}

			try
			{
                var result = await _userManager.ConfirmEmailAsync(user, request.ConfirmEmailRequest.token);
                if (result.Succeeded)
                {
                    _logger.LogInformation("ConfirmEmail: Email {Email} confirmed successfully.", request.ConfirmEmailRequest.email);
                    user.EmailConfirmed = true;
                    await _userManager.UpdateAsync(user);
                    return SuccessMessages.SuccessMessageConfirmEmail;
                }
                else
                {
                    _logger.LogWarning("ConfirmEmail: Email confirmation failed for {Email}. Errors: {Errors}",
                                            request.ConfirmEmailRequest.email, string.Join(", ", result.Errors.Select(e => e.Description)));
                    return ErrorMessages.ErrorMessageEmailConfirmationError;
                }
            }
			catch (Exception ex)
			{
				_logger.LogError(ex, "ConfirmEmail: Exception occurred while confirming email for {Email}.", request.ConfirmEmailRequest.email);
                throw new BaseException(StatusCodes.Status400BadRequest,
                    $"{ErrorMessages.ErrorMessageEmailConfirmationError}: {string.Join("; ", ex.Message)}");
            }
        }
	}
}
