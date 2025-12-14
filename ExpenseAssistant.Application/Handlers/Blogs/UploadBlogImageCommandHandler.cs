using ExpenseAssistant.Application.Commands.Blog;

namespace ExpenseAssistant.Application.Handlers.Blogs
{
    public class UploadBlogImageCommandHandler(ILogger<UploadBlogImageCommandHandler> logger, ICloudinaryService cloudinaryService) : IRequestHandler<UploadBlogImageCommand, string>
    {
        private ILogger<UploadBlogImageCommandHandler> Logger => logger;
        private ICloudinaryService CloudinaryService => cloudinaryService;

        public async Task<string> Handle(UploadBlogImageCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await CloudinaryService.UploadImageAsync(request.ImageFile, "temp");
                return result;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to upload blog image. {GmailMessage}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
