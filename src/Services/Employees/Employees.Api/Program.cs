using Employees.Infrastructure;
using Employees.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<EmployeesDbContext>();

    // Kör migreringar så att tabellerna finns
    db.Database.Migrate();

    // Kör seed-filen bara om det inte finns några anställda
    if (!db.Employees.Any())
    {
        var path = Path.Combine(app.Environment.ContentRootPath,
    "..", "Employees.Infrastructure", "Seed", "SeedEmployees.sql");
        var sql = File.ReadAllText(path);
        db.Database.ExecuteSqlRaw(sql);
    }
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
