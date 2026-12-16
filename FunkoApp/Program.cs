using FunkoApp.Data;
using FunkoApp.Shared.Data;
using FunkoApp.Shared.Infrastructure;
using FunkoApp.Shared.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services
    .AddRazorPagesWeb()
    .AddDatabase(builder.Configuration)
    .AddServices()
    .AddSessionState(".AspNetCore.Session.FunkoApp");

builder.Services
    .AddAppLocalization()
    .AddCaching()
    .AddResponseCaching()
    .AddOutputCache()
    .AddResponseCompressionCofig();

builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
    {
        options.Password.RequiredLength = 4;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Lockout.MaxFailedAccessAttempts = 3;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(1);
        options.User.RequireUniqueEmail = true;
        
    })
    .AddEntityFrameworkStores<FunkoDbContext>()
    .AddDefaultTokenProviders();



var app = builder.Build();
await app.InitializeDatabaseAsync(app.Environment.IsDevelopment());

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}



app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();


app.UseHttpsRedirection();

// Sirve los ficheros subidos en ejecución (wwwroot/uploads): MapStaticAssets solo conoce los del build.
app.UseStaticFiles();

app.UseRouting();
app.UseSession();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.UseAppLocalization();

app.UseResponseCompression();
app.UseOutputCacheConfig();

app.Run();

// Necesario para los tests de integración con WebApplicationFactory.
public partial class Program { }
