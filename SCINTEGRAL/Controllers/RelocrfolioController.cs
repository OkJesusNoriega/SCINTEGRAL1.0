using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SCINTEGRAL.Datos;
using SCINTEGRAL.Models;
using SCINTEGRAL.ViewModels;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SCINTEGRAL.Controllers
{
    public class RelocrfolioController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RelocrfolioController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string buscarTermino, int pagina = 1)
        {
            int registrosPorPagina = 20;

            IQueryable<RELOCRFOLIO> query = _context.RELOCRFOLIOs
            .AsNoTracking()
            .Where(c =>
              c.RRF_RPU.Length == 12 &&
              EF.Functions.Like(
              c.RRF_RPU,
                "[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]"
               ) &&
              c.RRF_RPU.StartsWith("5") &&

             // Mes válido: posiciones 6 y 7
              new[] { "01", "02", "03", "04", "05", "06",
                "07", "08", "09", "10", "11", "12" }
                .Contains(c.RRF_RPU.Substring(5, 2))
              );

            if (!string.IsNullOrWhiteSpace(buscarTermino))
            {
                if (buscarTermino.Length >= 3)
                {
                    query = query.Where(c =>
                        c.RRF_RPU.StartsWith(buscarTermino));
                }
            }
            else
            {
                query = query.Take(200);
            }

            // Calcular total de registros
            int totalRegistros = await query.CountAsync();

            // Calcular total de páginas
            int totalPaginas = (int)Math.Ceiling(
                (double)totalRegistros / registrosPorPagina);

            query = query
                .OrderBy(c => c.RRF_RPU)
                .ThenByDescending(c => c.RRF_AAAAMM);

            var datos = await query
                .Skip((pagina - 1) * registrosPorPagina)
                .Take(registrosPorPagina)
                .Select(c => new RelocrfolioViewModel
                {
                    RRF_RPU = c.RRF_RPU,
                    RRF_AAAAMM = c.RRF_AAAAMM,
                    RRF_TIPO = c.RRF_TIPO,
                    RRF_DIGITO = c.RRF_DIGITO,
                    RRF_FOLIO = c.RRF_FOLIO,
                    RRF_SERIE = c.RRF_SERIE,
                    RRF_ESTATUS = c.RRF_ESTATUS,
                    RRF_FECHAHORA = c.RRF_FECHAHORA,
                    RRF_UID = c.RRF_UID
                })
                .ToListAsync();

            ViewBag.PaginaActual = pagina;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.BuscarTermino = buscarTermino;

            return View(datos);
        }
    }
}