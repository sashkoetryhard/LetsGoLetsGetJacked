using Microsoft.AspNetCore.Identity;
namespace LetsGoLetsGetJacked.Data
{
    public class RoleSeeder
    {
        private readonly RoleManager<IdentityRole> roleManager;
        public RoleSeeder(RoleManager<IdentityRole> roleManager)
        {
            this.roleManager = roleManager;
        }
        public async Task SeedRolesAsync()
        {
            string[] roles = {"User", "Administrator"};
            foreach(var role in roles)
            {
                if(!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }
    }
}
