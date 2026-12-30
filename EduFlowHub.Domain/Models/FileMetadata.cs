namespace EduFlowHub.Domain.Models
{
    public class FileMetadata
    {
        public required string FilePath { get; set; }
        public long FileSize { get; set; }
        public required string FileExtension { get; set; }
    }
}

