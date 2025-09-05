// Tests/TestHelper.cs
using Microsoft.EntityFrameworkCore;
using NuxibaAPI.Data;
using NuxibaAPI.Models;

namespace NuxibaAPI.Tests
{
    public static class TestHelper
    {
        // Contexto básico (para LoginController tests)
        public static NuxibaContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<NuxibaContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var context = new NuxibaContext(options);

            context.Users.Add(new User
            {
                User_id = 1,
                Login = "admin",
                Nombres = "Admin",
                ApellidoPaterno = "Administrator",
                ApellidoMaterno = "",
                Password = "12345",
                TipoUser_id = 2,
                Status = 1,
                fCreate = DateTime.UtcNow,
                IDArea = 1,
                LastLoginAttempt = null
            });

            context.SaveChanges();
            return context;
        }

        // Contexto con usuarios, áreas y logins para Reports/CSV tests
        public static NuxibaContext GetDbContextForReports()
        {
            var options = new DbContextOptionsBuilder<NuxibaContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var context = new NuxibaContext(options);

            // Áreas
            context.Areas.AddRange(
                new Area { IDArea = 1, AreaName = "Default" },
                new Area { IDArea = 2, AreaName = "Recursos Humanos" }
            );

            // Usuarios: admin + user1 (fuera rango) + user2 + user3 (dentro rango)
            context.Users.AddRange(
                new User
                {
                    User_id = 1,
                    Login = "admin",
                    Nombres = "Admin",
                    ApellidoPaterno = "Administrator",
                    ApellidoMaterno = "",
                    Password = "12345",
                    TipoUser_id = 2,
                    Status = 1,
                    fCreate = DateTime.UtcNow,
                    IDArea = 1
                },
                new User
                {
                    User_id = 2,
                    Login = "user1",
                    Nombres = "Usuario",
                    ApellidoPaterno = "Uno",
                    ApellidoMaterno = "",
                    Password = "12345",
                    TipoUser_id = 1,
                    Status = 1,
                    fCreate = DateTime.UtcNow,
                    IDArea = 1
                },
                new User
                {
                    User_id = 3,
                    Login = "user2",
                    Nombres = "Usuario",
                    ApellidoPaterno = "Dos",
                    ApellidoMaterno = "",
                    Password = "12345",
                    TipoUser_id = 1,
                    Status = 1,
                    fCreate = DateTime.UtcNow,
                    IDArea = 2
                },
                new User
                {
                    User_id = 4,
                    Login = "user3",
                    Nombres = "Usuario",
                    ApellidoPaterno = "Tres",
                    ApellidoMaterno = "",
                    Password = "12345",
                    TipoUser_id = 1,
                    Status = 1,
                    fCreate = DateTime.UtcNow,
                    IDArea = 1
                }
            );

            var now = DateTime.UtcNow;

            // Logins y logouts:
            // user1 -> fuera del rango (now - 20d)
            // user2 -> dentro del rango (now - 5d)
            // user3 -> dentro del rango (now - 2d)
            context.Logins.AddRange(
                new Login { User_id = 2, TipoMov = 1, Fecha = now.AddDays(-20) },
                new Login { User_id = 2, TipoMov = 0, Fecha = now.AddDays(-20).AddHours(8) },

                new Login { User_id = 3, TipoMov = 1, Fecha = now.AddDays(-5) },
                new Login { User_id = 3, TipoMov = 0, Fecha = now.AddDays(-5).AddHours(7) },

                new Login { User_id = 4, TipoMov = 1, Fecha = now.AddDays(-2) },
                new Login { User_id = 4, TipoMov = 0, Fecha = now.AddDays(-2).AddHours(6) }
            );

            context.SaveChanges();
            return context;
        }
    }
}
