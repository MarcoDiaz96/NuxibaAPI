using Xunit;
using NuxibaAPI.Controllers;
using NuxibaAPI.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace NuxibaAPI.Tests
{
    public class LoginsControllerTests
    {
        [Fact]
        public async Task Create_Login_Success()
        {
            // Arrange
            var context = TestHelper.GetDbContext();
            var controller = new LoginsController(context);

            var newLogin = new Login
            {
                User_id = 1,  // coincide con usuario creado en TestHelper
                Extension = 102,
                TipoMov = 1,
                Fecha = DateTime.Now
            };

            // Act
            var result = await controller.Create(newLogin);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            var returnValue = Assert.IsType<Login>(createdResult.Value);
            Assert.Equal(1, returnValue.User_id);
        }

        [Fact]
        public async Task Create_Login_Fails_WhenUserNotExists()
        {
            // Arrange
            var context = TestHelper.GetDbContext();
            var controller = new LoginsController(context);

            var newLogin = new Login
            {
                User_id = 999, // usuario no existe
                Extension = 103,
                TipoMov = 1,
                Fecha = DateTime.Now
            };

            // Act
            var result = await controller.Create(newLogin);

            // Assert
            var badResult = Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task Create_Login_Fails_WhenAlreadyLoggedIn()
        {
            // Arrange
            var context = TestHelper.GetDbContext();
            var controller = new LoginsController(context);

            // agregar login previo
            context.Logins.Add(new Login
            {
                Id = 1,
                User_id = 1,
                Extension = 101,
                TipoMov = 1, // login anterior
                Fecha = DateTime.Now.AddMinutes(-10)
            });
            context.SaveChanges();

            var newLogin = new Login
            {
                User_id = 1,
                Extension = 102,
                TipoMov = 1,
                Fecha = DateTime.Now
            };

            // Act
            var result = await controller.Create(newLogin);

            // Assert
            var badResult = Assert.IsType<BadRequestObjectResult>(result);
        }
    }
}
