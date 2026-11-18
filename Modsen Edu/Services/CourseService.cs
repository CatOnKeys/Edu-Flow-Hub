using AutoMapper;
using Modsen_Edu.DTOs;
using Modsen_Edu.Repositories;

namespace Modsen_Edu.Services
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

        public async Task<List<CourseDTO>> GetPublishedCoursesAsync()
        {
            var courses = await _repository.GetPublishedCoursesAsync();
            var result = _mapper.Map<List<CourseDTO>>(courses);
            return result;
        }
    }
}
