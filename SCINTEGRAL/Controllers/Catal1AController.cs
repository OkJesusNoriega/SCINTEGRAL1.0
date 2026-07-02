using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SCINTEGRAL.Datos;
using SCINTEGRAL.ViewModels;

namespace SCINTEGRAL.Controllers
{
    public class Catal1AController : Controller
    {
        private readonly ApplicationDbContext _context;

        public Catal1AController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Catal1A
        public async Task<IActionResult> Index(string buscarRuta, int pagina = 1)
        {
            int registrosPorPagina = 20; // Solo cargaremos 20 registros a la vez

            // 1. Crear la consulta base sin ejecutarla aún en SQL Server
            var query = _context.CATAL1As.AsNoTracking();

            // 2. Si el usuario escribió una ruta en el buscador, filtramos
            if (!string.IsNullOrEmpty(buscarRuta))
            {
                query = query.Where(c => c.Ruta.Contains(buscarRuta));
            }

            // 3. Contar el total de registros filtrados (para saber cuántas páginas hay)
            int totalRegistros = await query.CountAsync();
            int totalPaginas = (int)Math.Ceiling((double)totalRegistros / registrosPorPagina);

            // 4. La magia de la optimización: Skip y Take
            // Skip se salta los registros de las páginas anteriores y Take agarra solo los siguientes 20
            var datosPaginados = await query
                .Skip((pagina - 1) * registrosPorPagina)
                .Take(registrosPorPagina)
                .Select(c => new Catal1AViewModel
                {
                    Division = c.Division,
                    Zona = c.Zona,
                    Agencia = c.Agencia,
                    Poblacion = c.Poblacion,
                    Ruta = c.Ruta,
                    Ciclo = c.Ciclo,
                    Anio = c.Anio,
                    Mes = c.Mes,
                    Tipo = c.Tipo,
                    FechaLec = c.Fecha_Lec,
                    FechaFact = c.Fecha_fact,
                    FechaRep = c.Fecha_rep,
                    FechaVenc = c.Fecha_venc,
                    FechaCor = c.Fecha_cor
                })
                .ToListAsync();

            // 5. Enviamos los datos de control de páginas a la vista usando ViewBag
            ViewBag.PaginaActual = pagina;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.BuscarRuta = buscarRuta;

            return View(datosPaginados);
        }
    }
}
