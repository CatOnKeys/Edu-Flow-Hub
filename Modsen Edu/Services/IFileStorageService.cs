namespace Modsen_Edu.Services
{
    public interface IFileStorageService
    {
        Task<FileMetadata> SaveAsync(IFormFile file);
        Task DeleteAsync(string filePath);
        Task<Stream> OpenReadAsync(string filePath);
    }
}
