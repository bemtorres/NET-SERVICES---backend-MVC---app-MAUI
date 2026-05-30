using System.ComponentModel.DataAnnotations;

namespace TiendaOnline.Models
{
    public class CrearPedidoRequest
    {
        [Required]
        public int UsuarioId { get; set; }

        [Required]
        [MinLength(1)]
        public List<ItemPedidoRequest> Items { get; set; } = new();
    }

    public class ItemPedidoRequest
    {
        [Required]
        [StringLength(20)]
        public string CodigoProducto { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue)]
        public int Cantidad { get; set; }
    }

    public class PagarPedidoRequest
    {
        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Monto { get; set; }
    }

    public class PedidoResponse
    {
        public int Id { get; set; }
        public string CodigoPedido { get; set; } = string.Empty;
        public string NombreCliente { get; set; } = string.Empty;
        public List<DetallePedidoResponse> Items { get; set; } = new();
        public decimal Total { get; set; }
        public decimal Pagado { get; set; }
        public decimal FaltaPorPagar { get; set; }
        public string Estado { get; set; } = string.Empty;
        public string? NumeroTransaccion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaPago { get; set; }
    }

    public class DetallePedidoResponse
    {
        public string CodigoProducto { get; set; } = string.Empty;
        public string NombreProducto { get; set; } = string.Empty;
        public decimal PrecioUnitario { get; set; }
        public int Cantidad { get; set; }
        public decimal Subtotal { get; set; }
    }

    public class PagoResponse
    {
        public string CodigoPedido { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string NumeroTransaccion { get; set; } = string.Empty;
        public decimal MontoPagado { get; set; }
        public decimal TotalPedido { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public DateTime FechaPago { get; set; }
    }
}
