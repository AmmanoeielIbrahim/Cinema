using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Cinema.Services.Implementation
{
    public class FileServices(IWebHostEnvironment _webHostEnvironment, ILogger<FileServices> _logger) : IFileServices
    {
        private const long DefaultMaxImageSizeBytes = 5 * 1024 * 1024;

        private static readonly HashSet<string> AllowedImageExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".webp"
        };

        public async Task<string> UploadImageAsync(IFormFile file, string folderName, long maxSizeBytes = DefaultMaxImageSizeBytes, CancellationToken cancellationToken = default)
        {
            if (file is null || file.Length == 0)
                throw new BadRequestException("No image file was provided.");

            if (file.Length > maxSizeBytes)
            {
                var maxSizeMb = Math.Round(maxSizeBytes / (1024d * 1024d), 2);
                throw new BadRequestException($"Image size exceeds maximum allowed size ({maxSizeMb} MB).");
            }

            var extension = Path.GetExtension(file.FileName);
            if (string.IsNullOrWhiteSpace(extension) || !AllowedImageExtensions.Contains(extension))
            {
                var allowedFormats = string.Join(", ", AllowedImageExtensions);
                throw new BadRequestException($"Invalid image file type. Allowed formats: {allowedFormats}.");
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