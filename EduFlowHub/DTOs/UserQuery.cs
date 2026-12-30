using System.ComponentModel.DataAnnotations;

namespace EduFlowHub.API.DTOs
{
    public class UserQuery
    {
        [Range(1, 100000)]
        public int Page { get; set; } = 1;

        [Range(1, 100)]
        public int PageSize { get; set; } = 10;
    }
}
