using System.ComponentModel.DataAnnotations;
using EduFlowHub.Domain.Enums;

namespace EduFlowHub.Application.DTOs
{
    public class UpdateCourseRequest
    {
        [Required]
        [StringLength(200)]
        public required string Title { get; set; }
        [Required]
        [StringLength(2000)]
        public required string Description { get; set; }
        [Required]
        [EnumDataType(typeof(CourseCategory))]
        public CourseCategory? Category { get; set; }
        [Required]
        [Range(0, 999999999)]
        public double? Price { get; set; }
    }
}
