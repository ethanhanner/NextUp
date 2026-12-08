using NextUp.API.Common;

namespace NextUp.API.Interfaces
{
    public interface IUploadService
    {
        Task<Result<string>> UploadImageAsync(IFormFile file);
        void DeleteImage(string imageName);
    }
}
