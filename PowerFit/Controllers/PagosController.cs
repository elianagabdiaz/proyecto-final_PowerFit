using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PowerFit.Models;

namespace PowerFit.Controllers
{
    [Authorize(Roles = "Administrador,Recepcionista")]
    public class PagosController : Controller
    {
        private readonly PowerFitContext _context;

        public PagosController(PowerFitContext context)
        {
            _context = context;
        }

        // Llena los desplegables de miembros y planes
        private void CargarListas()
        {
            ViewBag.Miembros = new SelectList(_context.Miembros.ToList(), "IdMiembro", "Nombre");
            ViewBag.Planes = new SelectList(_context.Planes.ToList(), "IdPlan", "Nombre");
        }

        // READ: lista de pagos, con el nombre del miembro y del plan
        public IActionResult Index()
        {
            var pagos = _context.Pagos
                .Include(p => p.IdMiembroNavigation)
                .Include(p => p.IdPlanNavigation)
                .OrderByDescending(p => p.FechaPago)
                .ToList();
            return View(pagos);
        }

        // CREATE: formulario con la fecha de hoy
        public IActionResult Create()
        {
            CargarListas();
            var pago = new Pago
            {
                FechaPago = DateOnly.FromDateTime(DateTime.Today)
            };
            return View(pago);
        }

        // CREATE: guarda el pago y calcula monto y vencimiento
        [HttpPost]
        public IActionResult Create([Bind("IdMiembro,IdPlan,FechaPago")] Pago pago)
        {
            ModelState.Remove("IdMiembroNavigation");
            ModelState.Remove("IdPlanNavigation");

            if (!ModelState.IsValid)
            {
                CargarListas();
                return View(pago);
            }

            var plan = _context.Planes.Find(pago.IdPlan);
            if (plan == null) return NotFound();

            pago.Monto = plan.Precio;
            pago.FechaVencimiento = pago.FechaPago.AddDays(plan.DuracionDias);

            _context.Pagos.Add(pago);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // UPDATE (solo Administrador)
        [Authorize(Roles = "Administrador")]
        public IActionResult Edit(int id)
        {
            var pago = _context.Pagos.Find(id);
            if (pago == null) return NotFound();
            CargarListas();
            return View(pago);
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public IActionResult Edit(int id, [Bind("IdPago,IdMiembro,IdPlan,Monto,FechaPago")] Pago pago)
        {
            if (id != pago.IdPago) return NotFound();

            ModelState.Remove("IdMiembroNavigation");
            ModelState.Remove("IdPlanNavigation");

            if (!ModelState.IsValid)
            {
                CargarListas();
                return View(pago);
            }

            var plan = _context.Planes.Find(pago.IdPlan);
            if (plan == null) return NotFound();

            pago.FechaVencimiento = pago.FechaPago.AddDays(plan.DuracionDias);

            _context.Pagos.Update(pago);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // DELETE (solo Administrador)
        [Authorize(Roles = "Administrador")]
        public IActionResult Delete(int id)
        {
            var pago = _context.Pagos
                .Include(p => p.IdMiembroNavigation)
                .Include(p => p.IdPlanNavigation)
                .FirstOrDefault(p => p.IdPago == id);
            if (pago == null) return NotFound();
            return View(pago);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Administrador")]
        public IActionResult DeleteConfirmed(int id)
        {
            var pago = _context.Pagos.Find(id);
            if (pago == null) return NotFound();

            _context.Pagos.Remove(pago);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}