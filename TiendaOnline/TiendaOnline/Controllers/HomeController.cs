using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TiendaOnline.Models;
using TiendaOnline.Services;

namespace TiendaOnline.Controllers
{
    public class HomeController : Controller
    {
        private readonly TiendaDataService _data;

        public HomeController(TiendaDataService data)
        {
            _data = data;
        }

        public IActionResult Index()
        {
            ViewBag.Productos = _data.GetAllProductos().Take(5).ToList();
            ViewBag.Usuarios = _data.GetAllUsuarios().Take(5).ToList();
            ViewBag.Pedidos = _data.GetAllPedidos().Take(5).ToList();
            ViewBag.TotalProductos = _data.GetAllProductos().Count;
            ViewBag.TotalUsuarios = _data.GetAllUsuarios().Count;
            ViewBag.TotalPedidos = _data.GetAllPedidos().Count;
            ViewBag.TotalIngresos = _data.GetAllPedidos()
                .Where(p => p.Estado == EstadoPedido.Pagado)
                .Sum(p => p.Total);
            return View();
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
