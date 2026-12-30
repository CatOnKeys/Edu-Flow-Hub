using Microsoft.EntityFrameworkCore;
using EduFlowHub.Domain.Models;
using EduFlowHub.Application.Repositories;
using EduFlowHub.Infrastructure.Data;

namespace EduFlowHub.Infrastructure.Repositories
{
    public class MaterialRepository : IMaterialRepository
    {
        private readonly AppDbContext _context;

        public MaterialRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<LessonMaterial> AddAsync(LessonMaterial material)
        {
            _context.LessonMaterials.Add(material);
            await _context.SaveChangesAsync();
            return material;
        }

        public async Task<LessonMaterial?> GetByIdAsync(int materialId)
        {
            var result = await _context.LessonMaterials.AsNoTracking().FirstOrDefaultAsync(m => m.Id == materialId);
            return result;
        }

        public async Task<List<LessonMaterial>> GetByCourseAsync(int courseId, int page, int pageSize)
        {
            return await _context.LessonMaterials.AsNoTracking().Where(material => material.CourseId == courseId).OrderBy(material => material.OrderNumber).ThenBy(material => material.Id)
                .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        }
    }
}
