using EduFlowHub.Application.Exceptions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using EduFlowHub.Domain.Models;
using EduFlowHub.Application.Services;

namespace EduFlowHub.Infrastructure.Storage
{
    public class FileStorageService : IFileStorageService
    {
        private readonly IConfiguration _configuration;
        private readonly IHostEnvironment _environment;
        private readonly string _storagePath;
        public FileStorageService(IConfiguration configuration, IHostEnvironment environment)
        {
            _configuration = configuration;
            _environment = environment;
            var path = configuration["FileStorage:Path"] ?? "assets";
            _storagePath = Path.IsPathRooted(path) ? path : Path.Combine(environment.ContentRootPath, path);
        }

        public async Task<FileMetadata> SaveAsync(
            Stream fileStream,
            string originalFileName,
            long fileSize)
        {
            if (fileSize <= 0)
            {
                throw new CourseOperationException("Файл пустой");
            }

            var extension = Path.GetExtension(originalFileName).ToLowerInvariant();
            string[] allowedExtensions = { ".pdf", ".jpg", ".webp", ".png", ".doc" };

            if (!allowedExtensions.Contains(extension))
            {
                throw new CourseOperationException("Недопустимое расширение файла");
            }

            Directory.CreateDirectory(_storagePath);

            var fileName = Guid.NewGuid().ToString("N") + extension;
            var fullPath = Path.Combine(_storagePath, fileName);

            var fileCreated = false;

            try
            {
                await using (var stream = new FileStream(fullPath, FileMode.CreateNew))
                {
                    fileCreated = true;
                    await fileStream.CopyToAsync(stream);
                }
            }
            catch
            {
                if (fileCreated)
                {
                    try
                    {
                        File.Delete(fullPath);
                    }
                    catch
                    {

                    }
                }

                throw;
            }

            return new FileMetadata
            {
                FilePath = fileName,
                FileSize = fileSize,
                FileExtension = extension
            };
        }

        public Task DeleteAsync(string filePath)
        {
            if (Path.GetFileName(filePath) != filePath)
                throw new ArgumentException("Ожидалось имя файла", nameof(filePath));

            var fullPath = Path.Combine(_storagePath, filePath);

            if (File.Exists(fullPath))
                File.Delete(fullPath);

            return Task.CompletedTask;
        }

        public Task<Stream> OpenReadAsync(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || Path.GetFileName(filePath) != filePath)
            {
                throw new ArgumentException("Неверный путь файла", nameof(filePath));
            }

            var fullPath = Path.Combine(_storagePath, filePath);

            if (!File.Exists(fullPath))
            {
                throw new NotFoundException("Файл не найден");
            }

            Stream stream = File.OpenRead(fullPath);
            return Task.FromResult(stream);
        }
    }
}
