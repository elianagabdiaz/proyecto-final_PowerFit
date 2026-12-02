using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PowerFit.Models;

namespace PowerFit.Controllers
{
    [Authorize(Roles = "Administrador,Recepcionista")]
    public class ReportesController : Controller
    {
        private readonly PowerFitContext _context;

        public ReportesController(PowerFitContext context)
        {
            _context = context;
        }

        // REPORTE 1: miembros con membresía vencida
        public IActionResult Vencidas()
        {
            var hoy = DateOnly.FromDateTime(DateTime.Today);

            // Para cada miembro, su pago más reciente (el de vencimiento más lejano)
            var ultimosPagos = _context.Pagos
                .Include(p => p.IdMiembroNavigation)
                .Include(p => p.IdPlanNavigation)
                .GroupBy(p => p.IdMiembro)
                .Select(g => g.OrderByDescending(p => p.FechaVencimiento).First())
                .ToList();

            // Nos quedamos solo con los que ya vencieron
            var vencidas = ultimosPagos
                .Where(p => p.FechaVencimiento < hoy)
                .OrderBy(p => p.FechaVencimiento)
                .ToList();

            return View(vencidas);
        }

        // REPORTE 2: ingresos agrupados por mes (solo Administrador)
        [Authorize(Roles = "Administrador")]
        public IActionResult Ingresos()
        {
            var ingresos = _context.Pagos
                .GroupBy(p => new { p.FechaPago.Year, p.FechaPago.Month })
                .Select(g => new IngresoMensual
                {
                    Anio = g.Key.Year,
                    Mes = g.Key.Month,
                    Total = g.Sum(p => p.Monto),
                    CantidadPagos = g.Count()
                })
                .OrderByDescending(i => i.Anio)
                .ThenByDescending(i => i.Mes)
                .ToList();

            return View(ingresos);
        }
    }

    // Clase pequeña para llevar los datos del reporte a la vista
    public class IngresoMensual
    {
        public int Anio { get; set; }
        public int Mes { get; set; }
        public decimal Total { get; set; }
        public int CantidadPagos { get; set; }
    }
}