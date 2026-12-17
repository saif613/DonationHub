using DonationHub.Application.Common.Interfaces;
using DonationHub.Domain.Common.Results;
using DonationHub.Infrastructure.Options;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace DonationHub.Infrastructure.Storage
{
    public class LocalFileStorage : IFileStorage
    {
        private readonly string _rootPath;

        public LocalFileStorage(IOptions<FileStorageOptions> options,
        IHostEnvironment environment)
        {
            _rootPath = Path.GetFullPath(Path.Combine(environment.ContentRootPath, options.Value.RootPath));
        }

        public Task<Result> DeleteFileAsync(string fileKey, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(fileKey))
                return Task.FromResult<Result>(Errors.File.InvalidName);

            var pathResult = GetFullPath(fileKey);

            if (pathResult.IsFailure)
                return Task.FromResult<Result>(pathResult.Error);

            var fullPath = pathResult.Value;

            if (!File.Exists(fullPath))
                return Task.FromResult<Result>(Errors.File.NotFound);

            File.Delete(fullPath);

            return Task.FromResult(Result.Success());
        }

        public Task<Result<Stream>> OpenReadAsync(string fileKey, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(fileKey))
                return Task.FromResult<Result<Stream>>(Errors.File.InvalidName);

            var pathResult  = GetFullPath(fileKey);

            if (pathResult.IsFailure)
                return Task.FromResult<Result<Stream>>(pathResult.Error);

            var fullPath = pathResult.Value;

            if (!File.Exists(fullPath))
                return Task.FromResult<Result<Stream>>(Errors.File.NotFound);

            var stream = new FileStream(
                fullPath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                bufferSize: 81920,
                options: FileOptions.Asynchronous);

            return Task.FromResult(Result.Success<Stream>(stream));
        }

        public async Task<Result<string>> SaveFileAsync(Stream content, string fileName, CancellationToken ct = default)
        {
            if (content == null || !content.CanRead)
                return Errors.File.InvalidContent;

            if (string.IsNullOrWhiteSpace(fileName))
                return Errors.File.InvalidName;

            var safeFileName = Path.GetFileName(fileName);

            if (string.IsNullOrWhiteSpace(safeFileName))
                return Errors.File.InvalidName;

            var fileKey = Path.Combine("receipts", $"{Guid.NewGuid():N}_{safeFileName}");

            var pathResult = GetFullPath(fileKey);

            if (pathResult.IsFailure)
                return pathResult.Error;

            var fullPath = pathResult.Value;

            var directory = Path.GetDirectoryName(fullPath);

            Directory.CreateDirectory(directory!);

            await using var fileStream = new FileStream(
                fullPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 81920,
                useAsync: true);

            await content.CopyToAsync(fileStream, ct);

            return fileKey.Replace(Path.DirectorySeparatorChar, '/');
        }

        private Result<string> GetFullPath(string fileKey)
        {
            if (string.IsNullOrWhiteSpace(fileKey) || Path.IsPathRooted(fileKey))
                return Errors.File.InvalidName;

            var normizedFileKey = fileKey.Replace('/', Path.DirectorySeparatorChar);

            var fullPath = Path.GetFullPath(Path.Combine(_rootPath, normizedFileKey));

            var rootWithSeparator = _rootPath.EndsWith(
                Path.DirectorySeparatorChar)
                ? _rootPath
                : _rootPath + Path.DirectorySeparatorChar;

            if (!fullPath.StartsWith(rootWithSeparator, OperatingSystem.IsWindows()
                ? StringComparison.OrdinalIgnoreCase
                : StringComparison.Ordinal))
                return Errors.File.InvalidName;

            return Result.Success(fullPath);
        }
    }
}
