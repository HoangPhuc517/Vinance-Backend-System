using ExpenseAssistant.Application.Commands.Blog;
using System.Text.Json.Nodes;

namespace ExpenseAssistant.Application.Handlers.Blogs
{
    public class CreateBlogCommandHandler(ILogger<CreateBlogCommandHandler> logger, IUserContextService userContextService, IUnitOfWork unitOfWork, IMapper mapper, ICloudinaryService cloudinaryService) : IRequestHandler<CreateBlogCommand, Guid>
    {
        private ILogger<CreateBlogCommandHandler> Logger => logger;
        private IUserContextService UserContextService => userContextService;
        private IMapper Mapper => mapper;
        private IUnitOfWork UnitOfWork => unitOfWork;
        private ICloudinaryService CloudinaryService => cloudinaryService;

        public async Task<Guid> Handle(CreateBlogCommand request, CancellationToken cancellationToken)
        {
            Guid? userId = UserContextService.GetUserId();
            if (userId == null || userId == Guid.Empty)
                throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var createBlogRequest = request.BlogRequest;

            var blog = Mapper.Map<Blog>(createBlogRequest);

            if (createBlogRequest.ThumbnailUrl != null)
            {
                blog.ThumbnailUrl = await CloudinaryService.UploadImageAsync(createBlogRequest.ThumbnailUrl, null);
            } else
            {
                throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidData);
            }
                var newUrls = await CloudinaryService.ReplaceImageUrls(createBlogRequest.ContentHtml, createBlogRequest.ContentJson);
            foreach (var pair in newUrls)
            {
                createBlogRequest.ContentHtml = createBlogRequest.ContentHtml.Replace(pair.Key, pair.Value);
                createBlogRequest.ContentJson = createBlogRequest.ContentJson.Replace(pair.Key, pair.Value);
            }
            if (!string.IsNullOrEmpty(createBlogRequest.ContentJson))
            {
                var parsedJson = JsonNode.Parse(json: createBlogRequest.ContentJson);
                if (parsedJson is JsonObject jsonObject)
                {
                    blog.ContentJson = jsonObject;
                }
                else
                {
                    blog.ContentJson = new JsonObject();
                }
            }
            else
            {
                throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageInvalidData);
            }
            blog.ContentHtml = createBlogRequest.ContentHtml;
            try
            {
                blog.CreatedBy = userId.ToString();
                await UnitOfWork.GetRepository<Blog>().InsertAsync(blog);
                await UnitOfWork.SaveAsync();
                await CloudinaryService.DeleteTempImages();
                return blog.Id;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to create Blog. {GmailMessage}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
