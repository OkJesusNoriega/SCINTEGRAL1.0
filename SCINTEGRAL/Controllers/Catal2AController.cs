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

            // ==========================================
            // 1. CONSULTA BASE
            // ==========================================
            var query = _context.CATAL2As.AsNoTracking();

            // ==========================================
            // 2. VALIDACIÓN DE RPU CFE
            // ==========================================
            query = query.Where(c =>
                c.i2a_rpu.Length == 12 &&

                EF.Functions.Like(
                    c.i2a_rpu,
                    "[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]"
                ) &&

                // La agencia debe iniciar con 5
                c.i2a_rpu.StartsWith("5") &&

                // Mes de contrato: posiciones 6 y 7
                string.Compare(c.i2a_rpu.Substring(5, 2), "01") >= 0 &&
                string.Compare(c.i2a_rpu.Substring(5, 2), "12") <= 0
            );

            // ==========================================
            // 3. FILTRAR POR RPU BUSCADO
            // ==========================================
            if (!string.IsNullOrEmpty(buscarRpu))
            {
                query = query.Where(c =>
                    c.i2a_rpu.Contains(buscarRpu.Trim()));
            }

            // ==========================================
            // 4. CONTAR REGISTROS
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

            // ==========================================
            // 6. DATOS PARA LA VISTA
            // ==========================================
            ViewBag.PaginaActual = pagina;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.BuscarRpu = buscarRpu;

            return View(datosPaginados);
        }
    }
}
