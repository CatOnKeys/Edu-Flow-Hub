namespace Modsen_Edu.Repositories
{
    public interface IMaterialRepository
    {
        Task<LessonMaterial> AddAsync(LessonMaterial material);
        Task<LessonMaterial?> GetByIdAsync(int materialId);
        Task<List<LessonMaterial>> GetByCourseAsync(int courseId, int page, int pageSize);
    }
}
