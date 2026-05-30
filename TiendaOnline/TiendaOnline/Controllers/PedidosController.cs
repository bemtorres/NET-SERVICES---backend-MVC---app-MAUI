using Microsoft.AspNetCore.Mvc;
using TiendaOnline.Models;
using TiendaOnline.Services;

namespace TiendaOnline.Controllers
{
    public class PedidosController : Controller
    {
        private readonly TiendaDataService _data;

        public PedidosController(TiendaDataService data)
        {
            _data = data;
        }

        public IActionResult Index()
        {
            var pedidos = _data.GetAllPedidos();
            var responses = pedidos.Select(p =>
            {
                var usuario = _data.GetUsuarioById(p.UsuarioId);
                var nombre = usuario != null ? $"{usuario.Nombre} {usuario.Apellido}" : "Desconocido";
                return _data.MapPedidoResponse(p, nombre)!;
            }).ToList();

            return View(responses);
        }

        public IActionResult Create()
        {
            ViewBag.Productos = _data.GetAllProductos();
            ViewBag.Usuarios = _data.GetAllUsuarios().Where(u => u.Activo).ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CrearPedidoRequest request)
        {
            if (!ModelState.IsValid || request.Items == null || request.Items.Count == 0)
            {
                ViewBag.Productos = _data.GetAllProductos();
                ViewBag.Usuarios = _data.GetAllUsuarios().Where(u => u.Activo).ToList();
                ModelState.AddModelError("", "Debe agregar al menos un producto");
                return View();
            }

            var usuario = _data.GetUsuarioById(request.UsuarioId);
            if (usuario == null)
            {
                ViewBag.Productos = _data.GetAllProductos();
                ViewBag.Usuarios = _data.GetAllUsuarios().Where(u => u.Activo).ToList();
                ModelState.AddModelError("", "Usuario no encontrado");
                return View();
            }

            foreach (var item in request.Items)
            {
                if (!_data.StockSuficiente(item.CodigoProducto, item.Cantidad))
                {
                    var prod = _data.GetProductoByCodigo(item.CodigoProducto);
                    ViewBag.Productos = _data.GetAllProductos();
                    ViewBag.Usuarios = _data.GetAllUsuarios().Where(u => u.Activo).ToList();
                    ModelState.AddModelError("", $"Stock insuficiente para '{prod?.Nombre}'. Disponible: {prod?.Stock}");
                    return View();
                }
            }

            var nombreCliente = $"{usuario.Nombre} {usuario.Apellido}";
            var pedido = _data.CrearPedido(request, nombreCliente);

            TempData["Toast"] = "Pedido creado exitosamente";
            TempData["ToastType"] = "success";
            return RedirectToAction(nameof(Details), new { id = pedido.CodigoPedido });
        }

        public IActionResult Details(string id)
        {
            var pedido = _data.GetPedidoByCodigo(id);
            if (pedido == null) return NotFound();

            var usuario = _data.GetUsuarioById(pedido.UsuarioId);
            var nombreCliente = usuario != null ? $"{usuario.Nombre} {usuario.Apellido}" : "Desconocido";

            var response = _data.MapPedidoResponse(pedido, nombreCliente);
            return View(response);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Pay(string id, decimal monto)
        {
            var pedido = _data.GetPedidoByCodigo(id);
            if (pedido == null) return NotFound();

            if (pedido.Estado == EstadoPedido.Pagado)
            {
                TempData["Toast"] = "Este pedido ya esta pagado completamente";
                TempData["ToastType"] = "error";
                return RedirectToAction(nameof(Details), new { id });
            }

            if (pedido.Estado == EstadoPedido.Cancelado)
            {
                TempData["Toast"] = "Este pedido esta cancelado";
                TempData["ToastType"] = "error";
                return RedirectToAction(nameof(Details), new { id });
            }

            if (monto <= 0)
            {
                TempData["Toast"] = "El monto debe ser mayor a 0";
                TempData["ToastType"] = "error";
                return RedirectToAction(nameof(Details), new { id });
            }

            if (pedido.Pagado + monto > pedido.Total)
            {
                TempData["Toast"] = $"El monto excede el total. Falta pagar: ${pedido.FaltaPorPagar:N2}";
                TempData["ToastType"] = "error";
                return RedirectToAction(nameof(Details), new { id });
            }

            var resultado = _data.PagarPedido(id, monto);
            if (resultado == null)
            {
                TempData["Toast"] = "Error al procesar el pago";
                TempData["ToastType"] = "error";
                return RedirectToAction(nameof(Details), new { id });
            }

            if (pedido.Estado == EstadoPedido.Pagado)
            {
                TempData["Toast"] = $"Pago completo. Transaccion: {pedido.NumeroTransaccion}";
                TempData["ToastType"] = "success";
            }
            else
            {
                TempData["Toast"] = $"Pago de ${monto:N2} registrado. Te falta por pagar: ${pedido.FaltaPorPagar:N2}";
                TempData["ToastType"] = "info";
            }

            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
