using FunkoApp.Shared.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services
    .AddRazorPagesWeb()
    .AddDatabase(builder.Configuration)
    .AddServices();

var app = builder.Build();
await app.InitializeDatabaseAsync(app.Environment.IsDevelopment());

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

// Sirve las imágenes subidas en ejecución: MapStaticAssets solo conoce los ficheros del build.
// "no-cache" obliga al navegador a preguntar cada vez, así una imagen borrada no se sigue viendo.
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = contexto => contexto.Context.Response.Headers.CacheControl = "no-cache"
});

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();

// Necesario para los tests de integración con WebApplicationFactory.
public partial class Program { }
