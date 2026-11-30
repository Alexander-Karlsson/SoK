using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SoK.Webb.Components;
using SoK.Webb.Components.Account;
using SoK.Webb.Data;
using SoK.Webb.Clients;
using SoK.Webb.Services.Customers;

namespace SoK.Webb;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddRazorComponents()
            .AddInteractiveServerComponents();
        
        builder.Services.AddHttpClient<ICustomerApiClient, CustomerApiClient>(
            client =>
            {
                client.BaseAddress = new Uri(
                    builder.Configuration["ApiSettings:Customers"]
                    ?? throw new InvalidOperationException(
                        "Customers API address is missing."));
            });

        // Add HttpClient services for API clients
        //Invoices
        builder.Services.AddHttpClient<InvoiceApiClient>(client =>
        {
            client.BaseAddress = new Uri(builder.Configuration["ApiUrls:Invoices"]!);
        });
        //Bookings
        builder.Services.AddHttpClient<BookingApiClient>(client =>
        {
            client.BaseAddress = new Uri(builder.Configuration["ApiUrls:Bookings"]!);
        });
        //Employees
        builder.Services.AddHttpClient<EmployeeApiClient>(client =>
        {
            client.BaseAddress = new Uri(builder.Configuration["ApiUrls:Employees"]!);
        });
        //Catalog
        builder.Services.AddHttpClient<CatalogApiClient>(client =>
        {
            client.BaseAddress = new Uri(builder.Configuration["ApiUrls:Bookings"]!);
        });

        //Assignment
        builder.Services.AddHttpClient<AssignmentApiClient>(client =>
        {
            client.BaseAddress = new Uri(builder.Configuration["ApiUrls:Bookings"]!);
        });
        //Payroll
        builder.Services.AddHttpClient<EmployeePayrollApiClient>(client =>
        {
            client.BaseAddress = new Uri(builder.Configuration["ApiUrls:Employees"]!);
        });
        //Absence
        builder.Services.AddHttpClient<AbsenceApiClient>(client =>
        {
            client.BaseAddress = new Uri(builder.Configuration["ApiUrls:Employees"]!);
        });
        //Payslip
        builder.Services.AddHttpClient<PayslipApiClient>(client =>
        {
            client.BaseAddress = new Uri(builder.Configuration["ApiUrls:Employees"]!);
        });

        builder.Services.AddCascadingAuthenticationState();
        builder.Services.AddScoped<IdentityRedirectManager>();
        builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

        builder.Services.AddAuthentication(options =>
            {
                options.DefaultScheme = IdentityConstants.ApplicationScheme;
                options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
            })
            .AddIdentityCookies();

        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));
        builder.Services.AddDatabaseDeveloperPageExceptionFilter();

        builder.Services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.SignIn.RequireConfirmedAccount = true;
                options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
                options.User.AllowedUserNameCharacters += "åÅäÄöÖ";
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddSignInManager()
            .AddDefaultTokenProviders();

        builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();

        var app = builder.Build();

        using (var scope = app.Services.CreateScope())
        {
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            foreach (var role in new[] { "Admin", "Employee", "Customer" })
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }
            
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

            var adminEmail = config["Admin:Email"];
            var adminPassword = config["Admin:Password"];

            if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword)
                && await userManager.FindByEmailAsync(adminEmail) is null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(admin, adminPassword);

                if (result.Succeeded)
                    await userManager.AddToRoleAsync(admin, "Admin");
            }
        }

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseMigrationsEndPoint();
        }
        else
        {
            app.UseExceptionHandler("/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
        app.UseHttpsRedirection();

        app.UseAntiforgery();

        app.MapStaticAssets();
        app.MapRazorComponents<App>()
            .AddInteractiveServerRenderMode();

        // Add additional endpoints required by the Identity /Account Razor components.
        app.MapAdditionalIdentityEndpoints();

        app.Run();
    }
}
