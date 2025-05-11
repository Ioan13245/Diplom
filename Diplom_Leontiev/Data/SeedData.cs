using Diplom_Leontiev.Data.Models;
using Microsoft.AspNetCore.Identity;

namespace Diplom_Leontiev.Data;

public class SeedData 
{
    public async Task InitializeAsync(ApplicationDbContext context)
    {
        var kvalifications = new List<Kvalification>
        {
            new Kvalification { KvalificationId=1, KvalificationName="Администратор" },
            new Kvalification { KvalificationId=2, KvalificationName = "Работник"},
            new Kvalification { KvalificationId=3, KvalificationName = "Менеджер"}
        };
        context.Kvalification.AddRange(kvalifications);


        var role1 = new IdentityRole("Admin");
        var role2 = new IdentityRole("Worker");
        var role3 = new IdentityRole("Manager");

        await context.Roles.AddAsync(role1);

        await context.Roles.AddAsync(role2);

        var user1 = new ApplicationUser       
        {
            UserName = "leontev@mail.ru",
            Email = "leontev@mail.ru",
            FullName = "Администратор",
            RoleId = 1,
            DateBirth = DateTime.Parse("17.09.2003"),
            Phone = "79999999999",
            NormalizedEmail = "LEONTEV@MAIL.RU",
            NormalizedUserName = "LEONTEV@MAIL.RU",
            LockoutEnabled = true
        };

        var passwordHasher = new PasswordHasher<ApplicationUser>();

        user1.PasswordHash = passwordHasher.HashPassword(user1, "Admin1");

        var res = await context.Users.AddAsync(user1);

        var res2 = await context.UserRoles.AddAsync(
            new IdentityUserRole<string>
            {
                RoleId = role1.Id,
                UserId = user1.Id
            }
        );


        await context.SaveChangesAsync();
    }
}
