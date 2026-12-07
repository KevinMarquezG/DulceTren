
using DulceTren.Domain.Enums;

namespace DulceTren.Domain.Entities;

public class Pedido
{
    public int Id { get; set; }

    public int ClienteId { get; set; }

    public string Tematica { get; set; } = string.Empty;

    public DateTime FechaPedido { get; set; } = DateTime.Now;

    public DateTime FechaEntrega { get; set; }

    public DateTime? FechaEntregaReal { get; set; }

    public EstadoPedido Estado { get; set; } = EstadoPedido.Pendiente;

    public string? Observaciones { get; set; }

    public Cliente Cliente { get; set; } = null!;

    public ICollection<DetallePedido> Detalles { get; set; }
        = new List<DetallePedido>();

    public ICollection<Pago> Pagos { get; set; }
        = new List<Pago>();
}
