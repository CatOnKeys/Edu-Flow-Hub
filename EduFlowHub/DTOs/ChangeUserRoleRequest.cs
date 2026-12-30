using System.ComponentModel.DataAnnotations;

namespace EduFlowHub.API.DTOs
{
    public class ChangeUserRoleRequest
    {
        [Required]
        public required string Role { get; set; }
    }
}
