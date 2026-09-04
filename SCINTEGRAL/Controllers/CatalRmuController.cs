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
    public class CatalRmuController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CatalRmuController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string buscarTermino, int pagina = 1)
        {
            int registrosPorPagina = 20;

            IQueryable<CATALRMU> query = _context.CATALRMUs
                .AsNoTracking()
                .Where(c =>
                    c.RPU.Length == 12 &&
                    EF.Functions.Like(
                        c.RPU,
                        "[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]"
                    ) &&
                    c.RPU.StartsWith("5") &&

                    // Mes válido: posiciones 6 y 7
                    new[] { "01", "02", "03", "04", "05", "06",
                            "07", "08", "09", "10", "11", "12" }
                        .Contains(c.RPU.Substring(5, 2))
                );

            if (!string.IsNullOrWhiteSpace(buscarTermino))
            {
                if (buscarTermino.Length >= 3)
                {
                    query = query.Where(c =>
                        c.RPU.StartsWith(buscarTermino));
                }
            }
            else
            {
                query = query.Take(200);
            }

            int totalRegistros = await query.CountAsync();

            int totalPaginas = (int)Math.Ceiling(
                (double)totalRegistros / registrosPorPagina);

            query = query
                .OrderBy(c => c.RPU)
                .ThenByDescending(c => c.FECHA);

            var datos = await query
                .Skip((pagina - 1) * registrosPorPagina)
                .Take(registrosPorPagina)
                .Select(c => new CatalRmuViewModel
                {
                    RPU = c.RPU,
                    CODIGO_POSTAL = c.CODIGO_POSTAL,
                    FECHA = c.FECHA,
                    FOLIO = c.FOLIO,
                    SUMINISTRADOR = c.SUMINISTRADOR,
                    CURP = c.CURP
                })
                .ToListAsync();

            ViewBag.PaginaActual = pagina;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.BuscarTermino = buscarTermino;

            return View(datos);
        }
    }
}