
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DulceTren.Infrastructure.Data;

public class DulceTrenDbContextFactory : IDesignTimeDbContextFactory<DulceTrenDbContext>
{
    public DulceTrenDbContext CreateDbContext(string[] args)
    {
        // Obtener la carpeta local de datos del usuario.
        string carpetaDatos = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "DulceTren"
        );

        // Crear la carpeta si todavía no existe.
        Directory.CreateDirectory(carpetaDatos);

        // Definir la ubicación de la base de datos.
        string rutaBaseDatos = Path.Combine(carpetaDatos, "dulce-tren.db");

        // Configurar SQLite.
        var opciones = new DbContextOptionsBuilder<DulceTrenDbContext>()
            .UseSqlite($"Data Source={rutaBaseDatos}")
            .Options;

        return new DulceTrenDbContext(opciones);
    }
}
