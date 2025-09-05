// Tests/ReportsControllerTests.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using NuxibaAPI.Controllers;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace NuxibaAPI.Tests
{
    public class ReportsControllerTests
    {
        [Fact]
        public async Task GetWorkHoursCsv_ReturnsCsvFile()
        {
            // Arrange
            var context = TestHelper.GetDbContextForReports();
            var logger = new LoggerFactory().CreateLogger<ReportsController>();
            var controller = new ReportsController(context, logger);

            // Act
            var result = await controller.GetWorkHoursCsv();

            // Assert
            var fileResult = Assert.IsType<FileContentResult>(result);
            Assert.Equal("text/csv; charset=utf-8", fileResult.ContentType);

            var csv = Encoding.UTF8.GetString(fileResult.FileContents);

            Assert.Contains("Username,FullName,Area,TotalHours,TotalTime", csv);
            // Todos los usuarios creados deben aparecer (admin, user1, user2, user3)
            Assert.Contains("admin", csv);
            Assert.Contains("user1", csv);
            Assert.Contains("user2", csv);
            Assert.Contains("user3", csv);
        }

        [Fact]
        public async Task GetWorkHoursCsv_FilteredByDate_ReturnsFilteredData()
        {
            // Arrange
            var context = TestHelper.GetDbContextForReports();
            var logger = new LoggerFactory().CreateLogger<ReportsController>();
            var controller = new ReportsController(context, logger);

            var from = DateTime.UtcNow.AddDays(-10);
            var to = DateTime.UtcNow.AddDays(1); // incluir hasta ahora

            // Act
            var result = await controller.GetWorkHoursCsv(from, to);

            // Assert
            var fileResult = Assert.IsType<FileContentResult>(result);
            var csv = Encoding.UTF8.GetString(fileResult.FileContents);

            // Debe contener las filas de los usuarios (el controlador devuelve todas las filas,
            // aunque algunos usuarios no tengan sesiones en el rango — entonces TotalHours = 0)
            Assert.Contains("user1", csv); // user1 existe pero sus logins están fuera del rango -> aparecerá con 0 horas
            Assert.Contains("user2", csv); // user2 dentro del rango
            Assert.Contains("user3", csv); // user3 dentro del rango

            // Verificar que user1 tiene TotalHours = 0 en su fila
            var lines = csv.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();
            var user1Line = lines.FirstOrDefault(l => l.StartsWith("user1,"));
            Assert.NotNull(user1Line);
            Assert.Contains(",0,", user1Line); // TotalHours field equals 0
        }
    }
}
