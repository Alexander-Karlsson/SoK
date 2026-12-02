using Invoices.Infrastructure;
using Invoices.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(
        new JsonStringEnumConverter());
});

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<InvoiceDbContext>();

    db.Database.Migrate();

    if (!db.Invoices.Any())
    {
        var path = Path.Combine(app.Environment.ContentRootPath,
            "..", "Invoices.Infrastructure", "Seed", "SeedInvoices.sql");
        var sql = File.ReadAllText(path);
        db.Database.ExecuteSqlRaw(sql);
    }
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
