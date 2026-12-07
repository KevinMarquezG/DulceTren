namespace DulceTren.Domain.Entities;

public class VarianteProducto
{
    public int Id { get; set; }

    public int ProductoId { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public decimal PrecioVenta { get; set; }

    public decimal CostoUnitario { get; set; }

    public bool Activo { get; set; } = true;

    public Producto Producto { get; set; } = null!;
}