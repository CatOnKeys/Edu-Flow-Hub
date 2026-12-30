using EduFlowHub.Domain.Enums;

namespace EduFlowHub.Application.DTOs
{
    public class MaterialDTO
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public required string Title { get; set; }
        public int OrderNumber { get; set; }
        public MaterialType MaterialType { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
