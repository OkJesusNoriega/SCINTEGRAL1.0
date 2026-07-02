using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SCINTEGRAL.Datos; // Apunta a tu carpeta de datos
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace SCINTEGRAL.Controllers
{
    public class ReporteController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Inyectamos el DbContext real de SCINTEGRAL
        public ReporteController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> DescargarPDF(string rpu, string tipo)
        {
            if (string.IsNullOrEmpty(rpu))
            {
                return RedirectToAction("Index", "BusquedaAvanzada");
            }

            // =================================================================
            // 1. REPLICAR CONSULTAS DE BASE DE DATOS (Exactamente como en tu Web)
            // =================================================================

            // Datos comerciales básicos
            var datosCliente = await _context.CATAL2s.AsNoTracking()
                .FirstOrDefaultAsync(c => c.c2s_rpu == rpu);

            if (datosCliente == null)
            {
                return NotFound($"No se encontró ningún cliente registrado con el RPU: {rpu}");
            }

            // Número de Cuenta desde CATAL5
            var catal5 = await _context.CATAL5s.AsNoTracking()
                .FirstOrDefaultAsync(c => c.i5_rpu == rpu);

            string numeroCuentaCalculado = "-";
            if (catal5 != null)
            {
                numeroCuentaCalculado = $"{catal5.i5_ciclo ?? ""}{catal5.i5_division ?? ""}{catal5.i5_zona ?? ""}{catal5.i5_agencia ?? ""}{catal5.i5_poblacion ?? ""}{catal5.i5_ruta ?? ""}{catal5.i5_folio ?? ""}";
            }

            // Datos de contacto y Medidor
            var datosContacto = await _context.MAIL.AsNoTracking()
                .FirstOrDefaultAsync(m => m.RPU == rpu);

            var registroMedidor = await _context.CATALLs.AsNoTracking()
                .Where(l => l.RPU == rpu)
                .FirstOrDefaultAsync();

            string medidorNumero = registroMedidor != null ? registroMedidor.NUMED : "NO ASIGNADO";
            string nombreCliente = !string.IsNullOrWhiteSpace(datosCliente.c2s_nombre) ? datosCliente.c2s_nombre.Trim() : "SIN NOMBRE REGISTRADO";

            // Historial de Facturación real desde CATAL9
            var historialFacturacion = await _context.CATAL9s.AsNoTracking()
                .Where(c => c.i9_rpu == rpu)
                .Select(c => new
                {
                    Periodo = c.i9_fecha_fac.ToString("MM/yyyy"),
                    ImporteFacturado = c.i9_energia ?? 0,
                    ImportePagado = (c.i9_saldo == 0) ? (c.i9_energia ?? 0) : 0,
                    Saldo = c.i9_saldo ?? 0,
                    Vencimiento = c.i9_fecha_ven.HasValue && c.i9_fecha_ven.Value.Year < 2040 ? c.i9_fecha_ven.Value.ToString("dd/MM/yyyy") : "-",
                    Estatus = c.i9_sts != null ? c.i9_sts.ToString() : ""
                })
                .ToListAsync();

            // Historial de Lecturas real desde CATALL
            var historialLecturas = await _context.CATALLs.AsNoTracking()
                .Where(c => c.RPU == rpu)
                .Select(c => new
                {
                    Periodo = c.AAMM_FAC != null ? c.AAMM_FAC.ToString() : "-",
                    LecturaActual = c.LECTURA != null ? c.LECTURA.ToString() : "0",
                    LecturaAnterior = "0",
                    ConsumoKwh = c.CONSUMO != null ? c.CONSUMO.ToString() : "0",
                    TipoMov = c.TIPO_MOV != null ? c.TIPO_MOV.ToString() : "-",
                    Fecha = c.FF_HH.HasValue ? c.FF_HH.Value.ToString("dd/MM/yyyy HH:mm") : "-"
                })
                .ToListAsync();

            // Cálculos del Resumen Financiero
            double saldoTotalAdeudado = historialFacturacion.Sum(f => f.Saldo);
            int cantidadAdeudos = historialFacturacion.Count(f => f.Saldo > 0);

            // =================================================================
            // 2. GENERACIÓN DEL ARCHIVO DINÁMICO EN MEMORIA CON QUESTPDF
            // =================================================================
            QuestPDF.Settings.License = LicenseType.Community;

            byte[] pdfBytes = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(1.5f, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(9));

                    // ---------------------------------------------------------
                    // ENCABEZADO INSTITUCIONAL (Banner Oscuro)
                    // ---------------------------------------------------------
                    page.Header().Background("#1e2229").Padding(12).Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text("SISTEMA INTEGRAL DE CONSULTA").Bold().FontColor("#ffc107").FontSize(8);
                            col.Item().Text($"Expediente del Cliente: {rpu}").Bold().FontColor(Colors.White).FontSize(14);
                            col.Item().Text($"{nombreCliente} | Cuenta: {numeroCuentaCalculado}").FontColor(Colors.Grey.Lighten2).FontSize(9);
                        });
                    });

                    // ---------------------------------------------------------
                    // CUERPO DEL REPORTE
                    // ---------------------------------------------------------
                    page.Content().PaddingVertical(0.8f, Unit.Centimetre).Column(col =>
                    {
                        // Datos del Cliente y Resumen Financiero (Solo si es Completo o Adeudos)
                        if (tipo == "Completo" || tipo == "Adeudos")
                        {
                            col.Item().Text("DATOS GENERALES DEL CLIENTE").Bold().FontSize(11).FontColor("#1e2229");
                            col.Item().PaddingBottom(5).LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten1);

                            col.Item().PaddingBottom(10).Row(row =>
                            {
                                row.RelativeItem().Text(t => {
                                    t.Span("RFC: ").Bold(); t.Span($"{datosCliente.c2s_rfc ?? "SIN RFC"}\n");
                                    t.Span("Medidor: ").Bold(); t.Span($"{medidorNumero}\n");
                                    t.Span("Tarifa: ").Bold(); t.Span($"{datosCliente.c2s_tarifa ?? "-"}");
                                });
                                row.RelativeItem().Text(t => {
                                    t.Span("Dirección: ").Bold(); t.Span($"{datosCliente.c2s_direccion?.Trim()}\n");
                                    t.Span("Colonia: ").Bold(); t.Span($"{datosCliente.c2s_colonia?.Trim()}");
                                });
                            });

                            // Bloque Financiero
                            col.Item().PaddingBottom(15).Background(Colors.Grey.Lighten4).Padding(8).Row(row =>
                            {
                                row.RelativeItem().Text(t => {
                                    t.Span("Saldo Total Adeudado: ").Bold();
                                    t.Span($"{saldoTotalAdeudado:C}").Bold().FontColor(Colors.Red.Medium);
                                });
                                row.RelativeItem().Text(t => {
                                    t.Span("Cantidad de Adeudos: ").Bold();
                                    t.Span($"{cantidadAdeudos}");
                                });
                            });
                        }

                        // --- TABLA 1: FACTURACIÓN Y ADEUDOS ---
                        if ((tipo == "Completo" || tipo == "Adeudos") && historialFacturacion.Any())
                        {
                            col.Item().PaddingTop(5).Text("HISTORIAL DE FACTURACIÓN Y ADEUDOS").Bold().FontSize(11).FontColor("#1e2229");
                            col.Item().PaddingBottom(5).Table(tabla =>
                            {
                                tabla.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(); // Periodo
                                    columns.RelativeColumn(); // Facturado
                                    columns.RelativeColumn(); // Pagado
                                    columns.RelativeColumn(); // Saldo
                                    columns.RelativeColumn(); // Vencimiento
                                    columns.ConstantColumn(30); // Sts
                                });

                                tabla.Header(header =>
                                {
                                    string bg = "#2d3238";
                                    header.Cell().Background(bg).Padding(5).Text("Periodo").Bold().FontColor(Colors.White);
                                    header.Cell().Background(bg).Padding(5).Text("Facturado").Bold().FontColor(Colors.White);
                                    header.Cell().Background(bg).Padding(5).Text("Pagado").Bold().FontColor(Colors.White);
                                    header.Cell().Background(bg).Padding(5).Text("Saldo").Bold().FontColor(Colors.White);
                                    header.Cell().Background(bg).Padding(5).Text("Vencimiento").Bold().FontColor(Colors.White);
                                    header.Cell().Background(bg).Padding(5).Text("Sts").Bold().FontColor(Colors.White).AlignCenter();
                                });

                                foreach (var item in historialFacturacion)
                                {
                                    tabla.Cell().BorderBottom(0.5f, Unit.Point).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(item.Periodo);
                                    tabla.Cell().BorderBottom(0.5f, Unit.Point).BorderColor(Colors.Grey.Lighten2).Padding(4).Text($"{item.ImporteFacturado:C}");
                                    tabla.Cell().BorderBottom(0.5f, Unit.Point).BorderColor(Colors.Grey.Lighten2).Padding(4).Text($"{item.ImportePagado:C}");

                                    // Celda Saldo Dinámica (Rojo si hay saldo pendiente)
                                    var celdaSaldo = tabla.Cell().BorderBottom(0.5f, Unit.Point).BorderColor(Colors.Grey.Lighten2).Padding(4);
                                    if (item.Saldo > 0)
                                        celdaSaldo.Text($"{item.Saldo:C}").Bold().FontColor(Colors.Red.Medium);
                                    else
                                        celdaSaldo.Text($"{item.Saldo:C}");

                                    tabla.Cell().BorderBottom(0.5f, Unit.Point).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(item.Vencimiento);
                                    tabla.Cell().BorderBottom(0.5f, Unit.Point).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(item.Estatus).AlignCenter();
                                }
                            });
                        }

                        // --- TABLA 2: HISTORIAL DE LECTURAS ---
                        if ((tipo == "Completo" || tipo == "Lecturas") && historialLecturas.Any())
                        {
                            col.Item().PaddingTop(15).Text("HISTORIAL DE LECTURAS DEL MEDIDOR").Bold().FontSize(11).FontColor("#1e2229");
                            col.Item().PaddingBottom(5).Table(tabla =>
                            {
                                tabla.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(); // Periodo
                                    columns.RelativeColumn(); // Lectura Act
                                    columns.RelativeColumn(); // Lectura Ant
                                    columns.RelativeColumn(); // Consumo
                                    columns.RelativeColumn(); // Tipo Mov
                                    columns.RelativeColumn(); // Fecha Captura
                                });

                                tabla.Header(header =>
                                {
                                    string bg = "#2d3238";
                                    header.Cell().Background(bg).Padding(5).Text("Periodo").Bold().FontColor(Colors.White);
                                    header.Cell().Background(bg).Padding(5).Text("Lectura Act.").Bold().FontColor(Colors.White);
                                    header.Cell().Background(bg).Padding(5).Text("Lectura Ant.").Bold().FontColor(Colors.White);
                                    header.Cell().Background(bg).Padding(5).Text("Consumo (kWh)").Bold().FontColor(Colors.White);
                                    header.Cell().Background(bg).Padding(5).Text("Tipo Mov.").Bold().FontColor(Colors.White);
                                    header.Cell().Background(bg).Padding(5).Text("Fecha Captura").Bold().FontColor(Colors.White);
                                });

                                foreach (var item in historialLecturas)
                                {
                                    tabla.Cell().BorderBottom(0.5f, Unit.Point).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(item.Periodo);
                                    tabla.Cell().BorderBottom(0.5f, Unit.Point).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(item.LecturaActual);
                                    tabla.Cell().BorderBottom(0.5f, Unit.Point).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(item.LecturaAnterior);
                                    tabla.Cell().BorderBottom(0.5f, Unit.Point).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(item.ConsumoKwh).Bold();
                                    tabla.Cell().BorderBottom(0.5f, Unit.Point).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(item.TipoMov);
                                    tabla.Cell().BorderBottom(0.5f, Unit.Point).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(item.Fecha);
                                }
                            });
                        }
                    });

                    // ---------------------------------------------------------
                    // PIE DE PÁGINA
                    // ---------------------------------------------------------
                    page.Footer().AlignRight().Text(x =>
                    {
                        x.Span("Página ");
                        x.CurrentPageNumber();
                        x.Span(" de ");
                        x.TotalPages();
                    });
                });
            }).GeneratePdf();

            // Retornar archivo PDF real
            string nombreArchivo = $"Reporte_{tipo}_{rpu}_{DateTime.Now:yyyyMMdd}.pdf";
            return File(pdfBytes, "application/pdf", nombreArchivo);
        }
    }
}