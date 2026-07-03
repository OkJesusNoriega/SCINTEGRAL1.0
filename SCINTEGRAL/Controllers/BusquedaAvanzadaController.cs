using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SCINTEGRAL.Datos;
using SCINTEGRAL.Models;
using SCINTEGRAL.ViewModels;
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

            if (!string.IsNullOrWhiteSpace(filtro.CriterioRPU))
            {
                query = query.Where(c => c.c2s_rpu.Contains(filtro.CriterioRPU.Trim()));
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
            if (string.IsNullOrEmpty(rpu))
            {
                return RedirectToAction(nameof(Index));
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

            expediente.HistorialFacturacion = await _context.CATAL9s.AsNoTracking()
                .Where(c => c.i9_rpu == rpu)
                .Select(c => new FacturacionItemViewModel
                {
                    Periodo = c.i9_fecha_fac,
                    ImporteFacturado = c.i9_energia,
                    ImportePagado = (c.i9_saldo == 0) ? c.i9_energia : 0,
                    Saldo = c.i9_saldo,
                    FechaVencimiento = c.i9_fecha_ven,
                    Estatus = c.i9_sts != null ? c.i9_sts.ToString() : ""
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

            if (expediente.HistorialFacturacion.Any())
            {
                expediente.SaldoTotal = expediente.HistorialFacturacion.Sum(f => f.Saldo ?? 0);
                expediente.CantAdeudos = expediente.HistorialFacturacion.Count(f => f.Saldo > 0);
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

            double adeudos = listaAdeudos.Sum(x => x.i4_total ?? 0);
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
                  { "Empresa", "0" },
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
                  { "Teléfono", datosContacto?.TELEFONO_PARTICULAR },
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

        private async Task<ExpedienteExcelDto> ObtenerDatosExpedienteAsync(string rpu)
        {
            rpu = rpu?.Trim();
            if (string.IsNullOrEmpty(rpu)) return null;

            var datosCliente = await _context.CATAL2s.AsNoTracking().FirstOrDefaultAsync(c => c.c2s_rpu.Trim() == rpu);
            if (datosCliente == null) return null;

            var catal5 = await _context.CATAL5s.AsNoTracking().FirstOrDefaultAsync(c => c.i5_rpu.Trim() == rpu);
            var datosFiscales = await _context.DATOS_FISCALEs.AsNoTracking().FirstOrDefaultAsync(df => df.df_rpu.Trim() == rpu);
            var datosContacto = await _context.MAIL.AsNoTracking().FirstOrDefaultAsync(m => m.RPU.Trim() == rpu);

            string numeroCuentaCalculado = catal5 != null
                ? $"{(catal5.i5_ciclo ?? "").Trim()}{(catal5.i5_division ?? "").Trim()}{(catal5.i5_zona ?? "").Trim()}{(catal5.i5_agencia ?? "").Trim()}{(catal5.i5_poblacion ?? "").Trim()}{(catal5.i5_ruta ?? "").Trim()}{(catal5.i5_folio ?? "").Trim()}"
                : "-";

            var catal2a = await _context.CATAL2As
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.i2a_rpu.Trim() == rpu);

            // 🔥 CORRECCIÓN AQUÍ TAMBIÉN (Mismo Join problemático reparado)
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

            double adeudos = listaAdeudos.Sum(x => x.i4_total ?? 0);
            int cantAde = listaAdeudos.Count;

            return new ExpedienteExcelDto
            {
                RPU = datosCliente.c2s_rpu.Trim(),
                NumCta = numeroCuentaCalculado,
                Nombre = datosCliente.c2s_nombre != null ? datosCliente.c2s_nombre.Trim() : "SIN NOMBRE REGISTRADO",
                Empresa = "0",
                Tarifa = datosCliente.c2s_tarifa ?? "-",
                EnvioRecibo = datosCliente.c2s_envio_recibo ?? "-",
                RFC = datosCliente.c2s_rfc ?? "SIN RFC",
                TipoServicio = catal2a?.i2a_tipo_servicio?.ToString() ?? "-",
                Mail = datosContacto?.MAIL1 ?? "-",
                Direccion = datosCliente.c2s_direccion ?? "-",
                Colonia = datosCliente.c2s_colonia ?? "-",
                CalleAd1 = datosCliente.c2s_calle_ad1 ?? "-",
                CalleAd2 = datosCliente.c2s_calle_ad2 ?? "-",
                Municipio = municipio ?? "-",
                Giro = datosCliente.c2s_giro ?? "-",
                Telefono = datosContacto?.TELEFONO_PARTICULAR ?? "-",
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

                string[] headers = {
                    "RPU", "NumCta", "Nombre", "Empresa", "Tarifa", "Envío Recibo", "RFC",
                    "Tipo Servicio", "Mail", "Dirección", "Colonia", "Calle Ad1", "Calle Ad2",
                    "Municipio", "Giro", "Teléfono", "Adeudo", "CantAde"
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
                    ws.Cell(rowIdx, 5).Value = exp.Tarifa;
                    ws.Cell(rowIdx, 6).Value = exp.EnvioRecibo;
                    ws.Cell(rowIdx, 7).Value = exp.RFC;
                    ws.Cell(rowIdx, 8).Value = exp.TipoServicio;
                    ws.Cell(rowIdx, 9).Value = exp.Mail;
                    ws.Cell(rowIdx, 10).Value = exp.Direccion;
                    ws.Cell(rowIdx, 11).Value = exp.Colonia;
                    ws.Cell(rowIdx, 12).Value = exp.CalleAd1;
                    ws.Cell(rowIdx, 13).Value = exp.CalleAd2;
                    ws.Cell(rowIdx, 14).Value = exp.Municipio;
                    ws.Cell(rowIdx, 15).Value = exp.Giro;
                    ws.Cell(rowIdx, 16).Value = exp.Telefono;

                    if (double.TryParse(exp.Adeudo, out double adeudoVal))
                    {
                        ws.Cell(rowIdx, 17).Value = adeudoVal;
                        ws.Cell(rowIdx, 17).Style.NumberFormat.Format = "$#,##0.00";
                    }
                    else
                    {
                        ws.Cell(rowIdx, 17).Value = exp.Adeudo;
                    }

                    if (int.TryParse(exp.CantAde, out int cantAdeVal))
                    {
                        ws.Cell(rowIdx, 18).Value = cantAdeVal;
                    }
                    else
                    {
                        ws.Cell(rowIdx, 18).Value = exp.CantAde;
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
    }
}