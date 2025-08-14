using CurrieTechnologies.Razor.SweetAlert2;
using Microsoft.AspNetCore.Components.WebView.Maui;
using Microsoft.EntityFrameworkCore;
using ProyectoTallerBahena.App.Contracts.Repositories;
using ProyectoTallerBahena.App.Contracts.Services;
using ProyectoTallerBahena.App.Dto;
using ProyectoTallerBahena.App.Repositories;
using ProyectoTallerBahena.App.Services;
using TallerMecanicoBahena.App.Data;
using QuestPDF.Infrastructure; 

namespace ProyectoTallerBahena.App
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            // --- LÍNEA AGREGADA AQUÍ ---
            
            QuestPDF.Settings.License = LicenseType.Community;

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            builder.Services.AddMauiBlazorWebView();
#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
#endif

            // Configuración del DbContext con SQLite
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "taller.db");
            builder.Services.AddDbContext<TallerDbContext>(options =>
                options.UseSqlite($"Data Source={dbPath}"));

            // Repositorios
            builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
            builder.Services.AddScoped<ICarroRepository, CarroRepository>();
            builder.Services.AddScoped<IEmpleadoRepository, EmpleadoRepository>();
            builder.Services.AddScoped<IServicioRepository, ServicioRepository>();
            builder.Services.AddScoped<IProductoRepository, ProductoRepository>();
            builder.Services.AddScoped<IMarcaRepository, MarcaRepository>();
            builder.Services.AddScoped<IRefaccionariaRepository, RefaccionariaRepository>();
            builder.Services.AddScoped<IPagoRepository, PagoRepository>();
            builder.Services.AddScoped<IServicioProductoRepository, ServicioProductoRepository>();

            // Servicios
            builder.Services.AddScoped<IClienteService, ClienteService>();
            builder.Services.AddScoped<ICarroService, CarroService>();
            builder.Services.AddScoped<IEmpleadoService, EmpleadoService>();
            builder.Services.AddScoped<IServicioService, ServicioService>();
            builder.Services.AddScoped<IProductoService, ProductoService>();
            builder.Services.AddScoped<IMarcaService, MarcaService>();
            builder.Services.AddScoped<IRefaccionariaService, RefaccionariaService>();
            builder.Services.AddScoped<IPagoService, PagoService>();
            builder.Services.AddScoped<IServicioProductoService, ServicioProductoService>();
            builder.Services.AddScoped<PdfService>();


            builder.Services.AddSingleton<SeleccionProductoService>();
            builder.Services.AddScoped<ServicioState>();
            builder.Services.AddSweetAlert2();
            var app = builder.Build();

            // ✅ Crear la base de datos SQLite si no existe
            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<TallerDbContext>();
            context.Database.EnsureCreated();

            return app;
        }
    }
}