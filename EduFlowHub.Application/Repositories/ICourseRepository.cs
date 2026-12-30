using EduFlowHub.Application.DTOs;
using EduFlowHub.Domain.Models;

namespace EduFlowHub.Application.Repositories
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
        Task<bool> HasCoursesByAuthorAsync(string authorId);
    }
}
