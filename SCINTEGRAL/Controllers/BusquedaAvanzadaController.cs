using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SCINTEGRAL.Datos;
using SCINTEGRAL.ViewModels;
using System.IO;

namespace SCINTEGRAL.Controllers
{
    public class BusquedaAvanzadaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BusquedaAvanzadaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==================== INICIO DEL CAMBIO ====================

        // PASO 1: Página principal (Carga inicial vacía)
        public async Task<IActionResult> Index()
        {
            ViewBag.Coincidencias = null;
            return View(new FiltroBusquedaModel());
        }

        // PASO 1.5: Procesamiento del formulario de búsqueda
        [HttpGet]
        public async Task<IActionResult> BuscarClientes(FiltroBusquedaModel filtro)
        {
            // Si el filtro viene nulo o ambos criterios vacíos, regresamos directo
            if (filtro == null || (string.IsNullOrWhiteSpace(filtro.CriterioRPU) && string.IsNullOrWhiteSpace(filtro.CriterioNombre)))
            {
                ViewBag.Coincidencias = null;
                return View("Index");
            }

            // Iniciamos la consulta apuntando a CATAL2 para obtener los datos comerciales
            var query = _context.CATAL2s.AsNoTracking().AsQueryable();

            // 1. Filtrar por RPU si el usuario lo ingresó
            if (!string.IsNullOrWhiteSpace(filtro.CriterioRPU))
            {
                query = query.Where(c => c.c2s_rpu.Contains(filtro.CriterioRPU.Trim()));
            }
            // 2. Filtrar por Nombre si ingresó texto y no RPU
            else if (!string.IsNullOrWhiteSpace(filtro.CriterioNombre))
            {
                var palabras = filtro.CriterioNombre.ToUpper().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (var palabra in palabras)
                {
                    query = query.Where(c => c.c2s_nombre.ToUpper().Contains(palabra));
                }
            }

            // 3. Proyectar los resultados limitando a un top 50 por rendimiento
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

            // Asignamos la lista resultante a la bolsa que lee la vista Index.cshtml
            ViewBag.Coincidencias = resultados;

            // Regresa a la vista Index manteniendo los campos llenos en el formulario
            return View("Index", filtro);
        }

        // ==================== FIN DEL CAMBIO ====================

        public async Task<IActionResult> DetalleConsolidado(string rpu)
        {
            if (string.IsNullOrEmpty(rpu))
            {
                return RedirectToAction(nameof(Index));
            }

            // 1. Obtener los datos reales del cliente desde CATAL2
            var datosCliente = await _context.CATAL2s.AsNoTracking()
                .FirstOrDefaultAsync(c => c.c2s_rpu == rpu);

            if (datosCliente == null)
            {
                return NotFound($"No se encontró ningún cliente registrado con el RPU: {rpu}");
            }

            // 2. Obtener los campos de CATAL5 para el número de cuenta
            var catal5 = await _context.CATAL5s.AsNoTracking()
                .FirstOrDefaultAsync(c => c.i5_rpu == rpu);

            string numeroCuentaCalculado = "-";
            if (catal5 != null)
            {
                numeroCuentaCalculado = $"{catal5.i5_ciclo ?? ""}{catal5.i5_division ?? ""}{catal5.i5_zona ?? ""}{catal5.i5_agencia ?? ""}{catal5.i5_poblacion ?? ""}{catal5.i5_ruta ?? ""}{catal5.i5_folio ?? ""}";
            }

            // 3. NUEVA LÓGICA: Verificar estatus basándonos en CATAL4 (Historial de Adeudos)
            // Buscamos si existe algún registro de adeudo cuyo estatus indique que sigue pendiente/activo (ej. i4_sts == 1 o el código que use tu BD para adeudo activo)
            var tieneAdeudosActivos = await _context.CATAL4s.AsNoTracking()
                .AnyAsync(a => a.i4_rpu == rpu && a.i4_sts == 1); // Cambia el '1' si el código de adeudo pendiente es diferente

            // Si tiene adeudos en CATAL4 determinamos su etiqueta para la vista
            string estatusFinal = tieneAdeudosActivos ? "ACTIVO" : "INACTIVO";

            // 4. Consultar Datos Fiscales y de Contacto
            var datosFiscales = await _context.DATOS_FISCALEs.AsNoTracking()
                .FirstOrDefaultAsync(df => df.df_rpu == rpu);

            var datosContacto = await _context.MAIL.AsNoTracking()
                .FirstOrDefaultAsync(m => m.RPU == rpu);

            // 5. Sacar el número de medidor desde la tabla CATALL
            var registroMedidor = await _context.CATALLs.AsNoTracking()
                .Where(l => l.RPU == rpu)
                .FirstOrDefaultAsync();

            // 6. Construcción completa del expediente para la vista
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

                // LE ASIGNAMOS EL VALOR QUE LA VISTA EVALÚA ("ACTIVO" o "INACTIVO")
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

            // ... (El resto del código de CATAL9 y CATALL de tu método se queda exactamente igual) ...

            // 7. Cargar desde CATAL9 (Historial Facturación)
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

            // 8. Cargar desde CATALL (Historial Lecturas)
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

            // 1. Obtener la información del cliente
            var datosCliente = await _context.CATAL2s.AsNoTracking().FirstOrDefaultAsync(c => c.c2s_rpu.Trim() == rpu.Trim());
            if (datosCliente == null) return NotFound("Cliente no encontrado.");

            var catal5 = await _context.CATAL5s.AsNoTracking().FirstOrDefaultAsync(c => c.i5_rpu.Trim() == rpu.Trim());
            var datosFiscales = await _context.DATOS_FISCALEs.AsNoTracking().FirstOrDefaultAsync(df => df.df_rpu.Trim() == rpu.Trim());
            var datosContacto = await _context.MAIL.AsNoTracking().FirstOrDefaultAsync(m => m.RPU.Trim() == rpu.Trim());

            string numeroCuentaCalculado = catal5 != null
                ? $"{(catal5.i5_ciclo ?? "").Trim()}{(catal5.i5_division ?? "").Trim()}{(catal5.i5_zona ?? "").Trim()}{(catal5.i5_agencia ?? "").Trim()}{(catal5.i5_poblacion ?? "").Trim()}{(catal5.i5_ruta ?? "").Trim()}{(catal5.i5_folio ?? "").Trim()}"
                : "-";

            // NUEVAS CONSULTAS AGREGADAS ANTES DEL EXCEL
            var catal2a = await _context.CATAL2As
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.i2a_rpu.Trim() == rpu.Trim());

            var municipio = await (from c5 in _context.CATAL5s
                                   join c1 in _context.CATAL1s
                                   on new
                                   {
                                       Division = c5.i5_division,
                                       Zona = c5.i5_zona,
                                       Agencia = c5.i5_agencia,
                                       Poblacion = c5.i5_poblacion,
                                       Ruta = c5.i5_ruta,
                                       Ciclo = c5.i5_ciclo
                                   }
                                   equals new
                                   {
                                       Division = c1.c1_division,
                                       Zona = c1.c1_zona,
                                       Agencia = c1.c1_agencia,
                                       Poblacion = c1.c1_poblacion,
                                       Ruta = c1.c1_ruta,
                                       Ciclo = c1.c1_ciclo
                                   }
                                   where c5.i5_rpu.Trim() == rpu.Trim()
                                   select c1.c1_mpio)
                       .FirstOrDefaultAsync();

            // ==================== ADEUDOS ====================

            // Status que cuentan como adeudo
            int[] estatusAdeudo =
            {
              0, 5, 9, 11, 17, 18, 61, 62, 63, 73, 76, 78, 85, 87, 96
            };

            // Tipos de adeudo válidos indicados por el ingeniero
            int[] tiposAdeudoValidos =
            {
               1, 3
            };

            // 1. Traemos de la base de datos SOLO los registros de este RPU específico
            // (Evitamos pasarle los arreglos a SQL para que no intente usar el caracter '$')
            var listaAdeudosBase = await _context.CATAL4s
                .AsNoTracking()
                .Where(x => x.i4_rpu == rpu && x.i4_sts.HasValue)
                .ToListAsync();

            // 2. Aplicamos los filtros de 'estatusAdeudo' y 'tiposAdeudoValidos' aquí en C# (en memoria)
            var listaAdeudos = listaAdeudosBase
                .Where(x => estatusAdeudo.Contains(x.i4_sts.Value) && tiposAdeudoValidos.Contains(x.i4_tipo_ade))
                .ToList();

            // Sumar el importe (este código se queda igual que antes)
            double adeudos = listaAdeudos.Sum(x => x.i4_total ?? 0);

            // Contar la cantidad de adeudos (este código se queda igual que antes)
            int cantAde = listaAdeudos.Count;

            // 2. CREAR EL LIBRO DE EXCEL
            using (var workbook = new XLWorkbook())
            {
                // PESTAÑA 1: RESUMEN DEL CLIENTE (Única pestaña que se conserva)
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

                // 3. DESCARGAR EL ARCHIVO AL NAVEGADOR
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

    }
}