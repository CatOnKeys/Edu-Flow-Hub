using Microsoft.AspNetCore.Identity;
using System.Reflection.Metadata.Ecma335;

namespace EduFlowHub.Infrastructure.Data
{
    public class RoleInitializer
    {
        private readonly RoleManager<IdentityRole> _role;

        public RoleInitializer(RoleManager<IdentityRole> role)
        {
            _role = role;
        }

        public async Task CreateRolesAsync()
        {
            string[] roles = { "Student", "Teacher", "Admin" };
            foreach(string r in roles)
            {
                if (!await _role.RoleExistsAsync(r))
                {
                    var result = await _role.CreateAsync(new IdentityRole(r));

                    if (!result.Succeeded)
                    {
                        throw new InvalidOperationException($"Не удалось создать роль {r}");
                    }
                }    
            }
        }
    }
}
