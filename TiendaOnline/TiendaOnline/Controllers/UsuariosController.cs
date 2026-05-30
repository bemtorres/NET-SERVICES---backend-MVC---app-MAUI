using Microsoft.AspNetCore.Mvc;
using TiendaOnline.Models;
using TiendaOnline.Services;

namespace TiendaOnline.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly TiendaDataService _data;
        private readonly IWebHostEnvironment _env;

        public UsuariosController(TiendaDataService data, IWebHostEnvironment env)
        {
            _data = data;
            _env = env;
        }

        public IActionResult Index()
        {
            var usuarios = _data.GetAllUsuarios();
            return View(usuarios);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Usuario usuario, IFormFile? avatar)
        {
            if (!ModelState.IsValid) return View(usuario);

            if (_data.EmailExists(usuario.Email))
            {
                ModelState.AddModelError("Email", "El email ya esta registrado");
                return View(usuario);
            }

            if (avatar != null)
                usuario.AvatarUrl = await SaveImage(avatar, "avatars");

            _data.AddUsuario(usuario);
            TempData["Toast"] = "Usuario creado exitosamente";
            TempData["ToastType"] = "success";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var usuario = _data.GetUsuarioById(id);
            if (usuario == null) return NotFound();
            return View(usuario);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Usuario usuario, IFormFile? avatar)
        {
            var existing = _data.GetUsuarioById(id);
            if (existing == null) return NotFound();

            if (!ModelState.IsValid) return View(usuario);

            if (_data.EmailExists(usuario.Email, id))
            {
                ModelState.AddModelError("Email", "El email ya esta registrado");
                return View(usuario);
            }

            if (avatar != null)
            {
                DeleteImage(existing.AvatarUrl);
                usuario.AvatarUrl = await SaveImage(avatar, "avatars");
            }
            else
            {
                usuario.AvatarUrl = existing.AvatarUrl;
            }

            _data.UpdateUsuario(id, usuario);
            TempData["Toast"] = "Usuario actualizado exitosamente";
            TempData["ToastType"] = "success";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var usuario = _data.GetUsuarioById(id);
            if (usuario == null) return NotFound();

            DeleteImage(usuario.AvatarUrl);
            _data.DeleteUsuario(id);
            TempData["Toast"] = "Usuario eliminado exitosamente";
            TempData["ToastType"] = "success";
            return RedirectToAction(nameof(Index));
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
                System.IO.File.Delete(filePath);
        }
    }
}
