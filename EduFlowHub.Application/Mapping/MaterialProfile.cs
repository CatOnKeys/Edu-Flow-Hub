using AutoMapper;
using EduFlowHub.Application.DTOs;
using EduFlowHub.Domain.Models;

namespace EduFlowHub.Application.Mapping
{
    public class MaterialProfile : Profile
    {
        public MaterialProfile()
        {
            CreateMap<LessonMaterial, MaterialDTO>();
        }
    }
}