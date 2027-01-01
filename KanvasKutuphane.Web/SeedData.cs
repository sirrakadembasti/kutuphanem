using KanvasKutuphane.Entities;
using Microsoft.AspNetCore.Identity;

namespace KanvasKutuphane.Web
{
    public static class SeedData
    {
        public static async Task EnsureRolesAndAdminAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            foreach (var role in Roles.All)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            var userManager = services.GetRequiredService<UserManager<AppUser>>();
            if ((await userManager.GetUsersInRoleAsync(Roles.Admin)).Count > 0)
                return;

            var configuration = services.GetRequiredService<IConfiguration>();
            var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(SeedData));
            var email = configuration["AdminUser:Email"];
            var password = configuration["AdminUser:Password"];
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                logger.LogWarning("Yönetici hesabı yok. Oluşturmak için AdminUser__Email ve AdminUser__Password ayarlarını verip uygulamayı yeniden başlatın.");
                return;
            }

            var admin = new AppUser { UserName = email, Email = email, EmailConfirmed = true };
            var result = await userManager.CreateAsync(admin, password);
            if (!result.Succeeded)
                throw new InvalidOperationException("Yönetici hesabı oluşturulamadı: " + string.Join(" ", result.Errors.Select(e => e.Description)));
            await userManager.AddToRoleAsync(admin, Roles.Admin);
        }
    }
}
