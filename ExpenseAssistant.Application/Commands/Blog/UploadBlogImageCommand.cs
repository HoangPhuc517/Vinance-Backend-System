namespace ExpenseAssistant.Application.Commands.Blog
{
    public class UploadBlogImageCommand(IFormFile imageFile) : IRequest<string>
    {
        public IFormFile ImageFile => imageFile;
    }
}
