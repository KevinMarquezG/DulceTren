using System;
using System.Windows;
using DulceTren.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

[assembly: ThemeInfo(
    ResourceDictionaryLocation.None,
    ResourceDictionaryLocation.SourceAssembly
)]

namespace DulceTren.Desktop;

public partial class App : System.Windows.Application
{
    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        try
        {
            // Crear el contexto de la base de datos.
            var factory = new DulceTrenDbContextFactory();

            await using var dbContext =
                factory.CreateDbContext(Array.Empty<string>());

            // Crear la base de datos o aplicar migraciones pendientes.
            await dbContext.Database.MigrateAsync();

            // Abrir la ventana principal cuando la base de datos esté lista.
            var ventanaPrincipal = new MainWindow();
            ventanaPrincipal.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"No fue posible iniciar Dulce Tren.\n\n" +
                $"Error: {ex.Message}",
                "Error de inicialización",
                MessageBoxButton.OK,
                MessageBoxImage.Error
            );

            Shutdown(-1);
        }
    }
}
