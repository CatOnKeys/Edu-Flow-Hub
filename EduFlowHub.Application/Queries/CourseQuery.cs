using System.ComponentModel.DataAnnotations;
using EduFlowHub.Domain.Enums;

namespace EduFlowHub.Application.DTOs
{
    public class CourseQuery
    {
        public string? Search {  get; set; }
        [EnumDataType(typeof(CourseCategory))]
        public CourseCategory? Category { get; set; }
        public string? AuthorId { get; set; }
        [Range(1, 100000)]
        public int Page {  get; set; } = 1;
        [Range(1, 100)]
        public int PageSize { get; set; } = 10;
    }
}
