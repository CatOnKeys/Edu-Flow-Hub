using AutoMapper;
using EduFlowHub.Application.DTOs;
using EduFlowHub.Domain.Models;

namespace EduFlowHub.Application.Mapping
{
    public class CourseProfile : Profile
    {
        public CourseProfile()
        {
            CreateMap<Course, CourseDTO>();
        }
    }
}