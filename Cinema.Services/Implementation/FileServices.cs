using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Cinema.Services.Implementation
{
    public class FileServices(IWebHostEnvironment _webHostEnvironment, ILogger<FileServices> _logger) : IFileServices
    {
        private const long DefaultMaxImageSizeBytes = 5 * 1024 * 1024;
        private const long DefaultMaxVideoSizeBytes = 100 * 1024 * 1024;

        private static readonly HashSet<string> AllowedImageExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".webp"
        };

        private static readonly HashSet<string> AllowedVideoExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".mp4", ".webm", ".mov", ".m4v", ".mkv"
        };

        public Task<string> UploadImageAsync(IFormFile file, string folderName, long maxSizeBytes = DefaultMaxImageSizeBytes, CancellationToken cancellationToken = default)
            => UploadFileAsync(file, folderName, AllowedImageExtensions, maxSizeBytes, "image", cancellationToken);

        public Task<string> UploadVideoAsync(IFormFile file, string folderName, long maxSizeBytes = DefaultMaxVideoSizeBytes, CancellationToken cancellationToken = default)
            => UploadFileAsync(file, folderName, AllowedVideoExtensions, maxSizeBytes, "video", cancellationToken);

        public void DeleteFile(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                return;

            try
            {
                var rootPath = GetRootPath();
                var uploadsRoot = Path.Combine(rootPath, "uploads");
                var cleanRelativePath = relativePath
                    .TrimStart('/', '\\')
                    .Replace('/', Path.DirectorySeparatorChar)
                    .Replace('\\', Path.DirectorySeparatorChar);

                var fullPath = ResolveSafePath(uploadsRoot, Path.Combine(rootPath, cleanRelativePath));

                if (File.Exists(fullPath))
                    File.Delete(fullPath);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to delete file at path {RelativePath}.", relativePath);
            }
        }

        private async Task<string> UploadFileAsync(IFormFile file, string folderName, HashSet<string> allowedExtensions,
            long maxSizeBytes, string fileLabel, CancellationToken cancellationToken)
        {
            if (file is null || file.Length == 0)
                throw new BadRequestException($"No {fileLabel} file was provided.");

            if (file.Length > maxSizeBytes)
            {
                var maxSizeMb = Math.Round(maxSizeBytes / (1024d * 1024d), 2);
                throw new BadRequestException($"{char.ToUpperInvariant(fileLabel[0])}{fileLabel[1..]} size exceeds maximum allowed size ({maxSizeMb} MB).");
            }

            var extension = Path.GetExtension(file.FileName);
            if (string.IsNullOrWhiteSpace(extension) || !allowedExtensions.Contains(extension))
            {
                var allowedFormats = string.Join(", ", allowedExtensions);
                throw new BadRequestException($"Invalid {fileLabel} file type. Allowed formats: {allowedFormats}.");
            }

            var uploadsRoot = Path.Combine(GetRootPath(), "uploads");
            var safeFolderName = folderName.Trim('/', '\\');
            var targetDirectory = ResolveSafePath(uploadsRoot, Path.Combine(uploadsRoot, safeFolderName));
            Directory.CreateDirectory(targetDirectory);

            var uniqueFileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
            var fullPath = ResolveSafePath(uploadsRoot, Path.Combine(targetDirectory, uniqueFileName));

            await using var stream = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None, 81920, useAsync: true);
            await file.CopyToAsync(stream, cancellationToken);

            return $"/uploads/{safeFolderName.Replace('\\', '/')}/{uniqueFileName}";
        }

        private string GetRootPath()
            => string.IsNullOrWhiteSpace(_webHostEnvironment.WebRootPath)
                ? Path.Combine(_webHostEnvironment.ContentRootPath, "wwwroot")
                : _webHostEnvironment.WebRootPath;

        private static string ResolveSafePath(string rootDirectory, string candidatePath)
        {
            var resolvedRoot = Path.GetFullPath(rootDirectory).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            var resolvedCandidate = Path.GetFullPath(candidatePath);

            if (!resolvedCandidate.StartsWith(resolvedRoot, StringComparison.OrdinalIgnoreCase))
                throw new BadRequestException("Invalid file path.");

            return resolvedCandidate;
        }
    }
}