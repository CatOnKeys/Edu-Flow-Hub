using AutoMapper;
using EduFlowHub.Application.DTOs;
using EduFlowHub.Application.Exceptions;
using EduFlowHub.Application.Repositories;
using EduFlowHub.Domain.Models;
using EduFlowHub.Domain.Enums;

namespace EduFlowHub.Application.Services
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

        public async Task<MaterialDTO> UploadAsync(
            int courseId, 
            MaterialUploadData request,
            string userId,
            bool isAdmin)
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
            if (request.OrderNumber == null || request.OrderNumber < 1)
            {
                throw new CourseOperationException("Номер материала должен быть положительным числом");
            }

            var fileInfo = await _service.SaveAsync(
                request.FileStream,
                request.FileName,
                request.FileSize);

            var material = new LessonMaterial
            {
                CourseId = courseId,
                Title = request.Title,
                OrderNumber = request.OrderNumber.Value,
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

                }

                throw;
            }

            return _mapper.Map<MaterialDTO>(material);
        }

        public async Task<MaterialDownloadResult> DownloadMaterial(int courseId, int materialId, string userId, bool isAdmin, bool isTeacher, bool isStudent)
        {
            var course = await _repository.GetCourseByIdAsync(courseId);

            if (course == null)
            {
                throw new NotFoundException("курс не найден");
            }

            var material = await _materialRepository.GetByIdAsync(materialId);

            if (material == null || material.CourseId != courseId)
            {
                throw new NotFoundException("Материал не найден");
            }

            if (!isAdmin)
            {
                if (isTeacher)
                {
                    if (course.AuthorId != userId)
                    {
                        throw new ForbiddenException("Недостаточно парв");
                    }
                }
                else if (isStudent) 
                {
                    var isEnrolled = await _repository.IsStudentEnrolledAsync(courseId, userId);

                    if (!isEnrolled)
                    {
                        throw new ForbiddenException("Нет доступа");
                    }
                }
                else
                {
                    throw new ForbiddenException("Нет доступа");
                }
            }

            var stream = await _service.OpenReadAsync(material.FileInfo.FilePath);

            return new MaterialDownloadResult
            {
                Stream = stream,
                ContentType = "application/octet-stream",
                FileName = $"material-{material.Id}{material.FileInfo.FileExtension}"
            };
        }

        public async Task<List<MaterialDTO>> GetByCourse(int courseId, MaterialQuery query, string userId, bool isAdmin, bool isTeacher, bool isStudent)
        {
            var course = await _repository.GetCourseByIdAsync(courseId);

            if (course == null)
            {
                throw new NotFoundException("курс не найден");
            }
            if (!isAdmin)
            {
                if (isTeacher)
                {
                    if (course.AuthorId != userId)
                    {
                        throw new ForbiddenException("Недостаточно парв");
                    }
                }
                else if (isStudent)
                {
                    var isEnrolled = await _repository.IsStudentEnrolledAsync(courseId, userId);

                    if (!isEnrolled)
                    {
                        throw new ForbiddenException("Нет доступа");
                    }
                }
                else
                {
                    throw new ForbiddenException("Нет доступа");
                }
            }
            var result = await _materialRepository.GetByCourseAsync(courseId, query.Page, query.PageSize);
            return _mapper.Map<List<MaterialDTO>>(result);
        }
    }
}
