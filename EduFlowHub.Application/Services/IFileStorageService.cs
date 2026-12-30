using EduFlowHub.Domain.Models;
namespace EduFlowHub.Application.Services
{
    public interface IFileStorageService
    {
        Task<FileMetadata> SaveAsync(Stream fileStream, string fileName, long fileSize);
        Task DeleteAsync(string filePath);
        Task<Stream> OpenReadAsync(string filePath);
    }
}
