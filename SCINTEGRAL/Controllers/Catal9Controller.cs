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
    public class Catal9Controller : Controller
    {
        private readonly ApplicationDbContext _context;

        public Catal9Controller(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string buscarTermino, int pagina = 1)
        {
            int registrosPorPagina = 20;

            IQueryable<CATAL9> query = _context.CATAL9s.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(buscarTermino))
            {
                if (buscarTermino.Length >= 3)
                {
                    query = query.Where(c => c.i9_rpu.StartsWith(buscarTermino));
                }
            }
            else
            {
                query = query.Take(200); // evita explosión de datos
            }

            // --- CÁLCULO DINÁMICO DEL TOTAL DE PÁGINAS ---
            int totalRegistros = await query.CountAsync();
            int totalPaginas = (int)Math.Ceiling((double)totalRegistros / registrosPorPagina);
            // ----------------------------------------------

            query = query.OrderByDescending(c => c.i9_fecha_fac);

            var datos = await query
                .Skip((pagina - 1) * registrosPorPagina)
                .Take(registrosPorPagina)
                .Select(c => new Catal9ViewModel
                {
                    I9Rpu = c.i9_rpu,
                    I9FechaFac = c.i9_fecha_fac,
                    I9TipoAde = c.i9_tt_ade,
                    I9Digito = c.i9_digito,
                    I9CarCre = c.i9_carcre,
                    I9Motivo = c.i9_motivo,
                    I9Saldo = c.i9_saldo,
                    I9Energia = c.i9_energia,
                    I9Iva = c.i9_iva,
                    I9Dap = c.i9_dap,
                    I9Intereses = c.i9_intereses,
                    I9FechaOperacion = c.i9_fecha_operacion,
                    I9FechaVen = c.i9_fecha_ven,
                    I9Sts = c.i9_sts
                })
                .ToListAsync();

            ViewBag.PaginaActual = pagina;
            ViewBag.TotalPaginas = totalPaginas; // Enviado a la vista para activar la paginación real
            ViewBag.BuscarTermino = buscarTermino;

            return View(datos);
        }
    }
}