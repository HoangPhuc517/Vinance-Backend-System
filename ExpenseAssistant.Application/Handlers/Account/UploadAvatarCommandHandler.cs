
namespace ExpenseAssistant.Application.Handlers.Account
{
    public class UploadAvatarCommandHandler : IRequestHandler<UploadAvatarCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;
        private readonly ILogger<UploadAvatarCommandHandler> _logger;
        private readonly ICloudinaryService _cloudinaryService;

        public UploadAvatarCommandHandler(IUserContextService userContextService, ILogger<UploadAvatarCommandHandler> logger, ICloudinaryService cloudinaryService, IUnitOfWork unitOfWork)
        {
            _userContextService = userContextService;
            _logger = logger;
            _cloudinaryService = cloudinaryService;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(UploadAvatarCommand request, CancellationToken cancellationToken)
        {
            if (!_allowedImageMimeTypes.Contains(request.AvatarFile.ContentType))
            {
                throw new BaseException(StatusCodes.Status400BadRequest, "File phải là định dạng ảnh hợp lệ (jpg, png, gif, webp)");
            }
            string? link = null;
            try
            {
                var userId = _userContextService.GetUserId();
                var user = await _unitOfWork.GetRepository<User>()
                                      .Entities
                                      .FirstOrDefaultAsync(_ => _.Id == userId && !_.DeletedTime.HasValue);
                if (user == null)
                {
                    throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);
                }

                link = await _cloudinaryService.UploadImageAsync(request.AvatarFile, "Vinance/Avatars");

                user.AvatarUrl = link;
                await _unitOfWork.GetRepository<User>().UpdateAsync(user);
                await _unitOfWork.SaveAsync();

            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {message}", ex.ErrorMessage);
                if (link != null)
                {
                    await _cloudinaryService.DeleteFileAsync(link);
                }
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while UPLOAD avatar.");
                if (link != null)
                {
                    await _cloudinaryService.DeleteFileAsync(link);
                }
                throw;
            }
        }
        private static readonly HashSet<string> _allowedImageMimeTypes = new()
        {
            "image/jpeg",
            "image/jpg",
            "image/png",
            "image/gif",
            "image/webp"
        };

    }
}
