namespace EduFlowHub.Application.Services
{
    public class MaterialDownloadResult
    {
        public required Stream Stream { get; set; }
        public required string ContentType { get; set; }
        public required string FileName { get; set; }
    }
}