namespace Modsen_Edu.Repositories
{
    public interface ICourseRepository
    {
         Task<List<Course>> GetPublishedCoursesAsync();
    }
}
