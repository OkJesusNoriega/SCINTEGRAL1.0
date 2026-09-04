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
    public class DatosFiscalesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DatosFiscalesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string buscarTermino, int pagina = 1)
        {
            int registrosPorPagina = 20;

            // ==========================================
            // 1. VALIDACIÓN DE RPU CFE
            // ==========================================
            IQueryable<DATOS_FISCALE> query = _context.DATOS_FISCALEs
                .AsNoTracking()
                .Where(c =>
                    c.df_rpu.Length == 12 &&
                    EF.Functions.Like(
                        c.df_rpu,
                        "[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]"
                    ) &&
                    c.df_rpu.StartsWith("5")
                );

            // ==========================================
            // 2. SI EL USUARIO BUSCÓ UN RPU
            // ==========================================
            if (!string.IsNullOrWhiteSpace(buscarTermino))
            {
                if (buscarTermino.Length >= 3)
                {
                    query = query.Where(c => c.df_rpu.StartsWith(buscarTermino));
                }
            }
            else
            {
                query = query.Take(200);
            }

            // Cálculo dinámico del total de páginas
            int totalRegistros = await query.CountAsync();

            int totalPaginas = (int)Math.Ceiling(
                (double)totalRegistros / registrosPorPagina
            );

            query = query.OrderByDescending(c => c.df_fecha_mod);

            var datos = await query
                .Skip((pagina - 1) * registrosPorPagina)
                .Take(registrosPorPagina)
                .Select(c => new DatosFiscalesViewModel
                {
                    DF_RPU = c.df_rpu,
                    DF_USO_CFDI = c.df_uso_cfdi,
                    DF_FECHA_MOD = c.df_fecha_mod,
                    DF_RAZON_SOCIAL = c.df_razon_social,
                    DF_RFC = c.df_rfc,
                    DF_CODPOSTAL = c.df_codPostal,
                    DF_CALLE = c.df_calle,
                    DF_NUM_EXT = c.df_num_ext,
                    DF_NUM_INT = c.df_num_int,
                    DF_COLONIA = c.df_colonia,
                    DF_POBLACION = c.df_poblacion,
                    DF_ESTADO = c.df_estado,
                    DF_MUNICIPIO = c.df_municipio,
                    DF_REGIMEN_FISCAL = c.df_regimen_fiscal
                })
                .ToListAsync();

            ViewBag.PaginaActual = pagina;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.BuscarTermino = buscarTermino;

            return View(datos);
        }
    }
}