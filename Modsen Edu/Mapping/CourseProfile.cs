using AutoMapper;
using Modsen_Edu.DTOs;

namespace Modsen_Edu.Mapping
{
    public class CourseProfile : Profile
    {
        public CourseProfile()
        {
            CreateMap<Course, CourseDTO>();
            CreateMap<LessonMaterial, MaterialDTO>();
        }
    }
}
