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
    .AddSessionState(".AspNetCore.Session.FunkoApp", builder.Configuration["Cache:Redis"]);

builder.Services.AddHealthChecks();

builder.Services
    .AddAppLocalization()
    .AddCaching()
    .AddOutputCacheConfig()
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



//app.UseHttpsRedirection();

if (!app.Configuration.GetValue<bool>(
        "DOTNET_RUNNING_IN_CONTAINER"))
{
    app.UseHttpsRedirection();
}

// Sirve las imágenes subidas en ejecución: MapStaticAssets solo conoce los ficheros del build.
// "no-cache" obliga al navegador a preguntar cada vez, así una imagen borrada no se sigue viendo.
// Va antes de UseRouting: si el enrutador se adelanta, la imagen sale sin esta cabecera.
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = contexto => contexto.Context.Response.Headers.CacheControl = "no-cache"
});

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

// Sondeo de salud: el HEALTHCHECK del Dockerfile pregunta a esta ruta si la aplicación sigue viva.
app.MapHealthChecks("/health");

app.UseAppLocalization();

app.UseResponseCompression();
app.UseOutputCacheConfig();

app.Run();

// Necesario para los tests de integración con WebApplicationFactory.
public partial class Program { }
