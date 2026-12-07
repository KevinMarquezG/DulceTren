
using DulceTren.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DulceTren.Infrastructure.Data;

public class DulceTrenDbContext : DbContext
{
    public DulceTrenDbContext(DbContextOptions<DulceTrenDbContext> options)
        : base(options)
    {
    }

    // Tablas de la base de datos
    public DbSet<Cliente> Clientes => Set<Cliente>();

    public DbSet<Producto> Productos => Set<Producto>();

    public DbSet<VarianteProducto> VariantesProducto =>
        Set<VarianteProducto>();

    public DbSet<Pedido> Pedidos => Set<Pedido>();

    public DbSet<DetallePedido> DetallesPedido =>
        Set<DetallePedido>();

    public DbSet<Pago> Pagos => Set<Pago>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // CLIENTES
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.Property(c => c.Nombre)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(c => c.Telefono)
                .HasMaxLength(20);

            entity.Property(c => c.Direccion)
                .HasMaxLength(250);

            entity.Property(c => c.Observaciones)
                .HasMaxLength(500);
        });

        // PRODUCTOS
        modelBuilder.Entity<Producto>(entity =>
        {
            entity.Property(p => p.Nombre)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(p => p.Tipo)
                .HasConversion<int>();

            entity.HasMany(p => p.Variantes)
                .WithOne(v => v.Producto)
                .HasForeignKey(v => v.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // VARIANTES
        modelBuilder.Entity<VarianteProducto>(entity =>
        {
            entity.Property(v => v.Nombre)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(v => v.PrecioVenta)
                .HasPrecision(12, 2);

            entity.Property(v => v.CostoUnitario)
                .HasPrecision(12, 2);

            entity.HasIndex(v => new { v.ProductoId, v.Nombre })
                .IsUnique();

            entity.ToTable(t =>
                t.HasCheckConstraint(
                    "CK_Variante_Precio",
                    "PrecioVenta >= 0 AND CostoUnitario >= 0"
                ));
        });

        // PEDIDOS
        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.Property(p => p.Tematica)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(p => p.Estado)
                .HasConversion<int>();

            entity.Property(p => p.Observaciones)
                .HasMaxLength(500);

            entity.HasOne(p => p.Cliente)
                .WithMany(c => c.Pedidos)
                .HasForeignKey(p => p.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(p => p.Detalles)
                .WithOne(d => d.Pedido)
                .HasForeignKey(d => d.PedidoId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(p => p.Pagos)
                .WithOne(p => p.Pedido)
                .HasForeignKey(p => p.PedidoId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(p => p.FechaEntrega);

            entity.HasIndex(p => p.Estado);
        });

        // DETALLES DEL PEDIDO
        modelBuilder.Entity<DetallePedido>(entity =>
        {
            entity.Property(d => d.NombreProducto)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(d => d.NombreVariante)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(d => d.PrecioUnitario)
                .HasPrecision(12, 2);

            entity.Property(d => d.CostoUnitario)
                .HasPrecision(12, 2);

            entity.HasOne(d => d.VarianteProducto)
                .WithMany()
                .HasForeignKey(d => d.VarianteProductoId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.ToTable(t =>
                t.HasCheckConstraint(
                    "CK_Detalle_Cantidad",
                    "Cantidad > 0"
                ));

            entity.ToTable(t =>
                t.HasCheckConstraint(
                    "CK_Detalle_Precios",
                    "PrecioUnitario >= 0 AND CostoUnitario >= 0"
                ));
        });

        // PAGOS
        modelBuilder.Entity<Pago>(entity =>
        {
            entity.Property(p => p.Tipo)
                .HasConversion<int>();

            entity.Property(p => p.Monto)
                .HasPrecision(12, 2);

            entity.Property(p => p.Observaciones)
                .HasMaxLength(500);

            entity.ToTable(t =>
                t.HasCheckConstraint(
                    "CK_Pago_Monto",
                    "Monto > 0"
                ));

            entity.HasIndex(p => p.FechaPago);
        });
    }
}
