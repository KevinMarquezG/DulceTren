
namespace DulceTren.Domain.Entities;

public class DetallePedido
{
    public int Id { get; set; }

    public int PedidoId { get; set; }

    public int VarianteProductoId { get; set; }

    // Copia de los datos al momento de realizar el pedido.
    public string NombreProducto { get; set; } = string.Empty;

    public string NombreVariante { get; set; } = string.Empty;

    public int Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal CostoUnitario { get; set; }

    public Pedido Pedido { get; set; } = null!;

    public VarianteProducto VarianteProducto { get; set; } = null!;
}
