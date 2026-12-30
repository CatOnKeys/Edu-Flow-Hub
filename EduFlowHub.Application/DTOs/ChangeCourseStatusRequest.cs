using System.ComponentModel.DataAnnotations;
using EduFlowHub.Domain.Enums;

namespace EduFlowHub.Application.DTOs
{
    public class ChangeCourseStatusRequest
    {
        [Required]
        [EnumDataType(typeof(CourseStatus))]
        public CourseStatus? Status { get; set; }
    }
}
