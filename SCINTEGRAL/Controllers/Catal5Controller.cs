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

            if (!string.IsNullOrEmpty(buscarTermino))
            {
                query = query.Where(c => c.i5_rpu == buscarTermino);
            }

            int totalRegistros = await query.CountAsync();

            int totalPaginas = (int)Math.Ceiling(
                (double)totalRegistros / registrosPorPagina);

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
    }
}