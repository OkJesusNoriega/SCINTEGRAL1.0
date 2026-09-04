using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SCINTEGRAL.Datos;
using SCINTEGRAL.ViewModels;

namespace SCINTEGRAL.Controllers
{
    public class Catal5Controller : Controller
    {
        private readonly ApplicationDbContext _context;

        public Catal5Controller(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string buscarTermino, int pagina = 1)
        {
            int registrosPorPagina = 20;

            var query = _context.CATAL5s.AsNoTracking();

            // ==========================================
            // 1. VALIDACIÓN DE RPU CFE
            // ==========================================
            query = query.Where(c =>
                c.i5_rpu.Length == 12 &&
                EF.Functions.Like(
                    c.i5_rpu,
                    "[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]"
                ) &&
                c.i5_rpu.StartsWith("5")
            );

            // ==========================================
            // 2. SI BUSCA UN RPU
            // ==========================================
            if (!string.IsNullOrWhiteSpace(buscarTermino))
            {
                buscarTermino = buscarTermino.Trim();

                query = query.Where(c => c.i5_rpu == buscarTermino);

                // Contamos únicamente los registros del RPU
                int totalRegistros = await query.CountAsync();

                int totalPaginas = (int)Math.Ceiling(
                    (double)totalRegistros / registrosPorPagina);

                if (totalPaginas == 0)
                    totalPaginas = 1;

                var datosPaginados = await query
                    .OrderBy(c => c.i5_rpu)
                    .Skip((pagina - 1) * registrosPorPagina)
                    .Take(registrosPorPagina)
                    .Select(c => new Catal5ViewModel
                    {
                        I5Rpu = c.i5_rpu,
                        I5Ciclo = c.i5_ciclo,
                        I5Division = c.i5_division,
                        I5Zona = c.i5_zona,
                        I5Agencia = c.i5_agencia,
                        I5Poblacion = c.i5_poblacion,
                        I5Ruta = c.i5_ruta,
                        I5Folio = c.i5_folio,
                        I5Status = c.i5_status
                    })
                    .ToListAsync();

                ViewBag.PaginaActual = pagina;
                ViewBag.TotalPaginas = totalPaginas;
                ViewBag.BuscarTermino = buscarTermino;

                return View(datosPaginados);
            }

            // ==========================================
            // 3. SIN RPU NO CONSULTAMOS TODA CATAL5
            // ==========================================
            ViewBag.PaginaActual = 1;
            ViewBag.TotalPaginas = 1;
            ViewBag.BuscarTermino = buscarTermino;

            return View(new List<Catal5ViewModel>());
        }
    }
}