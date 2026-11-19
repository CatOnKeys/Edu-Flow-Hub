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

        public async Task<Course?> GetCourseByIdAsync(int id)
        {
            var result = await _context.Courses.FirstOrDefaultAsync(c => c.Id == id);
            return result;
        }

        public async Task<Course> AddCourseAsync(Course course)
        {
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
            return course;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task DeleteCourseAsync(Course course)
        {
            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Course>> GetManageableCoursesAsync(string userId, bool isAdmin)
        {
            var query = _context.Courses.AsNoTracking();
            if(!isAdmin) query = query.Where(c => c.AuthorId == userId);
            var result = await query.ToListAsync();
            return result;        
        }

    }
}
