using AutoMapper;
using Modsen_Edu.DTOs;
using Modsen_Edu.Exceptions;
using Modsen_Edu.Repositories;

namespace Modsen_Edu.Services
{
    public class MaterialService
    {
        private readonly ICourseRepository _repository;
        private readonly IMaterialRepository _materialRepository;
        private readonly IFileStorageService _service;
        private readonly IMapper _mapper;

        public MaterialService(ICourseRepository repository, IMaterialRepository materialRepository, IFileStorageService service, IMapper mapper)
        {
            _repository = repository;
            _materialRepository = materialRepository;
            _service = service;
            _mapper = mapper;
        }

        public async Task<MaterialDTO> UploadAsync(int courseId, UploadMaterialRequest request, string userId, bool isAdmin)
        {
            var course = await _repository.GetCourseByIdAsync(courseId);

            if (course == null)
            {
                throw new NotFoundException("Курс не найден");
            }
            if (!isAdmin && course.AuthorId != userId)
            {
                throw new ForbiddenException("Нет доступа к курсу");
            }
            if (request.MaterialType == null || !Enum.IsDefined(typeof(MaterialType), request.MaterialType.Value))
            {
                throw new CourseOperationException("Некорректный тип материала");
            }

            var fileInfo = await _service.SaveAsync(request.File);

            var material = new LessonMaterial
            {
                CourseId = courseId,
                Title = request.Title,
                OrderNumber = request.OrderNumber,
                MaterialType = request.MaterialType.Value,
                CreatedAt = DateTime.UtcNow,
                FileInfo = fileInfo
            };

            try
            {
                await _materialRepository.AddAsync(material);
            }
            catch
            {
                try
                {
                    await _service.DeleteAsync(fileInfo.FilePath);
                }
                catch
                {
                    // Очистка не удалась; не заменяем исходную ошибку БД.
                }

                throw;
            }

            return _mapper.Map<MaterialDTO>(material);
        }
    }
}
