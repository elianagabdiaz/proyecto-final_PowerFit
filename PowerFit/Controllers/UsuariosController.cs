using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PowerFit.Models;

namespace PowerFit.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class UsuariosController : Controller
    {
        private readonly PowerFitContext _context;

        public UsuariosController(PowerFitContext context)
        {
            _context = context;
        }

        // Lista de roles para el desplegable
        private void CargarRoles()
        {
            ViewBag.Roles = new SelectList(new[] { "Administrador", "Recepcionista" });
        }

        // READ
        public IActionResult Index()
        {
            var usuarios = _context.Usuarios.ToList();
            return View(usuarios);
        }

        // CREATE: formulario vacío
        public IActionResult Create()
        {
            CargarRoles();
            return View();
        }

        // CREATE: guarda el usuario nuevo
        [HttpPost]
        public IActionResult Create([Bind("Nombre,Correo,Contrasena,Rol")] Usuario usuario)
        {
            if (_context.Usuarios.Any(u => u.Correo == usuario.Correo))
            {
                ModelState.AddModelError("Correo", "Ya existe un usuario con ese correo.");
            }

            if (!ModelState.IsValid)
            {
                CargarRoles();
                return View(usuario);
            }

            _context.Usuarios.Add(usuario);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // UPDATE: formulario con los datos actuales
        public IActionResult Edit(int id)
        {
            var usuario = _context.Usuarios.Find(id);
            if (usuario == null) return NotFound();
            CargarRoles();
            return View(usuario);
        }

        // UPDATE: guarda los cambios
        [HttpPost]
        public IActionResult Edit(int id, [Bind("IdUsuario,Nombre,Correo,Contrasena,Rol")] Usuario usuario)
        {
            if (id != usuario.IdUsuario) return NotFound();

            if (_context.Usuarios.Any(u => u.Correo == usuario.Correo && u.IdUsuario != usuario.IdUsuario))
            {
                ModelState.AddModelError("Correo", "Ya existe un usuario con ese correo.");
            }

            if (!ModelState.IsValid)
            {
                CargarRoles();
                return View(usuario);
            }

            _context.Usuarios.Update(usuario);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // DELETE: pide confirmación
        public IActionResult Delete(int id)
        {
            var usuario = _context.Usuarios.Find(id);
            if (usuario == null) return NotFound();
            return View(usuario);
        }

        // DELETE: borra el usuario
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var usuario = _context.Usuarios.Find(id);
            if (usuario == null) return NotFound();

            // Evita que el administrador se borre a sí mismo
            if (usuario.Nombre == User.Identity?.Name)
            {
                ViewBag.Error = "No puedes eliminar tu propia cuenta mientras estás conectado.";
                return View(usuario);
            }

            _context.Usuarios.Remove(usuario);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
