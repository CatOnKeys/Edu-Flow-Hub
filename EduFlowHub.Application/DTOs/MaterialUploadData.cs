using EduFlowHub.Domain.Enums;

namespace EduFlowHub.Application.DTOs
{
    public class MaterialUploadData
    {
        public required string Title { get; set; }

        public int? OrderNumber { get; set; }

        public MaterialType? MaterialType { get; set; }

        public required Stream FileStream { get; set; }

        public required string FileName { get; set; }

        public long FileSize { get; set; }
    }
}