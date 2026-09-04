using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SCINTEGRAL.Datos;
using SCINTEGRAL.Helpers;
using SCINTEGRAL.ViewModels;

namespace SCINTEGRAL.Controllers
{
    public class Catal2Controller : Controller
    {
        private readonly ApplicationDbContext _context;

        public Catal2Controller(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Catal2
        public async Task<IActionResult> Index(string buscarTermino, int pagina = 1)
        {
            int registrosPorPagina = 20;

            // 1. Consulta base sin ejecutar en SQL Server
            var query = _context.CATAL2s.AsNoTracking();

            // 2. Validación de RPU CFE
            query = query.Where(c =>
                c.c2s_rpu.Length == 12 &&

                EF.Functions.Like(
                    c.c2s_rpu,
                    "[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]"
                ) &&

                // La agencia debe iniciar con 5
                c.c2s_rpu.StartsWith("5") &&

                // El mes de contrato (posiciones 6-7) debe estar entre 01 y 12
                string.Compare(
                    c.c2s_rpu.Substring(5, 2),
                    "01"
                ) >= 0 &&

                string.Compare(
                    c.c2s_rpu.Substring(5, 2),
                    "12"
                ) <= 0
            );

            // 3. Búsqueda inteligente:
            // Filtra si coincide con el RPU O con el Nombre
            if (!string.IsNullOrEmpty(buscarTermino))
            {
                query = query.Where(c =>
                    c.c2s_rpu.Contains(buscarTermino) ||
                    c.c2s_nombre.Contains(buscarTermino));
            }

            // 4. Contar totales para la paginación
            int totalRegistros = await query.CountAsync();

            int totalPaginas =
                (int)Math.Ceiling((double)totalRegistros / registrosPorPagina);

            // 5. Proyección LINQ optimizada
            var datosPaginados = await query
                .Skip((pagina - 1) * registrosPorPagina)
                .Take(registrosPorPagina)
                .Select(c => new Catal2ViewModel
                {
                    C2sRpu = c.c2s_rpu,
                    C2sIva = c.c2s_iva,
                    C2sTaraux = c.c2s_taraux,
                    C2sGiro = c.c2s_giro,
                    C2sHilos = c.c2s_hilos,
                    C2sCargaInst = c.c2s_carga_inst,
                    C2sCargaCont = c.c2s_carga_cont,
                    C2sTipoSuministro = c.c2s_tipo_suministro,
                    C2sNombre = c.c2s_nombre,
                    C2sDireccion = c.c2s_direccion,
                    C2sColonia = c.c2s_colonia,
                    C2sCalleAd1 = c.c2s_calle_ad1,
                    C2sCalleAd2 = c.c2s_calle_ad2,
                    C2sDeposito = c.c2s_deposito,
                    C2sEnvioRecibo = c.c2s_envio_recibo,
                    C2sFechaAlta = c.c2s_fecha_alta,
                    C2sRfc = c.c2s_rfc,
                    C2sEmpleado = c.c2s_empleado,
                    C2sEmpresa = c.c2s_empresa,
                    C2sTipoVi = c.c2s_tipo_vi,
                    C2sFechaVi = c.c2s_fecha_vi,
                    C2sNumNotif = c.c2s_num_notif,
                    C2sRegion = c.c2s_region,
                    C2sTarifa = c.c2s_tarifa
                })
                .ToListAsync();

            datosPaginados = datosPaginados
            .Where(x => RpuHelper.EsRpuValido(x.C2sRpu))
            .ToList();

            // 6. Guardar estados para la vista
            ViewBag.PaginaActual = pagina;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.BuscarTermino = buscarTermino;

            return View(datosPaginados);
        }
    }
}
