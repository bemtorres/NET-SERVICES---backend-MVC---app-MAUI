using Microsoft.AspNetCore.Mvc;
using TiendaOnline.Models;
using TiendaOnline.Services;

namespace TiendaOnline.Controllers
{
    public class ProductosController : Controller
    {
        private readonly TiendaDataService _data;
        private readonly IWebHostEnvironment _env;

        public ProductosController(TiendaDataService data, IWebHostEnvironment env)
        {
            _data = data;
            _env = env;
        }

        public IActionResult Index()
        {
            var productos = _data.GetAllProductos();
            return View(productos);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Producto producto, IFormFile? imagen)
        {
            if (!ModelState.IsValid) return View(producto);

            if (imagen != null)
                producto.ImagenUrl = await SaveImage(imagen);

            _data.AddProducto(producto);
            TempData["Toast"] = "Producto creado exitosamente";
            TempData["ToastType"] = "success";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var producto = _data.GetProductoById(id);
            if (producto == null) return NotFound();
            return View(producto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Producto producto, IFormFile? imagen)
        {
            var existing = _data.GetProductoById(id);
            if (existing == null) return NotFound();

            producto.Codigo = existing.Codigo;
            ModelState.Remove("Codigo");

            if (!ModelState.IsValid) return View(producto);

            if (imagen != null)
            {
                DeleteImage(existing.ImagenUrl);
                producto.ImagenUrl = await SaveImage(imagen);
            }
            else
            {
                producto.ImagenUrl = existing.ImagenUrl;
            }

            _data.UpdateProducto(id, producto);
            TempData["Toast"] = "Producto actualizado exitosamente";
            TempData["ToastType"] = "success";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Details(int id)
        {
            var producto = _data.GetProductoById(id);
            if (producto == null) return NotFound();
            return View(producto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var producto = _data.GetProductoById(id);
            if (producto == null) return NotFound();

            DeleteImage(producto.ImagenUrl);
            _data.DeleteProducto(id);
            TempData["Toast"] = "Producto eliminado exitosamente";
            TempData["ToastType"] = "success";
            return RedirectToAction(nameof(Index));
        }

        private async Task<string> SaveImage(IFormFile file)
        {
            var uploadsDir = Path.Combine(_env.WebRootPath, "uploads", "productos");
            Directory.CreateDirectory(uploadsDir);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploadsDir, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/uploads/productos/{fileName}";
        }

        private void DeleteImage(string? imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl)) return;

            var filePath = Path.Combine(_env.WebRootPath, imageUrl.TrimStart('/'));
            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);
        }
    }
}
