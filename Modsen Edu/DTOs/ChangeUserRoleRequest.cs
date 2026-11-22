using System.ComponentModel.DataAnnotations;

namespace Modsen_Edu.DTOs
{
    public class ChangeUserRoleRequest
    {
        [Required]
        public required string Role { get; set; }
    }
}
