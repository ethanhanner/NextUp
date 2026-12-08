using Microsoft.Extensions.Options;
using NextUp.API.Common;
using NextUp.API.Interfaces;
using NextUp.API.Models.Configuration;

namespace NextUp.API.Services
{
    public class UploadService : IUploadService
    {
        private readonly FileStorageSettings _storageSettings;

        public UploadService(IOptions<FileStorageSettings> storageOptions)
        {
            _storageSettings = storageOptions.Value;
        }

        public void DeleteImage(string imageName)
        {
            if (string.IsNullOrWhiteSpace(imageName))
            {
                return;
            }

            string fullPath = Path.Combine(_storageSettings.LocalImageDirectory, imageName);

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }

        public async Task<Result<string>> UploadImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return Result<string>.Fail("No image file was provided.");
            }

            try
            {
                string targetFolder = _storageSettings.LocalImageDirectory;

                if (!Directory.Exists(targetFolder))
                {
                    Directory.CreateDirectory(targetFolder);
                }

                string uniqueName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                string fullPhysicalPath = Path.Combine(targetFolder, uniqueName);

                await using var stream = new FileStream(fullPhysicalPath, FileMode.Create);
                await file.CopyToAsync(stream);

                return Result<string>.Ok(uniqueName);
            }
            catch
            {
                return Result<string>.Fail("Failed to upload image.");
            }
        }
    }
}
