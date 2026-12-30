using AutoMapper;
using EduFlowHub.Application.DTOs;
using EduFlowHub.Application.Exceptions;
using EduFlowHub.Application.Repositories;
using EduFlowHub.Domain.Models;
using EduFlowHub.Domain.Enums;

namespace EduFlowHub.Application.Services
{
    public class CourseService
    {
        private readonly ICourseRepository _repository;
        private readonly IMapper _mapper;

        public CourseService(ICourseRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<CourseDTO>> GetPublishedCoursesAsync(CourseQuery query)
        {
            var courses = await _repository.GetPublishedCoursesAsync(query);
            var result = _mapper.Map<List<CourseDTO>>(courses);
            return result;
        }

        public async Task<CourseDTO> GetPublishedCourseByIdAsync(int id)
        {
            var course = await _repository.GetCourseByIdAsync(id);
            if(course == null || course.Status != CourseStatus.Published)
            {
                throw new NotFoundException("Курс не найден");
            }
            var result = _mapper.Map<CourseDTO>(course);
            return result;
        }

        public async Task<CourseDTO> CreateCourseAsync(CreateCourseRequest request, string authorId)
        {
            if (request.Category == null || request.Price == null)
            {
                throw new CourseOperationException("Укажите категорию и цену курса.");
            }
            var course = new Course
            {
                Title = request.Title,
                AuthorId = authorId,
                Description = request.Description,
                Category = request.Category.Value,
                Price = request.Price.Value,
                Status = CourseStatus.Draft
            };
            
            await _repository.AddCourseAsync(course);
            var result = _mapper.Map<CourseDTO>(course);
            return result;
        }

        public async Task<CourseDTO> UpdateCourseAsync(int id, UpdateCourseRequest request, string userId, bool isAdmin)
        {
            var course = await _repository.GetCourseByIdAsync(id);
            if (course == null)
            {
                throw new NotFoundException("Курс не найден");
            }
            if(!isAdmin && course.AuthorId != userId)
            {
                throw new ForbiddenException("Недостаточно прав");
            }
            if(!isAdmin && course.Status != CourseStatus.Draft)
            {
                throw new CourseOperationException("Невозможно редактировать");
            }
            if (request.Category == null || request.Price == null)
            {
                throw new CourseOperationException("Укажите категорию и цену курса.");
            }
            course.Title = request.Title;
            course.Description= request.Description;
            course.Category= request.Category.Value;
            course.Price= request.Price.Value;
            await _repository.SaveChangesAsync();
            var result = _mapper.Map<CourseDTO>(course);
            return result;
        }
        public async Task DeleteCourseAsync(int id, string userId, bool isAdmin)
        {
            var course = await _repository.GetCourseByIdAsync(id);
            if (course == null)
            {
                throw new NotFoundException("Курс не найден");
            }
            if (!isAdmin && course.AuthorId != userId)
            {
                throw new ForbiddenException("Недостаточно прав");
            }
            await _repository.DeleteCourseAsync(course);
        }

        public async Task<List<CourseDTO>> GetManagableCoursesAsync(string userId, bool isAdmin)
        {
            var courses = await _repository.GetManageableCoursesAsync(userId, isAdmin);
            var result = _mapper.Map<List<CourseDTO>>(courses);
            return result;
        }

        public async Task<CourseDTO> ChangeCourseStatusAsync(int id, ChangeCourseStatusRequest request, string userId, bool isAdmin)
        {
            if (request.Status == null || !Enum.IsDefined(typeof(CourseStatus), request.Status))
            {
                throw new CourseOperationException("Неверный статус");
            }

            var course = await _repository.GetCourseByIdAsync(id);
            if (course == null)
            {
                throw new NotFoundException("Курс не найден");
            }
            if (!isAdmin && course.AuthorId != userId)
            {
                throw new ForbiddenException("Недостаточно прав");
            }

            var isAllowedTransition = (course.Status == CourseStatus.Draft && request.Status.Value == CourseStatus.Published) 
                || (course.Status == CourseStatus.Published && request.Status.Value == CourseStatus.Archived);

            if (!isAllowedTransition)
            {
                throw new CourseOperationException("Смена статуса невозможна");
            } 

            course.Status = request.Status.Value;
            await _repository.SaveChangesAsync();
            var result = _mapper.Map<CourseDTO>(course);
            return result;
        }

        public async Task EnrollOnCourseAsync(int id, string userId)
        {
            var course = await _repository.GetCourseByIdAsync(id);
            if (course == null)
            {
                throw new NotFoundException("Курс не найден");
            }
            if (course.Status != CourseStatus.Published)
            {
                throw new CourseOperationException("Записаться можно только на опубликованный курс");

            }
            if (await _repository.IsStudentEnrolledAsync(id, userId))
            {
                throw new CourseOperationException("Студент уже записан на курс");

            }

            await _repository.AddStudentToCourseAsync(course, userId);
        }
    }
}
