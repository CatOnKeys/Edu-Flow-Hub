using EduFlowHub.Domain.Models;

namespace EduFlowHub.Application.Repositories
{
    public interface IMaterialRepository
    {
        Task<LessonMaterial> AddAsync(LessonMaterial material);
        Task<LessonMaterial?> GetByIdAsync(int materialId);
        Task<List<LessonMaterial>> GetByCourseAsync(int courseId, int page, int pageSize);
    }
}
