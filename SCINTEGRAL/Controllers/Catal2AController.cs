using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SCINTEGRAL.Datos;
using SCINTEGRAL.ViewModels;

namespace SCINTEGRAL.Controllers
{
    public class Catal2AController : Controller
    {
        private readonly ApplicationDbContext _context;

        public Catal2AController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Catal2A
        public async Task<IActionResult> Index(string buscarRpu, int pagina = 1)
        {
            int registrosPorPagina = 20;

            // 1. Consulta base sin ejecutar en SQL Server
            // Asegúrate de que termine en "As" o el nombre exacto de la tabla CATAL2A
            var query = _context.CATAL2As.AsNoTracking();

            // 2. Filtrar por RPU si el usuario escribe en el buscador
            if (!string.IsNullOrEmpty(buscarRpu))
            {
                query = query.Where(c => c.i2a_rpu.Contains(buscarRpu));
            }

            // 3. Contar totales para la paginación
            int totalRegistros = await query.CountAsync();
            int totalPaginas = (int)Math.Ceiling((double)totalRegistros / registrosPorPagina);

            // 4. Proyección LINQ optimizada (Skip y Take)
            var datosPaginados = await query
                .Skip((pagina - 1) * registrosPorPagina)
                .Take(registrosPorPagina)
                .Select(c => new Catal2AViewModel
                {
                    I2aRpu = c.i2a_rpu,
                    I2aBuenPagador = c.i2a_buen_pagador,
                    I2aPromedioDiario = c.i2a_promedio_diario,
                    I2aTipoServicio = c.i2a_tipo_servicio,
                    I2aAceptaCheque = c.i2a_acepta_cheque,
                    I2aTarifaRegulada = c.i2a_tarifa_regulada
                })
                .ToListAsync();

            // 5. Guardar estados para la vista
            ViewBag.PaginaActual = pagina;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.BuscarRpu = buscarRpu;

            return View(datosPaginados);
        }
    }
}
