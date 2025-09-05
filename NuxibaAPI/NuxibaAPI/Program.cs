using Microsoft.EntityFrameworkCore;
using NuxibaAPI.Data;

var builder = WebApplication.CreateBuilder(args);

// Configuración SQL Server
builder.Services.AddDbContext<NuxibaContext>(options =>
    options.UseSqlServer("Server=localhost,1433;Database=NuxibaDB;User Id=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True"));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
