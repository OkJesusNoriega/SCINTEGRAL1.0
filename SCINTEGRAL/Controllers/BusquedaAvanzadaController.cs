using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SCINTEGRAL.Datos;
using SCINTEGRAL.Models;
using SCINTEGRAL.ViewModels;
using SCINTEGRAL.Helpers;
using System.IO;
using System.Text.Json;

namespace SCINTEGRAL.Controllers
{
    public class BusquedaAvanzadaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BusquedaAvanzadaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // PASO 1: Página principal (Carga inicial vacía)
        public async Task<IActionResult> Index()
        {
            ViewBag.Coincidencias = null;
            ViewBag.Seleccionados = await ObtenerSeleccionadosDetallesAsync();
            return View(new FiltroBusquedaModel());
        }

        // PASO 1.5: Procesamiento del formulario de búsqueda
        [HttpGet]
        public async Task<IActionResult> BuscarClientes(FiltroBusquedaModel filtro)
        {
            ViewBag.Seleccionados = await ObtenerSeleccionadosDetallesAsync();

            if (filtro == null || (string.IsNullOrWhiteSpace(filtro.CriterioRPU) && string.IsNullOrWhiteSpace(filtro.CriterioNombre)))
            {
                ViewBag.Coincidencias = null;
                return View("Index");
            }

            var query = _context.CATAL2s.AsNoTracking().AsQueryable();

            query = query.Where(c =>
             c.c2s_rpu.Length == 12 &&

             // La agencia no puede ser 000
             c.c2s_rpu.Substring(0, 3) != "000" &&

             // El mes debe ser de 01 a 12
             string.Compare(c.c2s_rpu.Substring(5, 2), "01") >= 0 &&
             string.Compare(c.c2s_rpu.Substring(5, 2), "12") <= 0
            );

            if (!string.IsNullOrWhiteSpace(filtro.CriterioRPU))
            {
                string rpuBuscado = RpuHelper.LimpiarRpu(filtro.CriterioRPU);

                // Validamos estructura del RPU CFE
                if (!RpuHelper.EsRpuValido(rpuBuscado))
                {
                    ViewBag.Coincidencias = new List<ClienteResultadoViewModel>();
                    return View("Index", filtro);
                }


                query = query.Where(c => c.c2s_rpu == rpuBuscado);
            }

            else if (!string.IsNullOrWhiteSpace(filtro.CriterioNombre))
            {
                var palabras = filtro.CriterioNombre.ToUpper().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (var palabra in palabras)
                {
                    query = query.Where(c => c.c2s_nombre.ToUpper().Contains(palabra));
                }
            }

            var resultados = await query
                .Take(50)
                .Select(c => new ClienteResultadoViewModel
                {
                    RPU = c.c2s_rpu.Trim(),
                    Nombre = c.c2s_nombre != null ? c.c2s_nombre.Trim() : "SIN NOMBRE REGISTRADO",
                    RFC = c.c2s_rfc ?? "SIN RFC",
                    Tarifa = c.c2s_tarifa ?? "-"
                })
                .ToListAsync();

            ViewBag.Coincidencias = resultados;

            return View("Index", filtro);
        }

        public async Task<IActionResult> DetalleConsolidado(string rpu)
        {
            if (string.IsNullOrWhiteSpace(rpu))
            {
                return RedirectToAction(nameof(Index));
            }

            // Limpiar espacios
            rpu = RpuHelper.LimpiarRpu(rpu);

            // Validar estructura del RPU CFE
            if (!RpuHelper.EsRpuValido(rpu))
            {
                return NotFound($"El RPU {rpu} no cumple con la estructura válida de CFE.");
            }

            var datosCliente = await _context.CATAL2s.AsNoTracking()
                .FirstOrDefaultAsync(c => c.c2s_rpu == rpu);

            if (datosCliente == null)
            {
                return NotFound($"No se encontró ningún cliente registrado con el RPU: {rpu}");
            }

            var catal5 = await _context.CATAL5s.AsNoTracking()
                .FirstOrDefaultAsync(c => c.i5_rpu == rpu);

            string numeroCuentaCalculado = "-";
            if (catal5 != null)
            {
                numeroCuentaCalculado = $"{catal5.i5_ciclo ?? ""}{catal5.i5_division ?? ""}{catal5.i5_zona ?? ""}{catal5.i5_agencia ?? ""}{catal5.i5_poblacion ?? ""}{catal5.i5_ruta ?? ""}{catal5.i5_folio ?? ""}";
            }

            var tieneAdeudosActivos = await _context.CATAL4s.AsNoTracking()
                .AnyAsync(a => a.i4_rpu == rpu && a.i4_sts == 1);

            string estatusFinal = tieneAdeudosActivos ? "ACTIVO" : "INACTIVO";

            var datosFiscales = await _context.DATOS_FISCALEs.AsNoTracking()
                .FirstOrDefaultAsync(df => df.df_rpu == rpu);

            var datosContacto = await _context.MAIL.AsNoTracking()
                .FirstOrDefaultAsync(m => m.RPU == rpu);

            var registroMedidor = await _context.CATALLs.AsNoTracking()
                .Where(l => l.RPU == rpu)
                .FirstOrDefaultAsync();

            var expediente = new DetalleClienteConsolidadoViewModel
            {
                RPU = datosCliente.c2s_rpu,
                NumCta = numeroCuentaCalculado,
                Nombre = !string.IsNullOrWhiteSpace(datosCliente.c2s_nombre) ? datosCliente.c2s_nombre.Trim() : "SIN NOMBRE REGISTRADO",
                Domicilio = !string.IsNullOrWhiteSpace(datosCliente.c2s_direccion) ? datosCliente.c2s_direccion.Trim() : (datosFiscales != null ? $"{datosFiscales.df_calle} {datosFiscales.df_num_ext}" : "NO REGISTRADO"),
                Colonia = !string.IsNullOrWhiteSpace(datosCliente.c2s_colonia) ? datosCliente.c2s_colonia.Trim() : (datosFiscales?.df_colonia ?? "-"),
                Municipio = datosFiscales?.df_municipio ?? "-",
                Estado = datosFiscales?.df_estado ?? "-",
                CodigoPostal = "-",
                Tarifa = datosCliente.c2s_tarifa ?? "-",
                EstatusOriginal = estatusFinal,
                Division = catal5?.i5_division ?? "NOROESTE",
                Zona = catal5?.i5_zona ?? "HERMOSILLO",
                Correo = datosContacto?.MAIL1 ?? "-",
                RFC = datosCliente.c2s_rfc ?? datosFiscales?.df_rfc ?? "SIN RFC",
                Giro = datosCliente.c2s_giro ?? "-",
                Telefono = datosContacto?.TELEFONO_PARTICULAR ?? "-",
                Empresa = datosCliente.c2s_empresa ?? "-",
                MedidorNumero = registroMedidor != null ? registroMedidor.NUMED : "NO ASIGNADO"
            };

            expediente.HistorialFacturacion = await (

              from c4 in _context.CATAL4s.AsNoTracking()
              join est in _context.C4DescEstatuses.AsNoTracking()
              on c4.i4_sts equals (int?)est.Clave into estatusJoin
              from est in estatusJoin.DefaultIfEmpty()

              where c4.i4_rpu == rpu

              orderby c4.i4_fecha_ade descending

              select new FacturacionItemViewModel
              {
                  // Periodo
                  Periodo = c4.i4_fecha_ade,

                  // Total facturado
                  ImporteFacturado = c4.i4_total,

                  ImportePagado = EstadosFacturacion.EsPagado(c4.i4_sts)
                  ? c4.i4_total
                  : 0,

                  Saldo = EstadosFacturacion.EsPagado(c4.i4_sts)
                  ? 0
                  : c4.i4_total,

                  FechaVencimiento = c4.i4_periodo_consumo_hasta,

                  ClaveEstatus = c4.i4_sts,

                  Estatus = est != null ? est.Descripcion : "-",

                  BadgeClass = EstadosFacturacion.ObtenerBadge(c4.i4_sts)
              })
               .ToListAsync();

            expediente.HistorialLecturas = await _context.CATALLs.AsNoTracking()
                .Where(c => c.RPU == rpu)
                .Select(c => new LecturaItemViewModel
                {
                    Periodo = c.AAMM_FAC != null ? c.AAMM_FAC.ToString() : "",
                    LecturaActual = c.LECTURA != null ? c.LECTURA.ToString() : "0",
                    LecturaAnterior = "0",
                    ConsumoKwh = c.CONSUMO != null ? c.CONSUMO.ToString() : "0",
                    TipoLecturaCodigo = c.TIPO_MOV != null ? c.TIPO_MOV.ToString() : "",
                    Fecha = c.FF_HH.HasValue ? c.FF_HH.Value.ToString("dd/MM/yyyy HH:mm") : "-"
                })
                .ToListAsync();

            // ==========================================
            // 🔥 CORRECCIÓN AQUÍ: Usar las reglas de CATAL4
            // ==========================================
            int[] estatusAdeudo = { 0, 5, 9, 11, 17, 18, 61, 62, 63, 73, 76, 78, 85, 87, 96 };
            int[] tiposAdeudoValidos = { 1, 3 };

            var listaAdeudosBase = await _context.CATAL4s
                .AsNoTracking()
                .Where(x => x.i4_rpu == rpu && x.i4_sts.HasValue)
                .ToListAsync();

            var listaAdeudos = listaAdeudosBase
                .Where(x => estatusAdeudo.Contains(x.i4_sts.Value) && tiposAdeudoValidos.Contains(x.i4_tipo_ade))
                .ToList();

            // Mapeamos los valores exactos que da el Excel
            expediente.CantAdeudos = listaAdeudos.Count;

            double descuentoTotal = await ObtenerTotalDescuentoAsync(rpu, listaAdeudos);
            expediente.SaldoTotal = (double?)(listaAdeudos.Sum(x => x.i4_total ?? 0) - descuentoTotal);

            // Mantener fecha de último pago desde el historial
            if (expediente.HistorialFacturacion.Any())
            {
                expediente.FechaUltimoPago = expediente.HistorialFacturacion
                    .Where(f => f.Saldo == 0)
                    .Select(f => f.Periodo)
                    .FirstOrDefault();
            }

            expediente.ConsumoPromedioKwh = 350;
            expediente.NumeroReconexiones = 0;

            return View(expediente);
        }

        [HttpGet]
        public async Task<IActionResult> ExportarExcel(string rpu)
        {
            if (string.IsNullOrEmpty(rpu))
            {
                return RedirectToAction(nameof(Index));
            }

            var datosCliente = await _context.CATAL2s.AsNoTracking().FirstOrDefaultAsync(c => c.c2s_rpu.Trim() == rpu.Trim());
            if (datosCliente == null) return NotFound("Cliente no encontrado.");

            var catal5 = await _context.CATAL5s.AsNoTracking().FirstOrDefaultAsync(c => c.i5_rpu.Trim() == rpu.Trim());
            var datosFiscales = await _context.DATOS_FISCALEs.AsNoTracking().FirstOrDefaultAsync(df => df.df_rpu.Trim() == rpu.Trim());
            var datosContacto = await _context.MAIL.AsNoTracking().FirstOrDefaultAsync(m => m.RPU.Trim() == rpu.Trim());

            string numeroCuentaCalculado = catal5 != null
                ? $"{(catal5.i5_ciclo ?? "").Trim()}{(catal5.i5_division ?? "").Trim()}{(catal5.i5_zona ?? "").Trim()}{(catal5.i5_agencia ?? "").Trim()}{(catal5.i5_poblacion ?? "").Trim()}{(catal5.i5_ruta ?? "").Trim()}{(catal5.i5_folio ?? "").Trim()}"
                : "-";

            var catal2a = await _context.CATAL2As
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.i2a_rpu.Trim() == rpu.Trim());
            var datosTelefono = await _context.CATAL22s
           .AsNoTracking()
           .FirstOrDefaultAsync(x => x.RPU.Trim() == rpu.Trim());

            string telefono = datosTelefono?.TELEFONO?.Trim() ?? "-";

            string claveEmpresa = datosCliente.c2s_empresa?.Trim() ?? "-";

            string descripcionEmpresa = "-";

            if (!string.IsNullOrEmpty(claveEmpresa) && claveEmpresa != "000")
            {
                var empresa = await _context.SCCATS_Ms
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.CLAVE.Trim() == claveEmpresa);

                if (empresa != null)
                {
                    descripcionEmpresa = empresa.DESCRIPCION?.Trim() ?? "-";
                }
            }
            // 🔥 CORRECCIÓN AQUÍ: Evitamos expresiones de Join pesadas para EF Core usando búsquedas por llaves limpias
            string municipio = "-";
            if (catal5 != null)
            {
                var catal1 = await _context.CATAL1s.AsNoTracking()
                    .FirstOrDefaultAsync(c1 => c1.c1_division == catal5.i5_division
                                            && c1.c1_zona == catal5.i5_zona
                                            && c1.c1_agencia == catal5.i5_agencia
                                            && c1.c1_poblacion == catal5.i5_poblacion
                                            && c1.c1_ruta == catal5.i5_ruta
                                            && c1.c1_ciclo == catal5.i5_ciclo);
                if (catal1 != null)
                {
                    municipio = catal1.c1_mpio;
                }
            }

            int[] estatusAdeudo = { 0, 5, 9, 11, 17, 18, 61, 62, 63, 73, 76, 78, 85, 87, 96 };
            int[] tiposAdeudoValidos = { 1, 3 };

            var listaAdeudosBase = await _context.CATAL4s
                .AsNoTracking()
                .Where(x => x.i4_rpu == rpu && x.i4_sts.HasValue)
                .ToListAsync();

            var listaAdeudos = listaAdeudosBase
                .Where(x => estatusAdeudo.Contains(x.i4_sts.Value) && tiposAdeudoValidos.Contains(x.i4_tipo_ade))
                .ToList();

            // ANTES:
            // double adeudos = listaAdeudos.Sum(x => x.i4_total ?? 0);

            // DESPUÉS:
            double descuentoTotal = await ObtenerTotalDescuentoAsync(rpu, listaAdeudos);
            double adeudos = listaAdeudos.Sum(x => x.i4_total ?? 0) - descuentoTotal;
            int cantAde = listaAdeudos.Count;

            using (var workbook = new XLWorkbook())
            {
                var wsResumen = workbook.Worksheets.Add("Resumen Cliente");
                wsResumen.Cell("A1").Value = "EXPEDIENTE CONSOLIDADO DE CLIENTE";
                wsResumen.Cell("A1").Style.Font.Bold = true;
                wsResumen.Cell("A1").Style.Font.FontSize = 14;
                wsResumen.Range("A1:D1").Merge();

                string[,] datosGrales =
                {
                  { "RPU", datosCliente.c2s_rpu },
                  { "NumCta", numeroCuentaCalculado },
                  { "Nombre", datosCliente.c2s_nombre },
                  { "Empresa", claveEmpresa },
                  { "Descripcion de la Empresa", descripcionEmpresa },
                  { "Tarifa", datosCliente.c2s_tarifa },
                  { "Envío Recibo", datosCliente.c2s_envio_recibo },
                  { "RFC", datosCliente.c2s_rfc },
                  { "Tipo Servicio", catal2a?.i2a_tipo_servicio?.ToString() ?? "-" },
                  { "Mail", datosContacto?.MAIL1 },
                  { "Dirección", datosCliente.c2s_direccion },
                  { "Colonia", datosCliente.c2s_colonia },
                  { "Calle Ad1", datosCliente.c2s_calle_ad1 },
                  { "Calle Ad2", datosCliente.c2s_calle_ad2 },
                  { "Municipio", municipio ?? "-" },
                  { "Giro", datosCliente.c2s_giro },
                  { "Teléfono", telefono },
                  { "Adeudo", adeudos.ToString("0.00") },
                  { "CantAde", cantAde.ToString() }
                };

                int fila = 3;
                for (int i = 0; i < datosGrales.GetLength(0); i++)
                {
                    wsResumen.Cell(fila, 1).Value = datosGrales[i, 0].Trim();
                    wsResumen.Cell(fila, 1).Style.Font.Bold = true;
                    wsResumen.Cell(fila, 2).Value = datosGrales[i, 1]?.Trim() ?? "-";
                    fila++;
                }
                wsResumen.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    string nombreArchivo = $"Expediente_{rpu}_{DateTime.Now:yyyyMMdd}.xlsx";

                    return File(
                        content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        nombreArchivo
                    );
                }
            }
        }

        private List<string> GetSelectedRpus()
        {
            var listJson = HttpContext.Session.GetString("SelectedRpus");
            return string.IsNullOrEmpty(listJson)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(listJson);
        }

        private void SaveSelectedRpus(List<string> rpus)
        {
            var listJson = JsonSerializer.Serialize(rpus);
            HttpContext.Session.SetString("SelectedRpus", listJson);
        }
        private async Task<List<ClienteResultadoViewModel>> ObtenerSeleccionadosDetallesAsync()
        {
            // 1. Recuperamos y limpiamos los RPUs seleccionados de la sesión
            var rpus = GetSelectedRpus()
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .Distinct()
                .ToList();

            if (!rpus.Any())
                return new List<ClienteResultadoViewModel>();

            // 2. Formateamos los RPUs para una consulta SQL tradicional: 'RPU1', 'RPU2'
            var rpusFormateados = string.Join(", ", rpus.Select(r => $"'{r.Replace("'", "''")}'"));

            // 3. TRUCO DE EF CORE: Obtenemos automáticamente el nombre real y exacto de la tabla 
            // tal como está mapeada en la base de datos (con su esquema si lo tiene, ej: [dbo].[CATAL2])
            var entityType = _context.Model.FindEntityType(typeof(CATAL2));
            var schema = entityType.GetSchema();
            var tableName = entityType.GetTableName();

            // Construimos el nombre completo de la tabla de forma segura
            var nombreCompletoTabla = string.IsNullOrEmpty(schema) ? $"[{tableName}]" : $"[{schema}].[{tableName}]";

            // 4. Construimos un Query SQL plano que SQL Server procesará de inmediato usando índices
            var sql = $"SELECT * FROM {nombreCompletoTabla} WHERE c2s_rpu IN ({rpusFormateados})";

            // 5. Ejecutamos directamente en la base de datos
            var clientes = await _context.CATAL2s
                .FromSqlRaw(sql)
                .AsNoTracking()
                .Select(c => new ClienteResultadoViewModel
                {
                    RPU = c.c2s_rpu.Trim(),
                    Nombre = c.c2s_nombre != null ? c.c2s_nombre.Trim() : "SIN NOMBRE REGISTRADO",
                    RFC = c.c2s_rfc ?? "SIN RFC",
                    Tarifa = c.c2s_tarifa ?? "-"
                })
                .ToListAsync();

            return clientes;
        }

        // AQUI EMPIEZA
        private async Task<double> ObtenerTotalDescuentoAsync(string rpu, List<CATAL4> adeudos)
        {
            if (!adeudos.Any()) return 0;

            // Traemos una sola vez todos los créditos/cargos del RPU (evita N consultas)
            var creditos = await _context.CATAL9s
                .AsNoTracking()
                .Where(c => c.i9_rpu == rpu)
                .ToListAsync();

            // Para cada adeudo, sumamos los créditos que coinciden por año+mes+tipo+dígito
            return adeudos.Sum(a =>
              creditos.Where(c =>
              c.i9_fecha_fac.Year == a.i4_fecha_ade.Year &&
              c.i9_fecha_fac.Month == a.i4_fecha_ade.Month &&
              c.i9_tt_ade == a.i4_tipo_ade &&
              c.i9_digito == a.i4_digito &&
              c.i9_motivo == "P1" &&
              c.i9_sufijo > 0)
             .Sum(c => c.i9_saldo ?? 0));
        }

        // AQUI TERMINA 
        private async Task<ExpedienteExcelDto> ObtenerDatosExpedienteAsync(string rpu)
        {
            rpu = rpu?.Trim();

            if (string.IsNullOrEmpty(rpu))
                return null;

            // ==========================================
            // 1. DATOS PRINCIPALES DEL CLIENTE - CATAL2
            // ==========================================

            var datosCliente = await _context.CATAL2s
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.c2s_rpu.Trim() == rpu);

            if (datosCliente == null)
                return null;

            // ==========================================
            // 2. DESCRIPCIÓN DE LA EMPRESA - SCCATS_M
            // ==========================================

            string claveEmpresa = datosCliente.c2s_empresa?.Trim() ?? "-";
            string descripcionEmpresa = "-";

            if (!string.IsNullOrWhiteSpace(claveEmpresa) && claveEmpresa != "000")
            {
                var datosEmpresa = await _context.SCCATS_Ms
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x =>
                        x.CLAVE.Trim() == claveEmpresa);

                if (datosEmpresa != null)
                {
                    descripcionEmpresa =
                        datosEmpresa.DESCRIPCION?.Trim() ?? "-";
                }
            }


            // ==========================================
            // 3. NUMERO DE CUENTA - CATAL5
            // ==========================================

            var catal5 = await _context.CATAL5s
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.i5_rpu.Trim() == rpu);

            string numeroCuentaCalculado = catal5 != null
                ? $"{(catal5.i5_ciclo ?? "").Trim()}" +
                  $"{(catal5.i5_division ?? "").Trim()}" +
                  $"{(catal5.i5_zona ?? "").Trim()}" +
                  $"{(catal5.i5_agencia ?? "").Trim()}" +
                  $"{(catal5.i5_poblacion ?? "").Trim()}" +
                  $"{(catal5.i5_ruta ?? "").Trim()}" +
                  $"{(catal5.i5_folio ?? "").Trim()}"
                : "-";


            // ==========================================
            // 4. MUNICIPIO
            //    CATAL5 -> CATAL1 -> SCCATS_5
            // ==========================================

            string municipio = "-";
            string nombreMunicipio = "-";

            CATAL1? catal1 = null;

            if (catal5 != null)
            {
                catal1 = await _context.CATAL1s
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c =>
                        c.c1_ciclo == catal5.i5_ciclo &&
                        c.c1_division == catal5.i5_division &&
                        c.c1_zona == catal5.i5_zona &&
                        c.c1_agencia == catal5.i5_agencia &&
                        c.c1_poblacion == catal5.i5_poblacion &&
                        c.c1_ruta == catal5.i5_ruta);
            }

            if (catal1 != null)
            {
                // Clave del municipio
                municipio = catal1.c1_mpio?.Trim() ?? "-";

                // Buscar nombre del municipio en SCCATS_5
                var datosMunicipio = await _context.SCCATS_5s
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x =>
                        x.EDO.Trim() == catal1.c1_edo.Trim() &&
                        x.MUNI.Trim() == catal1.c1_mpio.Trim());

                if (datosMunicipio != null)
                {
                    nombreMunicipio = datosMunicipio.NOMBRE?.Trim() ?? "-";
                }
            }


            // ==========================================
            // 5. TIPO DE SERVICIO - CATAL2A
            // ==========================================

            var catal2a = await _context.CATAL2As
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.i2a_rpu.Trim() == rpu);

            string tipoServicio = catal2a?.i2a_tipo_servicio?.ToString() ?? "-";


            // ==========================================
            // 6. DESCRIPCION DEL TIPO DE SERVICIO
            //    dbo.C2A_DESC_TIPOSERVICIO
            // ==========================================

            string descripcionTipoServicio = "-";

            if (catal2a?.i2a_tipo_servicio != null)
            {
                var descripcionServicio = await _context.C2A_DESC_TIPOSERVICIOs
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x =>
                        x.CLAVE == catal2a.i2a_tipo_servicio);

                if (descripcionServicio != null)
                {
                    descripcionTipoServicio =
                        descripcionServicio.DESCRIPCION?.Trim() ?? "-";
                }
            }


            // ==========================================
            // 7. NOMBRE DE LA COLONIA
            //    SCM.SCCATS_L
            // ==========================================

            string nombreColonia = "-";

            if (!string.IsNullOrWhiteSpace(datosCliente.c2s_colonia))
            {
                var colonia = await _context.SCCATS_Ls
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x =>
                        x.CLAVE.Trim() == datosCliente.c2s_colonia.Trim());

                if (colonia != null)
                {
                    nombreColonia = colonia.NOMBRE?.Trim() ?? "-";
                }
            }


            // ==========================================
            // 8. CORREO - MAIL
            // ==========================================

            var datosContacto = await _context.MAIL
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.RPU.Trim() == rpu);


            // ==========================================
            // 9. TELÉFONO - CATAL22
            // ==========================================

            var datosTelefono = await _context.CATAL22s
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.RPU.Trim() == rpu);

            string telefono = datosTelefono?.TELEFONO?.Trim() ?? "-";


            // ==========================================
            // 10. CELULAR - CATAL2C
            // ==========================================

            var datosCelular = await _context.CATAL2Cs
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.I2C_RPU.Trim() == rpu);

            string celular = datosCelular?.I2C_TELEFONO_CEL?.Trim() ?? "-";


            // ==========================================
            // 11. ADEUDOS - CATAL4
            // ==========================================

            int[] estatusAdeudo =
            {
             0, 5, 9,
                11, 17, 18, 61,
                    62, 63, 73, 76,
                        78, 85, 87, 96
            };

            int[] tiposAdeudoValidos = { 1, 3 };

            var listaAdeudosBase = await _context.CATAL4s
                .AsNoTracking()
                .Where(x =>
                    x.i4_rpu == rpu &&
                    x.i4_sts.HasValue)
                .ToListAsync();

            var listaAdeudos = listaAdeudosBase
                .Where(x =>
                    estatusAdeudo.Contains(x.i4_sts.Value) &&
                    tiposAdeudoValidos.Contains(x.i4_tipo_ade))
                .ToList();


            // ==========================================
            // 12. DESCUENTOS - CATAL9
            // ==========================================

            double descuentoTotal =
                await ObtenerTotalDescuentoAsync(rpu, listaAdeudos);


            double adeudos =
                listaAdeudos.Sum(x => x.i4_total ?? 0)
                - descuentoTotal;


            int cantAde = listaAdeudos.Count;


            // ==========================================
            // 13. REGRESAMOS TODO EL EXPEDIENTE
            // ==========================================

            return new ExpedienteExcelDto
            {
                RPU = datosCliente.c2s_rpu?.Trim() ?? "-",

                NumCta = numeroCuentaCalculado,

                Nombre = datosCliente.c2s_nombre?.Trim()
                    ?? "SIN NOMBRE REGISTRADO",

                Empresa = datosCliente.c2s_empresa?.Trim()
                    ?? "0",

                DescripcionEmpresa = descripcionEmpresa,

                Tarifa = datosCliente.c2s_tarifa?.Trim()
                    ?? "-",

                EnvioRecibo = datosCliente.c2s_envio_recibo?.Trim()
                    ?? "-",

                RFC = datosCliente.c2s_rfc?.Trim()
                    ?? "SIN RFC",

                TipoServicio = tipoServicio,

                DescripcionTipoServicio = descripcionTipoServicio,

                Mail = datosContacto?.MAIL1?.Trim()
                    ?? "-",

                Direccion = datosCliente.c2s_direccion?.Trim()
                    ?? "-",

                Colonia = datosCliente.c2s_colonia?.Trim()
                    ?? "-",

                NombreColonia = nombreColonia,

                CalleAd1 = datosCliente.c2s_calle_ad1?.Trim()
                    ?? "-",

                CalleAd2 = datosCliente.c2s_calle_ad2?.Trim()
                    ?? "-",

                // ==========================================
                // MUNICIPIO CORREGIDO
                // ==========================================

                Municipio = municipio,

                NombreMunicipio = nombreMunicipio,

                Giro = datosCliente.c2s_giro?.Trim()
                    ?? "-",

                Telefono = telefono,

                Celular = celular,

                Adeudo = adeudos.ToString("0.00"),

                CantAde = cantAde.ToString()
            };
        }

        [HttpPost]
        public async Task<IActionResult> AgregarRpu(string rpu)
        {
            if (string.IsNullOrWhiteSpace(rpu))
            {
                return Json(new { success = false, message = "RPU inválido." });
            }

            rpu = rpu.Trim();
            var rpus = GetSelectedRpus();

            if (rpus.Contains(rpu))
            {
                return Json(new { success = false, message = "El RPU ya ha sido seleccionado anteriormente." });
            }

            var cliente = await _context.CATAL2s.AsNoTracking()
                .FirstOrDefaultAsync(c => c.c2s_rpu.Trim() == rpu);

            if (cliente == null)
            {
                return Json(new { success = false, message = "El RPU no existe en la base de datos." });
            }

            rpus.Add(rpu);
            SaveSelectedRpus(rpus);

            return Json(new
            {
                success = true,
                message = "Expediente agregado correctamente.",
                count = rpus.Count,
                cliente = new
                {
                    rpu = cliente.c2s_rpu.Trim(),
                    nombre = cliente.c2s_nombre != null ? cliente.c2s_nombre.Trim() : "SIN NOMBRE REGISTRADO",
                    rfc = cliente.c2s_rfc ?? "SIN RFC",
                    tarifa = cliente.c2s_tarifa ?? "-"
                }
            });
        }

        [HttpPost]
        public IActionResult QuitarRpu(string rpu)
        {
            if (string.IsNullOrWhiteSpace(rpu))
            {
                return Json(new { success = false, message = "RPU inválido." });
            }

            rpu = rpu.Trim();
            var rpus = GetSelectedRpus();

            if (!rpus.Contains(rpu))
            {
                return Json(new { success = false, message = "El RPU no se encuentra en la lista de seleccionados." });
            }

            rpus.Remove(rpu);
            SaveSelectedRpus(rpus);

            return Json(new
            {
                success = true,
                message = "Expediente quitado correctamente.",
                count = rpus.Count
            });
        }

        [HttpGet]
        public async Task<IActionResult> ExportarTodosExcel()
        {
            var rpus = GetSelectedRpus();
            if (rpus.Count == 0)
            {
                return RedirectToAction(nameof(Index));
            }

            using (var workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("Expedientes Seleccionados");

                string[] headers =
                {
                  "RPU",
                  "NumCta",
                  "Nombre",
                  "Empresa",
                  "Descripcion de la Empresa",
                  "Tarifa",
                  "Envio Recibo",
                  "RFC",
                  "Tipo servicio",
                  "Descripcion del tipo de servicio",
                  "Mail",
                  "Direccion",
                  "Colonia",
                  "Nombre de la colonia",
                  "Calle Ad1",
                  "Calle Ad2",
                  "Municipio",
                  "Nombre del Municipio",
                  "Giro",
                  "Telefono",
                  "Celular",
                  "Adeudo",
                  "CantAde"
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    ws.Cell(1, i + 1).Value = headers[i];
                    ws.Cell(1, i + 1).Style.Font.Bold = true;
                    ws.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#212529");
                    ws.Cell(1, i + 1).Style.Font.FontColor = XLColor.White;
                }

                int rowIdx = 2;
                foreach (var rpu in rpus)
                {
                    var exp = await ObtenerDatosExpedienteAsync(rpu);
                    if (exp == null) continue;

                    ws.Cell(rowIdx, 1).Value = exp.RPU;
                    ws.Cell(rowIdx, 2).Value = exp.NumCta;
                    ws.Cell(rowIdx, 3).Value = exp.Nombre;
                    ws.Cell(rowIdx, 4).Value = exp.Empresa;
                    ws.Cell(rowIdx, 5).Value = exp.DescripcionEmpresa;
                    ws.Cell(rowIdx, 6).Value = exp.Tarifa;
                    ws.Cell(rowIdx, 7).Value = exp.EnvioRecibo;
                    ws.Cell(rowIdx, 8).Value = exp.RFC;
                    ws.Cell(rowIdx, 9).Value = exp.TipoServicio;
                    ws.Cell(rowIdx, 10).Value = exp.DescripcionTipoServicio;
                    ws.Cell(rowIdx, 11).Value = exp.Mail;
                    ws.Cell(rowIdx, 12).Value = exp.Direccion;
                    ws.Cell(rowIdx, 13).Value = exp.Colonia;
                    ws.Cell(rowIdx, 14).Value = exp.NombreColonia;
                    ws.Cell(rowIdx, 15).Value = exp.CalleAd1;
                    ws.Cell(rowIdx, 16).Value = exp.CalleAd2;
                    ws.Cell(rowIdx, 17).Value = exp.Municipio;
                    ws.Cell(rowIdx, 18).Value = exp.NombreMunicipio;
                    ws.Cell(rowIdx, 19).Value = exp.Giro;
                    ws.Cell(rowIdx, 20).Value = exp.Telefono;
                    ws.Cell(rowIdx, 21).Value = exp.Celular;

                    if (double.TryParse(exp.Adeudo, out double adeudo))
                    {
                        ws.Cell(rowIdx, 22).Value = adeudo;
                        ws.Cell(rowIdx, 22).Style.NumberFormat.Format = "$#,##0.00";
                    }
                    else
                    {
                        ws.Cell(rowIdx, 22).Value = exp.Adeudo;
                    }

                    if (int.TryParse(exp.CantAde, out int cantAde))
                    {
                        ws.Cell(rowIdx, 23).Value = cantAde;
                    }
                    else
                    {
                        ws.Cell(rowIdx, 23).Value = exp.CantAde;
                    }

                    rowIdx++;
                }

                ws.Columns().AdjustToContents();

                HttpContext.Session.Remove("SelectedRpus");

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    string nombreArchivo = $"Expedientes_Seleccionados_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                    return File(
                        content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        nombreArchivo
                    );
                }
            }
        }

        [HttpPost]
        public async Task<IActionResult> ExportarListaExcel(string listadoRpus)
        {
            if (string.IsNullOrWhiteSpace(listadoRpus))
            {
                TempData["Error"] = "Debe pegar al menos un RPU.";
                return RedirectToAction(nameof(Index));
            }

            var rpus = listadoRpus
                .Split(new[] { '\r', '\n', ',', ';', '\t', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .ToList();

            if (!rpus.Any())
            {
                TempData["Error"] = "No se encontraron RPUs válidos.";
                return RedirectToAction(nameof(Index));
            }

            using (var workbook = new XLWorkbook())
            {
                var wsResumen = workbook.Worksheets.Add("Resumen");
                var ws = workbook.Worksheets.Add("Listado de Clientes");

                string[] headers =
                 {
                  "RPU",
                  "NumCta",
                  "Nombre",
                  "Empresa",
                  "Descripcion de la Empresa",
                  "Tarifa",
                  "Envio Recibo",
                  "RFC",
                  "Tipo servicio",
                  "Descripcion del tipo de servicio",
                  "Mail",
                  "Direccion",
                  "Colonia",
                  "Nombre de la colonia",
                  "Calle Ad1",
                  "Calle Ad2",
                  "Municipio",
                  "Nombre del Municipio",
                  "Giro",
                  "Telefono",
                  "Celular",
                  "Adeudo",
                  "CantAde"
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    ws.Cell(1, i + 1).Value = headers[i];
                    ws.Cell(1, i + 1).Style.Font.Bold = true;
                    ws.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#212529");
                    ws.Cell(1, i + 1).Style.Font.FontColor = XLColor.White;
                }
                ws.Range(1, 1, 1, headers.Length)
                    .Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                ws.Range(1, 1, 1, headers.Length)
                    .Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                int rowIdx = 2;

                List<string> rpusEncontrados = new();
                List<string> rpusNoEncontrados = new();

                // AQUÍ VAMOS A RECORRER TODOS LOS RPUS
                foreach (var rpu in rpus)
                {
                    var exp = await ObtenerDatosExpedienteAsync(rpu);

                    if (exp == null)
                    {
                        rpusNoEncontrados.Add(rpu);
                        continue;
                    }

                    rpusEncontrados.Add(rpu);

                    ws.Cell(rowIdx, 1).Value = exp.RPU;
                    ws.Cell(rowIdx, 2).Value = exp.NumCta;
                    ws.Cell(rowIdx, 3).Value = exp.Nombre;
                    ws.Cell(rowIdx, 4).Value = exp.Empresa;
                    ws.Cell(rowIdx, 5).Value = exp.DescripcionEmpresa;
                    ws.Cell(rowIdx, 6).Value = exp.Tarifa;
                    ws.Cell(rowIdx, 7).Value = exp.EnvioRecibo;
                    ws.Cell(rowIdx, 8).Value = exp.RFC;
                    ws.Cell(rowIdx, 9).Value = exp.TipoServicio;
                    ws.Cell(rowIdx, 10).Value = exp.DescripcionTipoServicio;
                    ws.Cell(rowIdx, 11).Value = exp.Mail;
                    ws.Cell(rowIdx, 12).Value = exp.Direccion;
                    ws.Cell(rowIdx, 13).Value = exp.Colonia;
                    ws.Cell(rowIdx, 14).Value = exp.NombreColonia;
                    ws.Cell(rowIdx, 15).Value = exp.CalleAd1;
                    ws.Cell(rowIdx, 16).Value = exp.CalleAd2;
                    ws.Cell(rowIdx, 17).Value = exp.Municipio;
                    ws.Cell(rowIdx, 18).Value = exp.NombreMunicipio;
                    ws.Cell(rowIdx, 19).Value = exp.Giro;
                    ws.Cell(rowIdx, 20).Value = exp.Telefono;
                    ws.Cell(rowIdx, 21).Value = exp.Celular;

                    if (double.TryParse(exp.Adeudo, out double adeudoExcel))
                    {
                        ws.Cell(rowIdx, 22).Value = adeudoExcel;
                        ws.Cell(rowIdx, 22).Style.NumberFormat.Format = "$#,##0.00";
                    }
                    else
                    {
                        ws.Cell(rowIdx, 22).Value = exp.Adeudo;
                    }

                    if (int.TryParse(exp.CantAde, out int cantAdeExcel))
                    {
                        ws.Cell(rowIdx, 23).Value = cantAdeExcel;
                    }
                    else
                    {
                        ws.Cell(rowIdx, 23).Value = exp.CantAde;
                    }

                    rowIdx++;
                }

                ws.Rows().Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                ws.Row(1).Height = 30;
                ws.SheetView.FreezeRows(1);

                // Un poco de espacio extra
                ws.Column(3).Width = 40;

                ws.Column(1).Width = 18;   // RPU
                ws.Column(2).Width = 18;   // NumCta
                ws.Column(3).Width = 40;   // Nombre
                ws.Column(4).Width = 18;   // Empresa
                ws.Column(5).Width = 35;   // Descripcion de la Empresa
                ws.Column(6).Width = 10;   // Tarifa
                ws.Column(7).Width = 18;   // Envio Recibo
                ws.Column(8).Width = 20;   // RFC
                ws.Column(9).Width = 18;   // Tipo servicio
                ws.Column(10).Width = 35;  // Descripcion tipo servicio
                ws.Column(11).Width = 35;  // Mail
                ws.Column(12).Width = 45;  // Direccion
                ws.Column(13).Width = 25;  // Colonia
                ws.Column(14).Width = 30;  // Nombre colonia
                ws.Column(15).Width = 28;  // Calle Ad1
                ws.Column(16).Width = 28;  // Calle Ad2
                ws.Column(17).Width = 18;  // Municipio
                ws.Column(18).Width = 30;  // Nombre municipio
                ws.Column(19).Width = 18;  // Giro
                ws.Column(20).Width = 20;  // Telefono
                ws.Column(21).Width = 20;  // Celular
                ws.Column(22).Width = 18;  // Adeudo
                ws.Column(23).Width = 12;  // CantAde

                if (rpusNoEncontrados.Any())
                {
                    var wsErrores = workbook.Worksheets.Add("RPUs No Encontrados");

                    wsErrores.Cell(1, 1).Value = "RPUs que no fueron encontrados";
                    wsErrores.Cell(1, 1).Style.Font.Bold = true;
                    wsErrores.Cell(1, 1).Style.Fill.BackgroundColor = XLColor.Red;
                    wsErrores.Cell(1, 1).Style.Font.FontColor = XLColor.White;

                    int fila = 2;

                    foreach (var rpu in rpusNoEncontrados)
                    {
                        wsErrores.Cell(fila++, 1).Value = rpu;
                    }

                    wsErrores.Columns().AdjustToContents();
                }

                // Título
                wsResumen.Range("A1:B1").Merge();
                wsResumen.Cell("A1").Value = "RESUMEN DE EXPORTACIÓN";
                wsResumen.Cell("A1").Style.Font.Bold = true;
                wsResumen.Cell("A1").Style.Font.FontSize = 18;
                wsResumen.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                wsResumen.Cell("A1").Style.Fill.BackgroundColor = XLColor.DarkGreen;
                wsResumen.Cell("A1").Style.Font.FontColor = XLColor.White;

                // Datos
                wsResumen.Cell("A3").Value = "Total de RPUs ingresados:";
                wsResumen.Cell("B3").Value = rpus.Count;

                wsResumen.Cell("A4").Value = "Clientes encontrados:";
                wsResumen.Cell("B4").Value = rpusEncontrados.Count;

                wsResumen.Cell("A5").Value = "RPUs no encontrados:";
                wsResumen.Cell("B5").Value = rpusNoEncontrados.Count;

                wsResumen.Cell("A6").Value = "Fecha de exportación:";
                wsResumen.Cell("B6").Value = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

                // Estilo de etiquetas
                wsResumen.Range("A3:A6").Style.Font.Bold = true;
                wsResumen.Range("A3:A6").Style.Fill.BackgroundColor = XLColor.LightGray;

                // Bordes
                wsResumen.Range("A3:B6").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                wsResumen.Range("A3:B6").Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                // Ancho fijo
                wsResumen.Column(1).Width = 35;
                wsResumen.Column(2).Width = 25;

                // Centrar valores
                wsResumen.Column(2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                wsResumen.SheetView.FreezeRows(1);

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();

                    string nombreArchivo = $"Listado_Clientes_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                    return File(
                        content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        nombreArchivo
                    );
                }
            }
        }
    }
}