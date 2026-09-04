using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SCINTEGRAL.Datos;
using SCINTEGRAL.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SCINTEGRAL.Controllers
{
    public class Catal4Controller : Controller
    {
        private readonly ApplicationDbContext _context;

        public Catal4Controller(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Catal4
        public async Task<IActionResult> Index(string buscarTermino, int pagina = 1)
        {
            int registrosPorPagina = 20;

            // Consulta base
            var query = _context.CATAL4s
                .AsNoTracking();

            // ==========================================
            // 1. VALIDACIÓN DE RPU CFE
            // ==========================================
            query = query.Where(c =>
                c.i4_rpu.Length == 12 &&
                EF.Functions.Like(
                    c.i4_rpu,
                    "[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]"
                ) &&
                c.i4_rpu.StartsWith("5")
            );

            // ==========================================
            // 2. SI EL USUARIO BUSCÓ UN RPU
            // ==========================================
            if (!string.IsNullOrWhiteSpace(buscarTermino))
            {
                buscarTermino = buscarTermino.Trim();

                query = query.Where(c => c.i4_rpu == buscarTermino);

                // Aquí SÍ podemos contar porque ya estamos
                // trabajando únicamente con ese RPU
                int totalRegistros = await query.CountAsync();

                int totalPaginas = (int)Math.Ceiling(
                    (double)totalRegistros / registrosPorPagina
                );

                if (totalPaginas == 0)
                    totalPaginas = 1;

                var datosPaginados = await query
                    .OrderBy(c => c.i4_fecha_ade)
                    .Skip((pagina - 1) * registrosPorPagina)
                    .Take(registrosPorPagina)
                    .Select(c => new Catal4ViewModel
                    {
                        I4Rpu = c.i4_rpu,
                        I4FechaAde = c.i4_fecha_ade,
                        I4TipoAde = c.i4_tipo_ade,
                        I4Digito = c.i4_digito,
                        I4PeriodoConsumoDesde = c.i4_periodo_consumo_desde,
                        I4PeriodoConsumoHasta = c.i4_periodo_consumo_hasta,
                        I4Kwh = c.i4_kwh,
                        I4Energia = c.i4_energia,
                        I4Iva = c.i4_iva,
                        I4Dap = c.i4_dap,
                        I4TarifaFac = c.i4_tarifa_fac,
                        I4DifMas = c.i4_dif_mas,
                        I4DifMenos = c.i4_dif_menos,
                        I4CveFact = c.i4_cve_fact,
                        I4Total = c.i4_total,
                        I4Sts = c.i4_sts,
                        I4FechaOperacion = c.i4_fecha_operacion,
                        I4ClaveOperacion = c.i4_clave_operacion,
                        I4ClaveOperador = c.i4_calve_operador
                    })
                    .ToListAsync();

                ViewBag.PaginaActual = pagina;
                ViewBag.TotalPaginas = totalPaginas;
                ViewBag.BuscarTermino = buscarTermino;

                return View(datosPaginados);
            }

            // ==========================================
            // 3. SIN RPU NO CONSULTAMOS TODA CATAL4
            // ==========================================
            ViewBag.PaginaActual = 1;
            ViewBag.TotalPaginas = 1;
            ViewBag.BuscarTermino = buscarTermino;

            return View(new List<Catal4ViewModel>());
        }
    }
}
