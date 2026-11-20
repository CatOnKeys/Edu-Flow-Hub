using Microsoft.EntityFrameworkCore;
using Modsen_Edu.DTOs;
using Modsen_Edu.Exceptions;

namespace Modsen_Edu.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly AppDbContext _context;

        public CourseRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Course>> GetPublishedCoursesAsync(CourseQuery query)
        {
            var result = _context.Courses.AsNoTracking().Where(course => course.Status == CourseStatus.Published);

            if(!string.IsNullOrWhiteSpace(query.Search))
            {
                var search = query.Search.Trim();
                result = result.Where(c => c.Title.Contains(search));

            }
            if(query.Category != null)
            {
                result = result.Where(c => c.Category == query.Category.Value);
            }
            if(query.AuthorId != null)
            {
                var authorId = query.AuthorId.Trim(); 
                result = result.Where(c => c.AuthorId == authorId);
            }

            result = result.OrderBy(c => c.Id).Skip((query.Page - 1) * query.PageSize).Take(query.PageSize);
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

        public async Task<bool> IsStudentEnrolledAsync(int courseId, string userId)
        {
            return await _context.Courses.Where(c => c.Id == courseId).SelectMany(c => c.Students).AnyAsync(s => s.Id == userId);
        }

        public async Task AddStudentToCourseAsync(Course course, string userId)
        {
            var student = await _context.Users.FindAsync(userId);

            if (student == null)
            {
                throw new NotFoundException("Пользователь не найден");
            }

            course.Students.Add(student);
            await _context.SaveChangesAsync();
        }
    }
}
