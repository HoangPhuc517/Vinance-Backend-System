using System.Text;
using System.Text.Json;
using ExpenseAssistant.Application.Commands.SePay;
using ExpenseAssistant.Application.DTOs.Requests.SePay;
using ExpenseAssistant.Domain.Options;
using Microsoft.Extensions.Options;

namespace ExpenseAssistant.Application.Handlers.SePay
{
    public class ExchangeCodeForTokenCommandHandler : IRequestHandler<ExchangeCodeForTokenCommand, string>
    {
        private readonly ISePayService _sePayService;
        private readonly ILogger<ExchangeCodeForTokenCommandHandler> _logger;
        private readonly SePayOptions _sePayOptions;

        public ExchangeCodeForTokenCommandHandler(
            ISePayService sePayService,
            ILogger<ExchangeCodeForTokenCommandHandler> logger,
            IOptions<SePayOptions> sePayOptions)
        {
            _sePayService = sePayService;
            _logger = logger;
            _sePayOptions = sePayOptions.Value;
        }

        public async Task<string> Handle(ExchangeCodeForTokenCommand request, CancellationToken cancellationToken)
        {
            var tokenRequest = new SePayTokenRequest
            {
                Code = request.Code,
                State = request.State ?? string.Empty
            };

            var tokenResponse = await _sePayService.ExchangeCodeForTokenAsync(tokenRequest);

            var tokenJson = JsonSerializer.Serialize(tokenResponse);
            var tokenBase64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(tokenJson));
            var encodedToken = Uri.EscapeDataString(tokenBase64);

            var redirectUrl = $"{_sePayOptions.CallbackDeepLinkUrl}?token={encodedToken}";

            return redirectUrl;
        }
    }
}

