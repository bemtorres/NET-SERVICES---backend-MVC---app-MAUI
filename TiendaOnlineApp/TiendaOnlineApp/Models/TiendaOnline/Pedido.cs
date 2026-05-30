using System.Text.Json.Serialization;

namespace TiendaOnlineApp.Models.TiendaOnline;

public class PedidoResponse
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("codigoPedido")]
    public string CodigoPedido { get; set; } = string.Empty;

    [JsonPropertyName("nombreCliente")]
    public string NombreCliente { get; set; } = string.Empty;

    [JsonPropertyName("items")]
    public List<DetallePedidoResponse> Items { get; set; } = new();

    [JsonPropertyName("total")]
    public decimal Total { get; set; }

    [JsonPropertyName("pagado")]
    public decimal Pagado { get; set; }

    [JsonPropertyName("faltaPorPagar")]
    public decimal FaltaPorPagar { get; set; }

    [JsonPropertyName("estado")]
    public string Estado { get; set; } = string.Empty;

    [JsonPropertyName("numeroTransaccion")]
    public string? NumeroTransaccion { get; set; }

    [JsonPropertyName("fechaCreacion")]
    public DateTime FechaCreacion { get; set; }

    [JsonPropertyName("fechaPago")]
    public DateTime? FechaPago { get; set; }
}

public class DetallePedidoResponse
{
    [JsonPropertyName("codigoProducto")]
    public string CodigoProducto { get; set; } = string.Empty;

    [JsonPropertyName("nombreProducto")]
    public string? NombreProducto { get; set; }

    [JsonPropertyName("precioUnitario")]
    public decimal PrecioUnitario { get; set; }

    [JsonPropertyName("cantidad")]
    public int Cantidad { get; set; }

    [JsonPropertyName("subtotal")]
    public decimal Subtotal { get; set; }
}

public class CrearPedidoRequest
{
    [JsonPropertyName("usuarioId")]
    public int UsuarioId { get; set; }

    [JsonPropertyName("items")]
    public List<ItemPedidoRequest> Items { get; set; } = new();
}

public class ItemPedidoRequest
{
    [JsonPropertyName("codigoProducto")]
    public string CodigoProducto { get; set; } = string.Empty;

    [JsonPropertyName("cantidad")]
    public int Cantidad { get; set; }
}

public class PagarPedidoRequest
{
    [JsonPropertyName("monto")]
    public decimal Monto { get; set; }
}

public class PagoResponse
{
    [JsonPropertyName("codigoPedido")]
    public string CodigoPedido { get; set; } = string.Empty;

    [JsonPropertyName("estado")]
    public string Estado { get; set; } = string.Empty;

    [JsonPropertyName("numeroTransaccion")]
    public string NumeroTransaccion { get; set; } = string.Empty;

    [JsonPropertyName("montoPagado")]
    public decimal MontoPagado { get; set; }

    [JsonPropertyName("totalPedido")]
    public decimal TotalPedido { get; set; }

    [JsonPropertyName("mensaje")]
    public string Mensaje { get; set; } = string.Empty;

    [JsonPropertyName("fechaPago")]
    public DateTime FechaPago { get; set; }
}
