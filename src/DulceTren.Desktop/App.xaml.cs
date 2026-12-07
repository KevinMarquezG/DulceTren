
using System;
using System.IO;
using System.Windows;
using DulceTren.Application.Interfaces;
using DulceTren.Infrastructure.Data;
using DulceTren.Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace DulceTren.Desktop;

public partial class App : System.Windows.Application
{
    private IHost? _host;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        try
        {
            // Configurar el contenedor de dependencias.
            _host = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    // Ubicación de la base de datos.
                    string carpetaDatos = Path.Combine(
                        Environment.GetFolderPath(
                            Environment.SpecialFolder.LocalApplicationData),
                        "DulceTren"
                    );

                    Directory.CreateDirectory(carpetaDatos);

                    string rutaBaseDatos = Path.Combine(
                        carpetaDatos,
                        "dulce-tren.db"
                    );

                    // Registrar SQLite.
                    services.AddDbContextFactory<DulceTrenDbContext>(
                        options =>
                            options.UseSqlite($"Data Source={rutaBaseDatos}")
                    );

                    // Registrar repositorios.
                    services.AddTransient<IClienteRepository, ClienteRepository>();

                    // Registrar ventanas.
                    services.AddTransient<MainWindow>();
                })
                .Build();

            await _host.StartAsync();

            // Aplicar migraciones pendientes.
            var factory = _host.Services
                .GetRequiredService<IDbContextFactory<DulceTrenDbContext>>();

            await using var dbContext =
                await factory.CreateDbContextAsync();

            await dbContext.Database.MigrateAsync();

            // Abrir ventana principal.
            var ventanaPrincipal =
                _host.Services.GetRequiredService<MainWindow>();

            MainWindow = ventanaPrincipal;
            ventanaPrincipal.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"No fue posible iniciar Dulce Tren.\n\n{ex.Message}",
                "Error de inicialización",
                MessageBoxButton.OK,
                MessageBoxImage.Error
            );

            Shutdown(-1);
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _host?.Dispose();
        base.OnExit(e);
    }
}
