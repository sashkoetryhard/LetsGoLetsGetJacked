using Microsoft.AspNetCore.Identity;
namespace LetsGoLetsGetJacked.Data
{
    public class AdminSeeder
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IConfiguration configuration;
        public AdminSeeder(UserManager<ApplicationUser> userManager, IConfiguration configuration)
        {
            this.userManager = userManager;
            this.configuration = configuration;
        }
        public async Task SeedAdminAsync()
        {
            var email = configuration["AdminUser:Email"];
            var password = configuration["AdminUser:Password"];
            if(string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password)) throw new InvalidOperationException("Administrator credentials are not configured.");
            var admin = await userManager.FindByEmailAsync(email);
            if(admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(admin, password);
                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(string.Join(", ", result.Errors.Select(d => d.Description)));
                }
            }
            if(!await userManager.IsInRoleAsync(admin, "Administrator"))
            {
                await userManager.AddToRoleAsync(admin, "Administrator");
            }
        }
    }
}