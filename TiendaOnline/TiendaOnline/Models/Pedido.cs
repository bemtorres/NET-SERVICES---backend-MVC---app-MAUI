using System.ComponentModel.DataAnnotations;

namespace TiendaOnline.Models
{
    public enum EstadoPedido
    {
        Pendiente,
        Pagado,
        Cancelado
    }

    public class Pedido
    {
        public int Id { get; set; }

        [Required]
        [StringLength(30)]
        public string CodigoPedido { get; set; } = string.Empty;

        [Required]
        public int UsuarioId { get; set; }

        public List<PedidoItem> Items { get; set; } = new();

        public decimal Total { get; set; }

        public decimal Pagado { get; set; }

        public decimal FaltaPorPagar => Total - Pagado;

        public EstadoPedido Estado { get; set; } = EstadoPedido.Pendiente;

        [StringLength(50)]
        public string? NumeroTransaccion { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        public DateTime? FechaPago { get; set; }
    }
}
