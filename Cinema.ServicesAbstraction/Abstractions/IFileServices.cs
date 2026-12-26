using Microsoft.AspNetCore.Http;

namespace Cinema.ServicesAbstraction.Abstractions
{
    public interface IFileServices
    {
        Task<string> UploadImageAsync(IFormFile file, string folderName, long maxSizeBytes = 5 * 1024 * 1024, CancellationToken cancellationToken = default);

        Task<string> UploadVideoAsync(IFormFile file, string folderName, long maxSizeBytes = 100 * 1024 * 1024, CancellationToken cancellationToken = default);

        void DeleteFile(string? relativePath);
    }
}