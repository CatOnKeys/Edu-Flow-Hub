namespace Modsen_Edu.DTOs
{
    public class UserDTO
    {
        public required string Id { get; set; }
        public string? UserName { get; set; }
        public IList<string> Roles { get; set; } = new List<string>();
    }
}
