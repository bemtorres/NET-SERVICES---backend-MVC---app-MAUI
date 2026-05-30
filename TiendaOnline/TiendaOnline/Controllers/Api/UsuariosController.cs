using Microsoft.AspNetCore.Mvc;
using TiendaOnline.Models;
using TiendaOnline.Services;

namespace TiendaOnline.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly TiendaDataService _data;
        private readonly IWebHostEnvironment _env;

        public UsuariosController(TiendaDataService data, IWebHostEnvironment env)
        {
            _data = data;
            _env = env;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Usuario>> GetAll()
        {
            return Ok(_data.GetAllUsuarios());
        }

        [HttpGet("{id}")]
        public ActionResult<Usuario> GetById(int id)
        {
            var usuario = _data.GetUsuarioById(id);
            if (usuario == null) return NotFound();
            return Ok(usuario);
        }

        [HttpPost]
        public async Task<ActionResult<Usuario>> Create([FromForm] Usuario usuario, IFormFile? avatar)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (_data.EmailExists(usuario.Email))
                return Conflict(new { message = "El email ya esta registrado" });

            if (avatar != null)
            {
                usuario.AvatarUrl = await SaveImage(avatar, "avatars");
            }

            var created = _data.AddUsuario(usuario);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] Usuario usuario, IFormFile? avatar)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existing = _data.GetUsuarioById(id);
            if (existing == null) return NotFound();

            if (_data.EmailExists(usuario.Email, id))
                return Conflict(new { message = "El email ya esta registrado" });

            if (avatar != null)
            {
                DeleteImage(existing.AvatarUrl);
                usuario.AvatarUrl = await SaveImage(avatar, "avatars");
            }

            _data.UpdateUsuario(id, usuario);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var usuario = _data.GetUsuarioById(id);
            if (usuario == null) return NotFound();

            DeleteImage(usuario.AvatarUrl);
            _data.DeleteUsuario(id);
            return NoContent();
        }

        private async Task<string> SaveImage(IFormFile file, string subFolder)
        {
            var uploadsDir = Path.Combine(_env.WebRootPath, "uploads", subFolder);
            Directory.CreateDirectory(uploadsDir);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploadsDir, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/uploads/{subFolder}/{fileName}";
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
