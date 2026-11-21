namespace Modsen_Edu.Repositories
{
    public interface IMaterialRepository
    {
        Task<LessonMaterial> AddAsync(LessonMaterial material);
        Task<LessonMaterial?> GetByIdAsync(int materialId);
    }
}
