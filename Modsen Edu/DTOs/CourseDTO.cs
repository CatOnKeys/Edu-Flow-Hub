using Microsoft.AspNetCore.Identity;

namespace Modsen_Edu.DTOs
{
    public class CourseDTO
    {
        public int Id { get; set; }
        public required string AuthorId {  get; set; }
        public required string Title { get; set; }
        public required string Description { get; set; }
        public CourseCategory Category { get; set; }
        public CourseStatus Status { get; set; }
        public double Price { get; set; }
    }
}
