using Diplom_Leontiev.Data.Models;
using Microsoft.AspNetCore.Identity;

namespace Diplom_Leontiev.Data;

public class SeedData
{
    public async Task InitializeAsync(ApplicationDbContext context)
    {
        var kvalifications = new List<Kvalification>
        {
            new Kvalification { KvalificationId = 1, KvalificationName = "Администратор" },
            new Kvalification { KvalificationId = 2, KvalificationName = "Работник" },
            new Kvalification { KvalificationId = 3, KvalificationName = "Менеджер" },
            new Kvalification { KvalificationId = 4, KvalificationName = "Главный по смене" },
            new Kvalification { KvalificationId = 5, KvalificationName = "Начальник склада" },
            new Kvalification { KvalificationId = 6, KvalificationName = "Бугалтер" }
        };
        context.Kvalification.AddRange(kvalifications);
        await context.SaveChangesAsync();

        var role1 = new IdentityRole("Admin");
        var role2 = new IdentityRole("Worker");
        var role3 = new IdentityRole("Manager");

        await context.Roles.AddAsync(role1);
        await context.Roles.AddAsync(role2);
        await context.Roles.AddAsync(role3);

        await context.SaveChangesAsync();


        var passwordHasher = new PasswordHasher<ApplicationUser>();

        // Создание первого пользователя (Администратор)
        var user1 = new ApplicationUser
        {
            UserName = "leontev@mail.ru",
            Email = "leontev@mail.ru",
            FullName = "Администратор",
            KvalificationId = 1,
            DateBirth = DateTime.Parse("17.09.2003"),
            Phone = "79999999999",
            NormalizedEmail = "LEONTEV@MAIL.RU",
            NormalizedUserName = "LEONTEV@MAIL.RU",
            LockoutEnabled = true
        };
        user1.PasswordHash = passwordHasher.HashPassword(user1, "Admin1");
        await context.Users.AddAsync(user1);
        await context.UserRoles.AddAsync(new IdentityUserRole<string>
        {
            RoleId = role1.Id,
            UserId = user1.Id
        });

        // Создание второго пользователя (Работник)
        var user2 = new ApplicationUser
        {
            UserName = "worker@mail.ru",
            Email = "worker@mail.ru",
            FullName = "Работник",
            KvalificationId = 2,
            DateBirth = DateTime.Parse("01.01.1990"),
            Phone = "78888888888",
            NormalizedEmail = "WORKER@MAIL.RU",
            NormalizedUserName = "WORKER@MAIL.RU",
            LockoutEnabled = true
        };
        user2.PasswordHash = passwordHasher.HashPassword(user2, "Worker1");
        await context.Users.AddAsync(user2);
        await context.UserRoles.AddAsync(new IdentityUserRole<string>
        {
            RoleId = role2.Id,
            UserId = user2.Id
        });

        // Создание третьего пользователя (Менеджер)
        var user3 = new ApplicationUser
        {
            UserName = "manager@mail.ru",
            Email = "manager@mail.ru",
            FullName = "Менеджер",
            KvalificationId = 3,
            DateBirth = DateTime.Parse("15.05.1985"),
            Phone = "77777777777",
            NormalizedEmail = "MANAGER@MAIL.RU",
            NormalizedUserName = "MANAGER@MAIL.RU",
            LockoutEnabled = true
        };
        user3.PasswordHash = passwordHasher.HashPassword(user3, "Manager1");
        await context.Users.AddAsync(user3);
        await context.UserRoles.AddAsync(new IdentityUserRole<string>
        {
            RoleId = role3.Id,
            UserId = user3.Id
        });
        var providers = new List<Provider>
        {
            new Provider { ID = 1, Name = "Леонтьев Иван", PhoneNumber = "+79599595003" },
            new Provider { ID = 2, Name = "Кузьмин Андрей ", PhoneNumber = "+79599595002" },
            new Provider { ID = 3, Name = "Степанов Александр", PhoneNumber = "+79599595001" },
        };

        context.Providers.AddRange(providers);
        await context.SaveChangesAsync();

        // Now we will add materials
        var materials = new List<Storage>
        {
            new Storage { ID = 1, NameMaterials = "Orion SuperTrax", TimeOfReceipt = DateTime.Now, TypeMaterial = "Шина", Cost = 15000.0, StateOfSale = false, ProviderID = 1 },
            new Storage { ID = 2, NameMaterials = "Orion RaidTime", TimeOfReceipt = DateTime.Now, TypeMaterial = "Шина", Cost = 20000.0, StateOfSale = false, ProviderID = 2 },
            new Storage { ID = 3, NameMaterials = "Orion AllRoad", TimeOfReceipt = DateTime.Now, TypeMaterial = "Шина", Cost = 12000.0, StateOfSale = false, ProviderID = 1 },
            new Storage { ID = 4, NameMaterials = "Orion TurboMag", TimeOfReceipt = DateTime.Now, TypeMaterial = "Шина", Cost = 18000.0, StateOfSale = false, ProviderID = 3 },
            new Storage { ID = 5, NameMaterials = "Orion ExtremeForce", TimeOfReceipt = DateTime.Now, TypeMaterial = "Шина", Cost = 16000.0, StateOfSale = false, ProviderID = 2 },
            new Storage { ID = 6, NameMaterials = "Zenith PrimeRide", TimeOfReceipt = DateTime.Now, TypeMaterial = "Шина", Cost = 14000.0, StateOfSale = false, ProviderID = 1 },
            new Storage { ID = 7, NameMaterials = "Zenith SportTour", TimeOfReceipt = DateTime.Now, TypeMaterial = "Шина", Cost = 19000.0, StateOfSale = false, ProviderID = 3 },
            new Storage { ID = 8, NameMaterials = "Zenith DriveMaster", TimeOfReceipt = DateTime.Now, TypeMaterial = "Шина", Cost = 21000.0, StateOfSale = false, ProviderID = 2 },
            new Storage { ID = 9, NameMaterials = "Zenith HardGrip", TimeOfReceipt = DateTime.Now, TypeMaterial = "Шина", Cost = 13000.0, StateOfSale = false, ProviderID = 3 },
            new Storage { ID = 10, NameMaterials = "Zenith Economic", TimeOfReceipt = DateTime.Now, TypeMaterial = "Шина", Cost = 10000.0, StateOfSale = false, ProviderID = 1 },
        };

        context.Storages.AddRange(materials);
        await context.SaveChangesAsync();
    }
}

