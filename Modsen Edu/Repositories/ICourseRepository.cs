using Modsen_Edu.DTOs;

namespace Modsen_Edu.Repositories
{
    public interface ICourseRepository
    {
        Task<List<Course>> GetPublishedCoursesAsync(CourseQuery query);
        Task<Course?> GetCourseByIdAsync(int id);
        Task<Course> AddCourseAsync(Course course);
        Task SaveChangesAsync();
        Task DeleteCourseAsync(Course course);
        Task<List<Course>> GetManageableCoursesAsync(string userId, bool isAdmin);
        Task<bool> IsStudentEnrolledAsync(int courseId, string userId);
        Task AddStudentToCourseAsync(Course course, string userId);
    }
}
