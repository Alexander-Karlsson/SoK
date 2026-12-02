using Customers.Infrastructure;
using Customers.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using Customers.Api.Exceptions;

var builder = WebApplication.CreateBuilder(args);


// Infrastructure-lagret via DependencyInjection-klassen i Customers.Infrastructure-projektet
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers()
     .AddJsonOptions(options =>
     {
         options.JsonSerializerOptions.Converters.Add(
             new JsonStringEnumConverter());
     });

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddExceptionHandler<CustomerExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<CustomersDbContext>();

    db.Database.Migrate();

    if (!db.Customers.Any())
    {
        var path = Path.Combine(app.Environment.ContentRootPath,
            "..", "Customers.Infrastructure", "Seed", "SeedCustomers.sql");
        var sql = File.ReadAllText(path);
        db.Database.ExecuteSqlRaw(sql);
    }
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
