using Microsoft.EntityFrameworkCore;

namespace Modsen_Edu.Repositories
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
    }
}
