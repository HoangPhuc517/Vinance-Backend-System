namespace ExpenseAssistant.Application.Services
{
    public interface ICloudinaryService
    {
        Task<string> UploadImageAsync(IFormFile file, string? folder);
        Task<List<string>> UploadListImageAsync(List<IFormFile> files);
        Task<Dictionary<string, string>> ReplaceImageUrls(string html, string json);
        Task DeleteTempImages();
        Task<string> UploadAttachmentAsync(IFormFile file);
        Task DeleteFileAsync(string fileUrl);
    }
}
