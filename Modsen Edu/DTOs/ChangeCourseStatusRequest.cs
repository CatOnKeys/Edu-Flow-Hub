using System.ComponentModel.DataAnnotations;

namespace Modsen_Edu.DTOs
{
    public class ChangeCourseStatusRequest
    {
        [Required]
        [EnumDataType(typeof(CourseStatus))]
        public CourseStatus? Status { get; set; }
    }
}
