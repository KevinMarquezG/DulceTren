
using DulceTren.Domain.Enums;

namespace DulceTren.Domain.Entities;

public class Pago
{
    public int Id { get; set; }

    public int PedidoId { get; set; }

    public TipoPago Tipo { get; set; }

    public decimal Monto { get; set; }

    public DateTime FechaPago { get; set; } = DateTime.Now;

    public string? Observaciones { get; set; }

    public Pedido Pedido { get; set; } = null!;
}
