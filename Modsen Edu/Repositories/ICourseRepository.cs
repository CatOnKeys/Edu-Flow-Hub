namespace Modsen_Edu.Repositories
{
    public interface ICourseRepository
    {
        Task<List<Course>> GetPublishedCoursesAsync();
        Task<Course?> GetCourseByIdAsync(int id);
        Task<Course> AddCourseAsync(Course course);
        Task SaveChangesAsync();
        Task DeleteCourseAsync(Course course);
        Task<List<Course>> GetManageableCoursesAsync(string userId, bool isAdmin);
    }
}
