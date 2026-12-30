using EduFlowHub.Domain.Enums;

namespace EduFlowHub.Domain.Models
{
    public class LessonMaterial
    {
        public int Id { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;

        public required string Title { get; set; }
        public int OrderNumber { get; set; }
        public MaterialType MaterialType { get; set; }
        public DateTime CreatedAt { get; set; }
        public required FileMetadata FileInfo { get; set; }
    }
}

