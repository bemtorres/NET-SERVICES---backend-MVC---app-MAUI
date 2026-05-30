using System.ComponentModel.DataAnnotations;

namespace TiendaOnline.Models
{
    public class PedidoItem
    {
        public int Id { get; set; }

        public int PedidoId { get; set; }

        [Required]
        [StringLength(20)]
        public string CodigoProducto { get; set; } = string.Empty;

        public string? NombreProducto { get; set; }

        public decimal PrecioUnitario { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Cantidad { get; set; }

        public decimal Subtotal => PrecioUnitario * Cantidad;
    }
}
