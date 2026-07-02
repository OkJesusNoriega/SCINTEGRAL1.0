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
    public class MailController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MailController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string buscarTermino, int pagina = 1)
        {
            int registrosPorPagina = 20;

            IQueryable<MAIL> query = _context.MAIL.AsNoTracking();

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

            query = query.OrderBy(c => c.RPU);

            var datos = await query
                .Skip((pagina - 1) * registrosPorPagina)
                .Take(registrosPorPagina)
                .Select(c => new MailViewModel
                {
                    RPU = c.RPU,
                    MAIL = c.MAIL1,
                    MAIL1 = c.MAIL11,
                    MAIL2 = c.MAIL2,
                    TELEFONO_PARTICULAR = c.TELEFONO_PARTICULAR
                })
                .ToListAsync();

            ViewBag.PaginaActual = pagina;
            ViewBag.TotalPaginas = totalPaginas; // Enviado a la vista
            ViewBag.BuscarTermino = buscarTermino;

            return View(datos);
        }
    }
}