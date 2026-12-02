using Bookings.Infrastructure;
using Bookings.Application;
using Bookings.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<BookingDbContext>();

    db.Database.Migrate();

    if (!db.Bookings.Any() && !db.Machines.Any() && !db.BusinessServices.Any())
    {
        var path = Path.Combine(app.Environment.ContentRootPath,
            "..", "Bookings.Infrastructure", "Seed", "SeedBookings.sql");
        var sql = File.ReadAllText(path);
        db.Database.ExecuteSqlRaw(sql);
    }
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
