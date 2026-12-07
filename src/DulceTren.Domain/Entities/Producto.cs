using DulceTren.Domain.Enums;

namespace DulceTren.Domain.Entities;

public class Producto
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public TipoProducto Tipo { get; set; }

    public string? Descripcion { get; set; }

    public bool Activo { get; set; } = true;

    public DateTime FechaCreacion { get; set; } = DateTime.Now;

    public ICollection<VarianteProducto> Variantes { get; set; }
        = new List<VarianteProducto>();
}