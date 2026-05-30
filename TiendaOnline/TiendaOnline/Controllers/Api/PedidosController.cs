using Microsoft.AspNetCore.Mvc;
using TiendaOnline.Models;
using TiendaOnline.Services;

namespace TiendaOnline.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidosController : ControllerBase
    {
        private readonly TiendaDataService _data;

        public PedidosController(TiendaDataService data)
        {
            _data = data;
        }

        [HttpPost]
        public ActionResult<PedidoResponse> CrearPedido([FromBody] CrearPedidoRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (request.Items == null || request.Items.Count == 0)
                return BadRequest(new { message = "Debe agregar al menos un producto" });

            var usuario = _data.GetUsuarioById(request.UsuarioId);
            if (usuario == null)
                return NotFound(new { message = "Usuario no encontrado" });

            if (!usuario.Activo)
                return BadRequest(new { message = "El usuario esta inactivo" });

            foreach (var item in request.Items)
            {
                var producto = _data.GetProductoByCodigo(item.CodigoProducto);
                if (producto == null)
                    return NotFound(new { message = $"Producto con codigo '{item.CodigoProducto}' no encontrado" });

                if (!_data.StockSuficiente(item.CodigoProducto, item.Cantidad))
                    return BadRequest(new { message = $"Stock insuficiente para '{producto.Nombre}'. Disponible: {producto.Stock}" });
            }

            var nombreCliente = $"{usuario.Nombre} {usuario.Apellido}";
            var pedido = _data.CrearPedido(request, nombreCliente);
            var response = _data.MapPedidoResponse(pedido, nombreCliente);

            return Ok(new
            {
                message = "Pedido creado exitosamente",
                pedido = response,
                faltaPorPagar = pedido.FaltaPorPagar
            });
        }

        [HttpGet("{codigoPedido}")]
        public ActionResult<PedidoResponse> GetPedido(string codigoPedido)
        {
            var pedido = _data.GetPedidoByCodigo(codigoPedido);
            if (pedido == null) return NotFound(new { message = "Pedido no encontrado" });

            var usuario = _data.GetUsuarioById(pedido.UsuarioId);
            var nombreCliente = usuario != null ? $"{usuario.Nombre} {usuario.Apellido}" : "Desconocido";

            return Ok(_data.MapPedidoResponse(pedido, nombreCliente));
        }

        [HttpPost("{codigoPedido}/pagar")]
        public ActionResult<PagoResponse> PagarPedido(string codigoPedido, [FromBody] PagarPedidoRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var pedido = _data.GetPedidoByCodigo(codigoPedido);
            if (pedido == null) return NotFound(new { message = "Pedido no encontrado" });

            if (pedido.Estado == EstadoPedido.Pagado)
                return BadRequest(new { message = "Este pedido ya esta pagado completamente" });

            if (pedido.Estado == EstadoPedido.Cancelado)
                return BadRequest(new { message = "Este pedido esta cancelado" });

            if (request.Monto <= 0)
                return BadRequest(new { message = "El monto debe ser mayor a 0" });

            if (pedido.Pagado + request.Monto > pedido.Total)
                return BadRequest(new { message = $"El monto excede el total. Falta pagar: ${pedido.FaltaPorPagar:N2}" });

            var resultado = _data.PagarPedido(codigoPedido, request.Monto);
            if (resultado == null) return StatusCode(500, new { message = "Error al procesar el pago" });

            return Ok(resultado);
        }

        [HttpGet]
        public ActionResult<List<PedidoResponse>> GetAll()
        {
            var pedidos = _data.GetAllPedidos();
            var responses = pedidos.Select(p =>
            {
                var usuario = _data.GetUsuarioById(p.UsuarioId);
                var nombre = usuario != null ? $"{usuario.Nombre} {usuario.Apellido}" : "Desconocido";
                return _data.MapPedidoResponse(p, nombre)!;
            }).ToList();

            return Ok(responses);
        }
    }
}
