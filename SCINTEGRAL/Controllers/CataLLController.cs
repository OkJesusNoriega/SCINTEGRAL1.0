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

            if (!string.IsNullOrWhiteSpace(buscarTermino))
            {
                if (buscarTermino.Length >= 3)
                {
                    query = query.Where(c => c.RPU.StartsWith(buscarTermino));
                }
            }
            else
            {
                query = query.Take(200);
            }

            // --- CÁLCULO DINÁMICO DEL TOTAL DE PÁGINAS ---
            int totalRegistros = await query.CountAsync();
            int totalPaginas = (int)Math.Ceiling((double)totalRegistros / registrosPorPagina);
            // ----------------------------------------------

            query = query.OrderByDescending(c => c.AAMM_FAC);

            var datos = await query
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
            ViewBag.TotalPaginas = totalPaginas; // Enviado a la vista
            ViewBag.BuscarTermino = buscarTermino;

            return View(datos);
        }
    }
}