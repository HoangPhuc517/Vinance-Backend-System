using System.Linq;
using ExpenseAssistant.Application.Commands.SePay;
using ExpenseAssistant.Application.DTOs.Responses.SePay;
using Microsoft.EntityFrameworkCore;

namespace ExpenseAssistant.Application.Handlers.SePay
{
    public class LinkBankAccountCommandHandler : IRequestHandler<LinkBankAccountCommand, SePayLinkBankAccountResponse>
    {
        private readonly ISePayService _sePayService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;
        private readonly ILogger<LinkBankAccountCommandHandler> _logger;

        public LinkBankAccountCommandHandler(
            ISePayService sePayService,
            IUnitOfWork unitOfWork,
            IUserContextService userContextService,
            ILogger<LinkBankAccountCommandHandler> logger)
        {
            _sePayService = sePayService;
            _unitOfWork = unitOfWork;
            _userContextService = userContextService;
            _logger = logger;
        }

        public async Task<SePayLinkBankAccountResponse> Handle(LinkBankAccountCommand command, CancellationToken cancellationToken)
        {
            var userId = _userContextService.GetUserId();
            if (userId == null)
            {
                throw new BaseException(StatusCodes.Status401Unauthorized, "User is not authenticated.");
            }

            var request = command.Request;

            var bankDetail = await _sePayService.GetBankAccountDetailsAsync(request.AccessToken, request.BankAccountId);
            if (bankDetail?.Data == null)
            {
                throw new BaseException(StatusCodes.Status404NotFound, "Bank account not found on SePay.");
            }

            string? subNumber = null;
            try
            {
                var subAccounts = await _sePayService.GetSubAccountsAsync(request.AccessToken, request.BankAccountId, limit: 1);
                subNumber = subAccounts?.Data?.FirstOrDefault()?.AccountNumber;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to fetch sub accounts for SePay bank account {BankAccountId}", request.BankAccountId);
            }

            var bankRepo = _unitOfWork.GetRepository<Bank>();

            var bankEntity = await bankRepo.Entities
                .FirstOrDefaultAsync(b => b.UserId == userId && b.BankNumber == bankDetail.Data.AccountNumber, cancellationToken);

            var isNew = false;
            if (bankEntity == null)
            {
                bankEntity = new Bank
                {
                    UserId = userId.Value
                };
                await bankRepo.InsertAsync(bankEntity);
                isNew = true;
            }

            var bankInfo = bankDetail.Data;

            bankEntity.Icon = bankInfo.Bank.IconUrl;
            bankEntity.Logo = bankInfo.Bank.LogoUrl;
            bankEntity.BankName = string.IsNullOrWhiteSpace(bankInfo.Bank.ShortName) ? bankInfo.Bank.FullName : bankInfo.Bank.ShortName;
            bankEntity.FullBankName = bankInfo.Bank.FullName;
            bankEntity.BankNumber = bankInfo.AccountNumber;
            bankEntity.HolderName = bankInfo.AccountHolderName;
            bankEntity.Accumulated = bankInfo.Accumulated;
            bankEntity.SubNumber = subNumber ?? bankEntity.SubNumber;
            bankEntity.AccessToken = request.AccessToken;
            bankEntity.RefreshToken = request.RefreshToken;
            bankEntity.LastUpdatedTime = DateTimeOffset.UtcNow;

            if (!isNew)
            {
                await bankRepo.UpdateAsync(bankEntity);
            }

            await _unitOfWork.SaveAsync();

            return new SePayLinkBankAccountResponse
            {
                BankId = bankEntity.Id,
                BankAccountId = bankInfo.Id,
                BankName = bankEntity.BankName,
                AccountNumber = bankEntity.BankNumber,
                HolderName = bankEntity.HolderName,
                Accumulated = bankEntity.Accumulated,
                SubNumber = bankEntity.SubNumber
            };
        }
    }
}

