using Microsoft.EntityFrameworkCore;

namespace Modsen_Edu.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly AppDbContext _context;

        public CourseRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Course>> GetPublishedCoursesAsync()
        {
            var result = _context.Courses.AsNoTracking().Where(course => course.Status == CourseStatus.Published);
            var list = await result.ToListAsync();
            return list;
        }
    }
}
