namespace EduFlowHub.Domain.Models
{
    public class Enrollment
    {
        public int CourseId { get; set; }

        public required string StudentId { get; set; }
    }
}