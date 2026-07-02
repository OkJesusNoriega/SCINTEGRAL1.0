using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SCINTEGRAL.Datos;
using SCINTEGRAL.ViewModels;

namespace SCINTEGRAL.Controllers
{
    public class Catal1Controller : Controller
    {
        private readonly ApplicationDbContext _context;

        public Catal1Controller(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Catal1
        public async Task<IActionResult> Index(string buscarCiclo, int pagina = 1)
        {
            int registrosPorPagina = 20; // Cargamos solo 20 a la vez

            // 1. Crear la consulta base sin ejecutarla en SQL Server
            var query = _context.CATAL1s.AsNoTracking();

            // 2. Si el usuario escribió un ciclo, aplicamos el filtro
            if (!string.IsNullOrEmpty(buscarCiclo))
            {
                query = query.Where(c => c.c1_ciclo.Contains(buscarCiclo));
            }

            // 3. Contar el total de registros filtrados de forma rápida
            int totalRegistros = await query.CountAsync();
            int totalPaginas = (int)Math.Ceiling((double)totalRegistros / registrosPorPagina);

            // 4. Paginación ultra rápida por base de datos
            var datosPaginados = await query
                .Skip((pagina - 1) * registrosPorPagina)
                .Take(registrosPorPagina)
                .Select(c => new Catal1ViewModel
                {
                    C1Division = c.c1_division,
                    C1Zona = c.c1_zona,
                    C1Agencia = c.c1_agencia,
                    C1Poblacion = c.c1_poblacion,
                    C1Ruta = c.c1_ruta,
                    C1Ciclo = c.c1_ciclo,
                    C1TipoFacturacion = c.c1_tipo_facturacion,
                    C1Edo = c.c1_edo,
                    C1Mpio = c.c1_mpio,
                    C1CapturadoFacturado = c.c1_capturado_facturado,
                    C1UltimoMesFacturado = c.c1_ultimo_mes_facturado
                })
                .ToListAsync();

            // 5. Enviamos los controles a la vista
            ViewBag.PaginaActual = pagina;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.BuscarCiclo = buscarCiclo;

            return View(datosPaginados);
        }
    }
}
