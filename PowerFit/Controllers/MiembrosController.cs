using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PowerFit.Models;

namespace PowerFit.Controllers
{
    [Authorize(Roles = "Administrador,Recepcionista")]
    public class MiembrosController : Controller
    {
        private readonly PowerFitContext _context;

        public MiembrosController(PowerFitContext context)
        {
            _context = context;
        }

        // READ: lista de miembros
        public IActionResult Index()
        {
            var miembros = _context.Miembros.ToList();
            return View(miembros);
        }

        // CREATE: formulario con la fecha de hoy ya puesta
        public IActionResult Create()
        {
            var miembro = new Miembro
            {
                FechaRegistro = DateOnly.FromDateTime(DateTime.Today)
            };
            return View(miembro);
        }

        // CREATE: guarda el miembro nuevo
        [HttpPost]
        public IActionResult Create([Bind("Nombre,Correo,FechaRegistro")] Miembro miembro)
        {
            if (!ModelState.IsValid)
            {
                return View(miembro);
            }

            _context.Miembros.Add(miembro);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // UPDATE: formulario con los datos actuales
        public IActionResult Edit(int id)
        {
            var miembro = _context.Miembros.Find(id);
            if (miembro == null) return NotFound();
            return View(miembro);
        }

        // UPDATE: guarda los cambios
        [HttpPost]
        public IActionResult Edit(int id, [Bind("IdMiembro,Nombre,Correo,FechaRegistro")] Miembro miembro)
        {
            if (id != miembro.IdMiembro) return NotFound();

            if (!ModelState.IsValid)
            {
                return View(miembro);
            }

            _context.Miembros.Update(miembro);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // DELETE: pide confirmación
        public IActionResult Delete(int id)
        {
            var miembro = _context.Miembros.Find(id);
            if (miembro == null) return NotFound();
            return View(miembro);
        }

        // DELETE: borra el miembro
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var miembro = _context.Miembros.Find(id);
            if (miembro == null) return NotFound();

            try
            {
                _context.Miembros.Remove(miembro);
                _context.SaveChanges();
            }
            catch (DbUpdateException)
            {
                ViewBag.Error = "No se puede eliminar este miembro porque ya tiene pagos registrados.";
                return View(miembro);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}