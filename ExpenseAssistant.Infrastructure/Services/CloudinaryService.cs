using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using ExpenseAssistant.Domain.Entities;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ExpenseAssistant.Infrastructure.Services
{
    public class CloudinaryService : ICloudinaryService
    {
        private readonly Cloudinary _cloudinary;
        private readonly ILogger<CloudinaryService> _logger;

        public CloudinaryService(ILogger<CloudinaryService> logger, IOptions<CloudinaryOptions> cloudinaryOptions)
        {
            var cloud = cloudinaryOptions.Value;
            _cloudinary = new Cloudinary(new Account(
                cloud.CloudName,
                cloud.ApiKey,
                cloud.ApiSecret
            ));
            _logger = logger;
        }

        public async Task<string> UploadImageAsync(IFormFile file, string? folder)
        {
            using var stream = file.OpenReadStream();
            if (stream == null || stream.Length == 0)
            {
                throw new BaseException(StatusCodes.Status400BadRequest, "File stream is empty or invalid");
            }

            try
            {
                var uploadParams = new ImageUploadParams()
                {
                    File = new FileDescription(file.FileName, stream),
                    PublicId = $"uploads/{Guid.NewGuid()}",
                    Folder = folder ?? "vinance"
                };

                var uploadResult = await _cloudinary.UploadAsync(uploadParams);

                if (uploadResult?.SecureUrl == null)
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, "Failed to upload image to Cloudinary");
                }

                return uploadResult.SecureUrl.ToString();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Image upload failed: {Message}", ex.Message);
                throw new BaseException(StatusCodes.Status500InternalServerError, ErrorMessages.ErrorMessageInternalServerError);
            }
        }

        public async Task<List<string>> UploadListImageAsync(List<IFormFile> files)
        {
            if (files == null || files.Count < 1)
            {
                throw new BaseException(StatusCodes.Status400BadRequest, "No files provided");
            }

            var uploadedUrls = new List<string>();

            foreach (var file in files)
            {
                using var stream = file.OpenReadStream();

                if (stream == null || stream.Length == 0)
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, $"File {file.FileName} is empty or invalid");
                }

                var uploadParams = new ImageUploadParams()
                {
                    File = new FileDescription(file.FileName, stream),
                    PublicId = $"uploads/{Guid.NewGuid()}",
                    Folder = "Vinance"
                };

                var uploadResult = await _cloudinary.UploadAsync(uploadParams);

                if (uploadResult?.SecureUrl == null)
                {
                    throw new BaseException(StatusCodes.Status400BadRequest, $"Failed to upload image {file.FileName} to Cloudinary");
                }

                uploadedUrls.Add(uploadResult.SecureUrl.ToString());
            }

            return uploadedUrls;
        }


        public async Task MoveImageToBlogFolder(string publicId)
        {
            // Lấy tên file không tính folder
            var fileName = publicId.Split('/').Last();

            var newPublicId = $"blog/{fileName}";

            var renameParams = new RenameParams(publicId, newPublicId);

            var result = await _cloudinary.RenameAsync(renameParams);

            if (result.Error != null)
                throw new BaseException(StatusCodes.Status400BadRequest, $"Failed to upload image {fileName} to Cloudinary");
        }

        public async Task<Dictionary<string, string>> ReplaceImageUrls(string html, string json)
        {
            var urls = new List<string>();

            var regex = new Regex(@"https:\/\/res\.cloudinary\.com[^""]+");

            urls.AddRange(regex.Matches(html).Select(m => m.Value));
            urls.AddRange(regex.Matches(json).Select(m => m.Value));

            urls = urls.Distinct().ToList();
            var tempImages = urls.Where(x => x.Contains("/temp/")).ToList();

            var newUrls = new Dictionary<string, string>();

            foreach (var tempUrl in tempImages)
            {
                var publicId = ExtractPublicId(tempUrl); // function below
                var newPublicId = publicId.Replace("temp", "vinance");

                // Move (actually rename)
                var renameParams = new RenameParams(publicId, newPublicId);

                var renameResult = await _cloudinary.RenameAsync(renameParams);
                newUrls[tempUrl] = renameResult.SecureUrl;
            }

            return newUrls;
        }

        public string ExtractPublicId(string url)
        {
            // Tách phần sau `/upload/`
            var parts = url.Split(new[] { "/upload/" }, StringSplitOptions.None);
            var path = parts[1]; // temp/uploads/xxx.jpg

            // Bỏ version nếu có
            if (path.StartsWith("v"))
                path = path[(path.IndexOf('/') + 1)..]; // bỏ vxxxx/

            // Bỏ extension
            var lastDot = path.LastIndexOf('.');
            if (lastDot > 0)
                path = path[..lastDot];

            return path;
        }

        public async Task DeleteTempImages()
        {
            var searchResult = await _cloudinary.Search()
               .Expression("resource_type:image AND public_id:temp/uploads/*")
               .MaxResults(500)
               .ExecuteAsync();

            if (searchResult.Resources == null || !searchResult.Resources.Any())
                return;

            foreach (var item in searchResult.Resources)
            {
                await _cloudinary.DestroyAsync(new DeletionParams(item.PublicId));
            }
        }

        public async Task<string> UploadAttachmentAsync(IFormFile file)
        {
            using var stream = file.OpenReadStream();
            if (stream == null || stream.Length == 0)
                throw new BaseException(StatusCodes.Status400BadRequest, "File stream is empty or invalid");

            const long maxFileSize = 5 * 1024 * 1024;
            if (file.Length > maxFileSize)
                throw new BaseException(StatusCodes.Status400BadRequest, "File size exceeds the 5 MB limit");

            var allowedExtensions = new[] { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".csv", ".txt", ".zip" };
            var extension = Path.GetExtension(file.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
            {
                string supported = string.Join(", ", allowedExtensions);
                throw new BaseException(
                    StatusCodes.Status400BadRequest,
                    $"Unsupported file type '{extension}'. Supported types are: {supported}"
                );
            }

            try
            {
                var uploadParams = new RawUploadParams()
                {
                    File = new FileDescription(file.FileName, stream),
                    Folder = "Vinance/AttachmentFile",
                    PublicId = Guid.NewGuid().ToString(),
                    Type = "upload",          
                    UseFilename = true,
                    UniqueFilename = false,
                    Overwrite = true
                };

                var uploadResult = await _cloudinary.UploadAsync(uploadParams);

                if (uploadResult?.SecureUrl == null)
                    throw new BaseException(StatusCodes.Status400BadRequest, "Failed to upload file to Cloudinary");

                return uploadResult.SecureUrl.ToString();
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {Message}", ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while uploading attachment.");
                throw;
            }
        }


        public async Task DeleteFileAsync(string fileUrl)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fileUrl))
                    throw new BaseException(StatusCodes.Status400BadRequest, "File URL cannot be empty");

                var publicId = ExtractPublicIdFromUrl(fileUrl);

                var deletionParams = new DeletionParams(publicId)
                {
                    ResourceType = ResourceType.Raw
                };

                var result = await _cloudinary.DestroyAsync(deletionParams);

                if (result.Result != "ok")
                    throw new BaseException(StatusCodes.Status400BadRequest, $"Failed to delete file: {result.Result}");

                _logger.LogInformation("Deleted Cloudinary file successfully: {PublicId}", publicId);
            }
            catch (BaseException ex)
            {
                _logger.LogWarning(ex, "MESSAGE: {Message}", ex.ErrorMessage);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting file.");
                throw;
            }
        }


        private string ExtractPublicIdFromUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                throw new ArgumentException("Invalid Cloudinary URL");

            var parts = url.Split(new[] { "/upload/" }, StringSplitOptions.None);
            if (parts.Length < 2)
                throw new ArgumentException("URL is not a valid Cloudinary file path");

            var path = parts[1];

            var regex = new Regex(@"^v\d+/");
            path = regex.Replace(path, string.Empty);

            //var lastDot = path.LastIndexOf('.');
            //if (lastDot > 0)
            //    path = path[..lastDot];

            return path;
        }

    }
}
