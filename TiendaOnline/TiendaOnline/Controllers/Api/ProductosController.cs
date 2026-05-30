using Microsoft.AspNetCore.Mvc;
using TiendaOnline.Models;
using TiendaOnline.Services;

namespace TiendaOnline.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly TiendaDataService _data;
        private readonly IWebHostEnvironment _env;

        public ProductosController(TiendaDataService data, IWebHostEnvironment env)
        {
            _data = data;
            _env = env;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Producto>> GetAll()
        {
            return Ok(_data.GetAllProductos());
        }

        [HttpGet("{id}")]
        public ActionResult<Producto> GetById(int id)
        {
            var producto = _data.GetProductoById(id);
            if (producto == null) return NotFound();
            return Ok(producto);
        }

        [HttpPost]
        public async Task<ActionResult<Producto>> Create([FromForm] Producto producto, IFormFile? imagen)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (imagen != null)
            {
                producto.ImagenUrl = await SaveImage(imagen);
            }

            var created = _data.AddProducto(producto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] Producto producto, IFormFile? imagen)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existing = _data.GetProductoById(id);
            if (existing == null) return NotFound();

            if (imagen != null)
            {
                DeleteImage(existing.ImagenUrl);
                producto.ImagenUrl = await SaveImage(imagen);
            }

            _data.UpdateProducto(id, producto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var producto = _data.GetProductoById(id);
            if (producto == null) return NotFound();

            DeleteImage(producto.ImagenUrl);
            _data.DeleteProducto(id);
            return NoContent();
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
            {
                System.IO.File.Delete(filePath);
            }
        }
    }
}
