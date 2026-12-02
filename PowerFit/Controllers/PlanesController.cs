using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PowerFit.Models;

namespace PowerFit.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class PlanesController : Controller
    {
        private readonly PowerFitContext _context;

        public PlanesController(PowerFitContext context)
        {
            _context = context;
        }

        // READ: lista de planes
        public IActionResult Index()
        {
            var planes = _context.Planes.ToList();
            return View(planes);
        }

        // CREATE: muestra el formulario vacío
        public IActionResult Create()
        {
            return View();
        }

        // CREATE: guarda el plan nuevo
        [HttpPost]
        public IActionResult Create([Bind("Nombre,Precio,DuracionDias")] Plan plan)
        {
            if (!ModelState.IsValid)
            {
                return View(plan);
            }

            _context.Planes.Add(plan);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // UPDATE: muestra el formulario con los datos actuales
        public IActionResult Edit(int id)
        {
            var plan = _context.Planes.Find(id);
            if (plan == null) return NotFound();
            return View(plan);
        }

        // UPDATE: guarda los cambios
        [HttpPost]
        public IActionResult Edit(int id, [Bind("IdPlan,Nombre,Precio,DuracionDias")] Plan plan)
        {
            if (id != plan.IdPlan) return NotFound();

            if (!ModelState.IsValid)
            {
                return View(plan);
            }

            _context.Planes.Update(plan);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // DELETE: pide confirmación
        public IActionResult Delete(int id)
        {
            var plan = _context.Planes.Find(id);
            if (plan == null) return NotFound();
            return View(plan);
        }

        // DELETE: borra el plan
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var plan = _context.Planes.Find(id);
            if (plan == null) return NotFound();

            try
            {
                _context.Planes.Remove(plan);
                _context.SaveChanges();
            }
            catch (DbUpdateException)
            {
                ViewBag.Error = "No se puede eliminar este plan porque ya tiene pagos registrados.";
                return View(plan);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}