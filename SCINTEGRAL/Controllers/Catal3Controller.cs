using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SCINTEGRAL.Datos;
using SCINTEGRAL.ViewModels;

namespace SCINTEGRAL.Controllers
{
    public class Catal3Controller : Controller
    {
        private readonly ApplicationDbContext _context;

        public Catal3Controller(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Catal3
        public async Task<IActionResult> Index(string buscarTermino, int pagina = 1)
        {
            int registrosPorPagina = 20;

            // 1. Consulta base sin ejecutar en SQL Server
            // Nota: Revisa en tu ApplicationDbContext si el scaffold nombró la propiedad como .CATAL3s
            var query = _context.CATAL3s.AsNoTracking();

            // 2. Búsqueda inteligente: Filtra si coincide con el Número de Medidor O con el RPU
            if (!string.IsNullOrEmpty(buscarTermino))
            {
                query = query.Where(c => c.I3_NUMED.Contains(buscarTermino)
                                      || c.I3_RPU.Contains(buscarTermino));
            }

            // 3. Contar totales para la paginación
            int totalRegistros = await query.CountAsync();
            int totalPaginas = (int)Math.Ceiling((double)totalRegistros / registrosPorPagina);

            // 4. Proyección LINQ optimizada (Skip y Take) con los nombres de campos de tu Scaffold
            var datosPaginados = await query
                .Skip((pagina - 1) * registrosPorPagina)
                .Take(registrosPorPagina)
                .Select(c => new Catal3ViewModel
                {
                    I3Numed = c.I3_NUMED,
                    I3Cvmed = c.I3_CVMED,
                    I3Status = c.I3_STATUS,
                    I3Rpu = c.I3_RPU,
                    I3CodigoMed = c.I3_CODIGO_MED,
                    I3CodigoLot = c.I3_CODIGO_LOT,
                    I3Caratulas = c.I3_CARATULAS,
                    I3Multiplicador = c.I3_MULTIPLICADOR,
                    I3ClaveProceso = c.I3_CLAVE_PROCESO,
                    I3SelloMed = c.I3_SELLO_MED
                })
                .ToListAsync();

            // 5. Guardar estados para la vista
            ViewBag.PaginaActual = pagina;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.BuscarTermino = buscarTermino;

            return View(datosPaginados);
        }
    }
}
