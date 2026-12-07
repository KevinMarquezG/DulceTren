namespace DulceTren.Domain.Entities;

public class Cliente
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string? Telefono { get; set; }

    public string? Direccion { get; set; }

    public string? Observaciones { get; set; }

    public DateTime FechaRegistro { get; set; } = DateTime.Now;

    public ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}