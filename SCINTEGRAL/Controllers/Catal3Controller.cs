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

            // ==========================================
            // 1. CONSULTA BASE
            // ==========================================
            var query = _context.CATAL3s.AsNoTracking();

            // ==========================================
            // 2. VALIDACIÓN DE RPU CFE
            // ==========================================
            query = query.Where(c =>
                c.I3_RPU.Length == 12 &&

                EF.Functions.Like(
                    c.I3_RPU,
                    "[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]"
                ) &&

                // La agencia debe iniciar con 5
                c.I3_RPU.StartsWith("5") &&

                // Mes de contrato: posiciones 6 y 7
                string.Compare(c.I3_RPU.Substring(5, 2), "01") >= 0 &&
                string.Compare(c.I3_RPU.Substring(5, 2), "12") <= 0
            );

            // ==========================================
            // 3. BÚSQUEDA POR MEDIDOR O RPU
            // ==========================================
            if (!string.IsNullOrEmpty(buscarTermino))
            {
                query = query.Where(c =>
                    c.I3_NUMED.Contains(buscarTermino.Trim()) ||
                    c.I3_RPU.Contains(buscarTermino.Trim()));
            }

            // ==========================================
            // 4. CONTAR TOTALES
            // ==========================================
            int totalRegistros = await query.CountAsync();

            int totalPaginas =
                (int)Math.Ceiling(
                    (double)totalRegistros / registrosPorPagina
                );

            // ==========================================
            // 5. PAGINACIÓN Y PROYECCIÓN
            // ==========================================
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

            // ==========================================
            // 6. DATOS PARA LA VISTA
            // ==========================================
            ViewBag.PaginaActual = pagina;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.BuscarTermino = buscarTermino;

            return View(datosPaginados);
        }
    }
}