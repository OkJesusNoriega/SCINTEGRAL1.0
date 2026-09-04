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
    public class CatallController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CatallController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string buscarTermino, int pagina = 1)
        {
            int registrosPorPagina = 50;

            IQueryable<CATALL> query = _context.CATALLs.AsNoTracking();

            // ==========================================
            // 1. VALIDACIÓN DE RPU CFE
            // ==========================================
            query = query.Where(c =>
                c.RPU.Length == 12 &&
                EF.Functions.Like(
                    c.RPU,
                    "[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]"
                ) &&
                c.RPU.StartsWith("5")
            );

            // ==========================================
            // 2. SI EL USUARIO BUSCÓ UN RPU
            // ==========================================
            if (!string.IsNullOrWhiteSpace(buscarTermino))
            {
                buscarTermino = buscarTermino.Trim();

                query = query.Where(c => c.RPU == buscarTermino);

                // Contamos únicamente los registros de ese RPU
                int totalRegistros = await query.CountAsync();

                int totalPaginas = (int)Math.Ceiling(
                    (double)totalRegistros / registrosPorPagina
                );

                if (totalPaginas == 0)
                    totalPaginas = 1;

                var datos = await query
                    .OrderByDescending(c => c.AAMM_FAC)
                    .Skip((pagina - 1) * registrosPorPagina)
                    .Take(registrosPorPagina)
                    .Select(c => new CatallViewModel
                    {
                        NUMED = c.NUMED,
                        CVEMED = c.CVEMED,
                        RPU = c.RPU,
                        AAMM_FAC = c.AAMM_FAC,
                        TIPO_FAC = c.TIPO_FAC,
                        DIGITO = c.DIGITO,
                        TIPO_MOV = c.TIPO_MOV,
                        LECTURA = c.LECTURA,
                        CONSUMO = c.CONSUMO,
                        FF_HH = c.FF_HH,
                        RPE = c.RPE
                    })
                    .ToListAsync();

                ViewBag.PaginaActual = pagina;
                ViewBag.TotalPaginas = totalPaginas;
                ViewBag.BuscarTermino = buscarTermino;

                return View(datos);
            }

            // ==========================================
            // 3. SIN RPU NO CONSULTAMOS TODA CATALL
            // ==========================================
            ViewBag.PaginaActual = 1;
            ViewBag.TotalPaginas = 1;
            ViewBag.BuscarTermino = buscarTermino;

            return View(new List<CatallViewModel>());
        }
    }
}