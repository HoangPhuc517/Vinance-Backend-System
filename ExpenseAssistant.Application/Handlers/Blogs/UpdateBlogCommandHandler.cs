using ExpenseAssistant.Application.Commands.Blog;
using System.Text.Json.Nodes;

namespace ExpenseAssistant.Application.Handlers.Blogs
{
    public class UpdateBlogCommandHandler(ILogger<UpdateBlogCommandHandler> logger, IUserContextService userContextService, IUnitOfWork unitOfWork, IMapper mapper, ICloudinaryService cloudinaryService) : IRequestHandler<UpdateBlogCommand, bool>
    {
        private ILogger<UpdateBlogCommandHandler> Logger => logger;
        private IUserContextService UserContextService => userContextService;
        private IMapper Mapper => mapper;
        private IUnitOfWork UnitOfWork => unitOfWork;
        private ICloudinaryService CloudinaryService => cloudinaryService;

        public async Task<bool> Handle(UpdateBlogCommand request, CancellationToken cancellationToken)
        {
            Guid? userId = UserContextService.GetUserId();
            if (userId == null || userId == Guid.Empty)
                throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var updateBlogRequest = request.BlogRequest;

            var blog = await UnitOfWork.GetRepository<Blog>().Entities.FirstOrDefaultAsync(s => s.Id == request.Id && !s.DeletedTime.HasValue)
                ?? throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

            if (updateBlogRequest.ThumbnailUrl != null)
            {
                blog.ThumbnailUrl = await CloudinaryService.UploadImageAsync(updateBlogRequest.ThumbnailUrl, null);
            }

            var newUrls = await CloudinaryService.ReplaceImageUrls(updateBlogRequest.ContentHtml, updateBlogRequest.ContentJson);
            foreach (var pair in newUrls)
            {
                updateBlogRequest.ContentHtml = updateBlogRequest.ContentHtml.Replace(pair.Key, pair.Value);
                updateBlogRequest.ContentJson = updateBlogRequest.ContentJson.Replace(pair.Key, pair.Value);
            }
            blog.ContentJson = JsonNode.Parse(updateBlogRequest.ContentJson).AsObject();
            blog.ContentHtml = updateBlogRequest.ContentHtml;
            blog.Title = updateBlogRequest.Title;
            blog.CategoryId = updateBlogRequest.CategoryId;
            blog.IsPublished = updateBlogRequest.IsPublished;
            blog.UpdateModifiedProperties(null, userId.ToString());
            try
            {
                await UnitOfWork.SaveAsync();
                await CloudinaryService.DeleteTempImages();
                return true;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to create Blog. {Message}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
