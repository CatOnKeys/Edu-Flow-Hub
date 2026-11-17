using Microsoft.AspNetCore.Identity;

public class Course
{
    public int Id { get; set; }
    public required string Title { get; set; } 

    public required string AuthorId { get; set; }
    public IdentityUser Author { get; set; } = null!;

    public required string Description { get; set; }
    public CourseCategory Category { get; set; }
    public CourseStatus Status { get; set; }
    public double Price { get; set; }

    public List<LessonMaterial> Materials { get; set; } = new List<LessonMaterial>();
    public List<IdentityUser> Students { get; set; } = new List<IdentityUser>();
}
