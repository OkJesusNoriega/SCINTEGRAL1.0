using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SCINTEGRAL.Datos;
using SCINTEGRAL.Models; // Asegúrate de apuntar a tu entidad RELOCRFOLIO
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

            IQueryable<RELOCRFOLIO> query = _context.RELOCRFOLIOs.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(buscarTermino))
            {
                if (buscarTermino.Length >= 3)
                {
                    query = query.Where(c => c.RRF_RPU.StartsWith(buscarTermino));
                }
            }
            else
            {
                query = query.Take(200); // Protección de rendimiento si no hay búsqueda
            }

            // 1. CALCULAR EL TOTAL DE REGISTROS (Filtrados o limitados a 200)
            int totalRegistros = await query.CountAsync();

            // 2. CALCULAR EL TOTAL DE PÁGINAS (Usando Math.Ceiling para redondear hacia arriba)
            int totalPaginas = (int)Math.Ceiling((double)totalRegistros / registrosPorPagina);

            query = query.OrderBy(c => c.RRF_RPU).ThenByDescending(c => c.RRF_AAAAMM);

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

            // 3. PASAR LOS DATOS CORRECTOS A LA VISTA
            ViewBag.PaginaActual = pagina;
            ViewBag.TotalPaginas = totalPaginas; // Ahora sí irá con el número real
            ViewBag.BuscarTermino = buscarTermino;

            return View(datos);
        }
    }
}