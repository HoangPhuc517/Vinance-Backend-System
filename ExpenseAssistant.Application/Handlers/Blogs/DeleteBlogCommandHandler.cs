using ExpenseAssistant.Application.Commands.Blog;

namespace ExpenseAssistant.Application.Handlers.Blogs
{
    public class DeleteBlogCommandHandler(ILogger<DeleteBlogCommandHandler> logger, IUserContextService userContextService, IUnitOfWork unitOfWork) : IRequestHandler<DeleteBlogCommand, bool>
    {
        private ILogger<DeleteBlogCommandHandler> Logger => logger;
        private IUserContextService UserContextService => userContextService;
        private IUnitOfWork UnitOfWork => unitOfWork;
        public async Task<bool> Handle(DeleteBlogCommand request, CancellationToken cancellationToken)
        {
            Guid? userId = UserContextService.GetUserId()
                ?? throw new BaseException(StatusCodes.Status401Unauthorized, ErrorMessages.ErrorMessageUnauthorized);

            var blog = await UnitOfWork.GetRepository<Blog>()
                                     .Entities
                                     .FirstOrDefaultAsync(s => s.Id == request.Id && !s.DeletedTime.HasValue, cancellationToken: cancellationToken)
                         ?? throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);

            blog.UpdateIsDeleted(true, userId.ToString());
            try
            {
                await UnitOfWork.GetRepository<Blog>().UpdateAsync(blog);
                await UnitOfWork.SaveAsync();
                return true;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to delete Blog. {GmailMessage}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }
    }
}
