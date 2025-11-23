namespace ExpenseAssistant.Application.Commands.Account
{
    public class UploadAvatarCommand : IRequest
    {
        public IFormFile AvatarFile { get; set; }
        public UploadAvatarCommand(IFormFile formFile)
        {
            AvatarFile = formFile;
        }
    }
}
