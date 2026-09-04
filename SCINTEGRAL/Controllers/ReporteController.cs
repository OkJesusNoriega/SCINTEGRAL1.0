using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SCINTEGRAL.Datos;
using SCINTEGRAL.Helpers;
using SCINTEGRAL.Models;

namespace SCINTEGRAL.Controllers
{
    public class ReporteController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReporteController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> DescargarPDF(string rpu, string tipo)
        {
            // ============================================================
            // 1. VALIDAR RPU
            // ============================================================

            if (string.IsNullOrWhiteSpace(rpu))
            {
                return RedirectToAction("Index", "BusquedaAvanzada");
            }

            rpu = RpuHelper.LimpiarRpu(rpu);

            if (!RpuHelper.EsRpuValido(rpu))
            {
                return NotFound(
                    $"El RPU {rpu} no cumple con la estructura válida de CFE."
                );
            }

            // ============================================================
            // 2. DATOS GENERALES DEL CLIENTE
            // ============================================================

            var datosCliente = await _context.CATAL2s
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.c2s_rpu == rpu);

            if (datosCliente == null)
            {
                return NotFound(
                    $"No se encontró ningún cliente registrado con el RPU: {rpu}"
                );
            }

            // ============================================================
            // 3. NÚMERO DE CUENTA DESDE CATAL5
            // ============================================================

            var catal5 = await _context.CATAL5s
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.i5_rpu == rpu);

            string numeroCuentaCalculado = "-";

            if (catal5 != null)
            {
                numeroCuentaCalculado =
                    $"{catal5.i5_ciclo ?? ""}" +
                    $"{catal5.i5_division ?? ""}" +
                    $"{catal5.i5_zona ?? ""}" +
                    $"{catal5.i5_agencia ?? ""}" +
                    $"{catal5.i5_poblacion ?? ""}" +
                    $"{catal5.i5_ruta ?? ""}" +
                    $"{catal5.i5_folio ?? ""}";
            }

            // ============================================================
            // 4. DATOS DE CONTACTO
            // ============================================================

            var datosContacto = await _context.MAIL
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.RPU == rpu);

            // ============================================================
            // 5. DATOS DEL MEDIDOR
            // ============================================================

            var registroMedidor = await _context.CATALLs
                .AsNoTracking()
                .Where(x => x.RPU == rpu)
                .FirstOrDefaultAsync();

            string medidorNumero =
                registroMedidor != null
                    ? registroMedidor.NUMED
                    : "NO ASIGNADO";

            string nombreCliente =
                !string.IsNullOrWhiteSpace(datosCliente.c2s_nombre)
                    ? datosCliente.c2s_nombre.Trim()
                    : "SIN NOMBRE REGISTRADO";

            // ============================================================
            // 6. OBTENER CATAL4
            //
            // IMPORTANTE:
            // Primero obtenemos CATAL4 directamente.
            // No hacemos JOIN con C4DescEstatus aquí para evitar
            // el error SQL "Incorrect syntax near '$'".
            // ============================================================

            var registrosCatal4 = await _context.CATAL4s
                .AsNoTracking()
                .Where(c => c.i4_rpu == rpu)
                .OrderByDescending(c => c.i4_fecha_ade)
                .ToListAsync();

            // ============================================================


            // ============================================================
            // 7. HISTORIAL DE FACTURACIÓN
            // ============================================================

            var historialFacturacion = registrosCatal4
    .Select(c => new
    {
        Periodo =
            c.i4_fecha_ade.ToString("MM/yyyy"),

        ImporteFacturado =
            c.i4_total ?? 0,

        ImportePagado =
            EstadosFacturacion.EsPagado(c.i4_sts)
                ? (c.i4_total ?? 0)
                : 0,

        Saldo =
            EstadosFacturacion.EsPagado(c.i4_sts)
                ? 0
                : (c.i4_total ?? 0),

        Vencimiento =
            c.i4_periodo_consumo_hasta.HasValue &&
            c.i4_periodo_consumo_hasta.Value.Year < 2040
                ? c.i4_periodo_consumo_hasta.Value
                    .ToString("dd/MM/yyyy")
                : "-",

        // Por el momento no dependemos de C4DescEstatus
        // para que el PDF pueda generarse.
        Estatus =
            c.i4_sts.HasValue
                ? $"Estatus {c.i4_sts.Value}"
                : "-",

        ClaveEstatus =
            c.i4_sts
    })
    .ToList();

            // ============================================================
            // 8. HISTORIAL DE LECTURAS DESDE CATALL
            // ============================================================

            var historialLecturasBase = await _context.CATALLs
                .AsNoTracking()
                .Where(c => c.RPU == rpu)
                .Select(c => new
                {
                    Periodo = c.AAMM_FAC,

                    LecturaActual = c.LECTURA,

                    ConsumoKwh = c.CONSUMO,

                    TipoMov = c.TIPO_MOV,

                    Fecha = c.FF_HH
                })
                .ToListAsync();

            var historialLecturas = historialLecturasBase
                .Select(c => new
                {
                    Periodo =
                        c.Periodo != null
                            ? c.Periodo.ToString()
                            : "-",

                    LecturaActual =
                        c.LecturaActual != null
                            ? c.LecturaActual.ToString()
                            : "0",

                    LecturaAnterior = "0",

                    ConsumoKwh =
                        c.ConsumoKwh != null
                            ? c.ConsumoKwh.ToString()
                            : "0",

                    TipoMov =
                        c.TipoMov != null
                            ? c.TipoMov.ToString()
                            : "-",

                    Fecha =
                        c.Fecha.HasValue
                            ? c.Fecha.Value.ToString(
                                "dd/MM/yyyy HH:mm")
                            : "-"
                })
                .ToList();

            // ============================================================
            // 9. REGLAS EXACTAS DE ADEUDOS
            //
            // MISMAS REGLAS QUE BUSQUEDAAVANZADA
            // ============================================================

            int[] estatusAdeudo =
            {
                0,
                5,
                9,
                11,
                17,
                18,
                61,
                62,
                63,
                73,
                76,
                78,
                85,
                87,
                96
            };

            int[] tiposAdeudoValidos =
            {
                1,
                3
            };

            // ============================================================
            // 10. FILTRAR ADEUDOS
            // ============================================================

            var listaAdeudos = registrosCatal4
                .Where(x =>
                    x.i4_sts.HasValue &&
                    estatusAdeudo.Contains(x.i4_sts.Value) &&
                    tiposAdeudoValidos.Contains(x.i4_tipo_ade))
                .ToList();

            // ============================================================
            // 11. CALCULAR ADEUDO TOTAL
            //
            // MISMA REGLA QUE BUSQUEDAAVANZADA:
            // CATAL4 - movimientos parciales de CATAL9
            // ============================================================

            var movimientosCatal9 = await _context.CATAL9s
                .AsNoTracking()
                .Where(c =>
                    c.i9_rpu == rpu &&
                    c.i9_motivo == "P1" &&
                    c.i9_sufijo > 0)
                .ToListAsync();

            double descuentoTotal = listaAdeudos.Sum(a =>
                movimientosCatal9
                    .Where(c =>
                        c.i9_fecha_fac.Year == a.i4_fecha_ade.Year &&
                        c.i9_fecha_fac.Month == a.i4_fecha_ade.Month &&
                        c.i9_tt_ade == a.i4_tipo_ade &&
                        c.i9_digito == a.i4_digito)
                    .Sum(c => Convert.ToDouble(c.i9_saldo ?? 0))
            );

            double saldoTotalAdeudado =
                listaAdeudos.Sum(x =>
                    Convert.ToDouble(x.i4_total ?? 0))
                - descuentoTotal;

            int cantidadAdeudos =
                listaAdeudos.Count;

            // ============================================================
            // 12. ÚLTIMO PAGO
            // ============================================================

            var ultimoPago = historialFacturacion
                .Where(x => x.Saldo == 0)
                .FirstOrDefault();

            string fechaUltimoPago =
                ultimoPago != null
                    ? ultimoPago.Periodo
                    : "-";

            // ============================================================
            // 13. CONFIGURAR QUESTPDF
            // ============================================================

            QuestPDF.Settings.License = LicenseType.Community;

            byte[] pdfBytes = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);

                    page.Margin(
                        1.5f,
                        Unit.Centimetre
                    );

                    page.PageColor(Colors.White);

                    page.DefaultTextStyle(
                        x => x
                            .FontFamily("Arial")
                            .FontSize(9)
                    );

                    // ====================================================
                    // ENCABEZADO
                    // ====================================================

                    page.Header()
                        .Background("#1e2229")
                        .Padding(12)
                        .Row(row =>
                        {
                            row.RelativeItem()
                                .Column(col =>
                                {
                                    col.Item()
                                        .Text(
                                            "SISTEMA INTEGRAL DE CONSULTA"
                                        )
                                        .Bold()
                                        .FontColor("#ffc107")
                                        .FontSize(8);

                                    col.Item()
                                        .Text(
                                            $"Expediente del Cliente: {rpu}"
                                        )
                                        .Bold()
                                        .FontColor(Colors.White)
                                        .FontSize(14);

                                    col.Item()
                                        .Text(
                                            $"{nombreCliente} | Cuenta: {numeroCuentaCalculado}"
                                        )
                                        .FontColor(
                                            Colors.Grey.Lighten2
                                        )
                                        .FontSize(9);
                                });
                        });

                    // ====================================================
                    // CONTENIDO
                    // ====================================================

                    page.Content()
                        .PaddingVertical(
                            0.8f,
                            Unit.Centimetre
                        )
                        .Column(col =>
                        {
                            // =============================================
                            // DATOS GENERALES
                            // =============================================

                            if (
                                tipo == "Completo" ||
                                tipo == "Adeudos"
                            )
                            {
                                col.Item()
                                    .Text(
                                        "DATOS GENERALES DEL CLIENTE"
                                    )
                                    .Bold()
                                    .FontSize(11)
                                    .FontColor("#1e2229");

                                col.Item()
                                    .PaddingBottom(5)
                                    .LineHorizontal(0.5f)
                                    .LineColor(
                                        Colors.Grey.Lighten1
                                    );

                                col.Item()
                                    .PaddingBottom(10)
                                    .Row(row =>
                                    {
                                        row.RelativeItem()
                                            .Text(t =>
                                            {
                                                t.Span("RFC: ")
                                                    .Bold();

                                                t.Span(
                                                    $"{datosCliente.c2s_rfc ?? "SIN RFC"}\n"
                                                );

                                                t.Span("Medidor: ")
                                                    .Bold();

                                                t.Span(
                                                    $"{medidorNumero}\n"
                                                );

                                                t.Span("Tarifa: ")
                                                    .Bold();

                                                t.Span(
                                                    $"{datosCliente.c2s_tarifa ?? "-"}"
                                                );
                                            });

                                        row.RelativeItem()
                                            .Text(t =>
                                            {
                                                t.Span("Dirección: ")
                                                    .Bold();

                                                t.Span(
                                                    $"{datosCliente.c2s_direccion?.Trim() ?? "-"}\n"
                                                );

                                                t.Span("Colonia: ")
                                                    .Bold();

                                                t.Span(
                                                    $"{datosCliente.c2s_colonia?.Trim() ?? "-"}"
                                                );
                                            });
                                    });

                                // =============================================
                                // RESUMEN FINANCIERO
                                // =============================================

                                col.Item()
                                    .PaddingBottom(15)
                                    .Background(
                                        Colors.Grey.Lighten4
                                    )
                                    .Padding(8)
                                    .Row(row =>
                                    {
                                        row.RelativeItem()
                                            .Text(t =>
                                            {
                                                t.Span(
                                                    "Saldo Total Adeudado: "
                                                )
                                                .Bold();

                                                t.Span(
                                                    saldoTotalAdeudado
                                                        .ToString("C")
                                                )
                                                .Bold()
                                                .FontColor(
                                                    Colors.Red.Medium
                                                );
                                            });

                                        row.RelativeItem()
                                            .Text(t =>
                                            {
                                                t.Span(
                                                    "Cantidad de Adeudos: "
                                                )
                                                .Bold();

                                                t.Span(
                                                    cantidadAdeudos
                                                        .ToString()
                                                );
                                            });
                                    });
                            }

                            // =================================================
                            // HISTORIAL DE FACTURACIÓN
                            // =================================================

                            if (
                                (
                                    tipo == "Completo" ||
                                    tipo == "Adeudos"
                                ) &&
                                historialFacturacion.Any()
                            )
                            {
                                col.Item()
                                    .PaddingTop(5)
                                    .Text(
                                        "HISTORIAL DE FACTURACIÓN Y ADEUDOS"
                                    )
                                    .Bold()
                                    .FontSize(11)
                                    .FontColor("#1e2229");

                                col.Item()
                                    .PaddingBottom(5)
                                    .Table(tabla =>
                                    {
                                        tabla.ColumnsDefinition(
                                            columns =>
                                            {
                                                columns.RelativeColumn();
                                                columns.RelativeColumn();
                                                columns.RelativeColumn();
                                                columns.RelativeColumn();
                                                columns.RelativeColumn();
                                                columns.ConstantColumn(55);
                                            }
                                        );

                                        tabla.Header(header =>
                                        {
                                            string bg = "#2d3238";

                                            header.Cell()
                                                .Background(bg)
                                                .Padding(5)
                                                .Text("Periodo")
                                                .Bold()
                                                .FontColor(Colors.White);

                                            header.Cell()
                                                .Background(bg)
                                                .Padding(5)
                                                .Text("Facturado")
                                                .Bold()
                                                .FontColor(Colors.White);

                                            header.Cell()
                                                .Background(bg)
                                                .Padding(5)
                                                .Text("Pagado")
                                                .Bold()
                                                .FontColor(Colors.White);

                                            header.Cell()
                                                .Background(bg)
                                                .Padding(5)
                                                .Text("Saldo")
                                                .Bold()
                                                .FontColor(Colors.White);

                                            header.Cell()
                                                .Background(bg)
                                                .Padding(5)
                                                .Text("Vencimiento")
                                                .Bold()
                                                .FontColor(Colors.White);

                                            header.Cell()
                                                .Background(bg)
                                                .Padding(5)
                                                .Text("Estatus")
                                                .Bold()
                                                .FontColor(Colors.White)
                                                .AlignCenter();
                                        });

                                        foreach (
                                            var item
                                            in historialFacturacion
                                        )
                                        {
                                            tabla.Cell()
                                                .BorderBottom(
                                                    0.5f,
                                                    Unit.Point
                                                )
                                                .BorderColor(
                                                    Colors.Grey.Lighten2
                                                )
                                                .Padding(4)
                                                .Text(
                                                    item.Periodo
                                                );

                                            tabla.Cell()
                                                .BorderBottom(
                                                    0.5f,
                                                    Unit.Point
                                                )
                                                .BorderColor(
                                                    Colors.Grey.Lighten2
                                                )
                                                .Padding(4)
                                                .Text(
                                                    item.ImporteFacturado
                                                        .ToString("C")
                                                );

                                            tabla.Cell()
                                                .BorderBottom(
                                                    0.5f,
                                                    Unit.Point
                                                )
                                                .BorderColor(
                                                    Colors.Grey.Lighten2
                                                )
                                                .Padding(4)
                                                .Text(
                                                    item.ImportePagado
                                                        .ToString("C")
                                                );

                                            var celdaSaldo =
                                                tabla.Cell()
                                                    .BorderBottom(
                                                        0.5f,
                                                        Unit.Point
                                                    )
                                                    .BorderColor(
                                                        Colors.Grey.Lighten2
                                                    )
                                                    .Padding(4);

                                            if (item.Saldo > 0)
                                            {
                                                celdaSaldo
                                                    .Text(
                                                        item.Saldo
                                                            .ToString("C")
                                                    )
                                                    .Bold()
                                                    .FontColor(
                                                        Colors.Red.Medium
                                                    );
                                            }
                                            else
                                            {
                                                celdaSaldo
                                                    .Text(
                                                        item.Saldo
                                                            .ToString("C")
                                                    );
                                            }

                                            tabla.Cell()
                                                .BorderBottom(
                                                    0.5f,
                                                    Unit.Point
                                                )
                                                .BorderColor(
                                                    Colors.Grey.Lighten2
                                                )
                                                .Padding(4)
                                                .Text(
                                                    item.Vencimiento
                                                );

                                            // =================================
                                            // ESTATUS
                                            // =================================

                                            var celdaEstatus =
                                                tabla.Cell()
                                                    .BorderBottom(
                                                        0.5f,
                                                        Unit.Point
                                                    )
                                                    .BorderColor(
                                                        Colors.Grey.Lighten2
                                                    )
                                                    .Padding(4);

                                            if (
                                                EstadosFacturacion
                                                    .EsPagado(
                                                        item.ClaveEstatus
                                                    )
                                            )
                                            {
                                                celdaEstatus
                                                    .Background(
                                                        "#D4EDDA"
                                                    )
                                                    .Text(
                                                        item.Estatus
                                                    )
                                                    .FontColor(
                                                        "#155724"
                                                    )
                                                    .Bold()
                                                    .AlignCenter();
                                            }
                                            else if (
                                                item.ClaveEstatus.HasValue &&
                                                estatusAdeudo.Contains(
                                                    item.ClaveEstatus.Value
                                                )
                                            )
                                            {
                                                celdaEstatus
                                                    .Background(
                                                        "#F8D7DA"
                                                    )
                                                    .Text(
                                                        item.Estatus
                                                    )
                                                    .FontColor(
                                                        "#721C24"
                                                    )
                                                    .Bold()
                                                    .AlignCenter();
                                            }
                                            else
                                            {
                                                celdaEstatus
                                                    .Text(
                                                        item.Estatus
                                                    )
                                                    .AlignCenter();
                                            }
                                        }
                                    });
                            }

                            // =================================================
                            // HISTORIAL DE LECTURAS
                            // =================================================

                            if (
                                (
                                    tipo == "Completo" ||
                                    tipo == "Lecturas"
                                ) &&
                                historialLecturas.Any()
                            )
                            {
                                col.Item()
                                    .PaddingTop(15)
                                    .Text(
                                        "HISTORIAL DE LECTURAS DEL MEDIDOR"
                                    )
                                    .Bold()
                                    .FontSize(11)
                                    .FontColor("#1e2229");

                                col.Item()
                                    .PaddingBottom(5)
                                    .Table(tabla =>
                                    {
                                        tabla.ColumnsDefinition(
                                            columns =>
                                            {
                                                columns.RelativeColumn();
                                                columns.RelativeColumn();
                                                columns.RelativeColumn();
                                                columns.RelativeColumn();
                                                columns.RelativeColumn();
                                                columns.RelativeColumn();
                                            }
                                        );

                                        tabla.Header(header =>
                                        {
                                            string bg = "#2d3238";

                                            header.Cell()
                                                .Background(bg)
                                                .Padding(5)
                                                .Text("Periodo")
                                                .Bold()
                                                .FontColor(Colors.White);

                                            header.Cell()
                                                .Background(bg)
                                                .Padding(5)
                                                .Text("Lectura Act.")
                                                .Bold()
                                                .FontColor(Colors.White);

                                            header.Cell()
                                                .Background(bg)
                                                .Padding(5)
                                                .Text("Lectura Ant.")
                                                .Bold()
                                                .FontColor(Colors.White);

                                            header.Cell()
                                                .Background(bg)
                                                .Padding(5)
                                                .Text("Consumo (kWh)")
                                                .Bold()
                                                .FontColor(Colors.White);

                                            header.Cell()
                                                .Background(bg)
                                                .Padding(5)
                                                .Text("Tipo Mov.")
                                                .Bold()
                                                .FontColor(Colors.White);

                                            header.Cell()
                                                .Background(bg)
                                                .Padding(5)
                                                .Text("Fecha Captura")
                                                .Bold()
                                                .FontColor(Colors.White);
                                        });

                                        foreach (
                                            var item
                                            in historialLecturas
                                        )
                                        {
                                            tabla.Cell()
                                                .BorderBottom(
                                                    0.5f,
                                                    Unit.Point
                                                )
                                                .BorderColor(
                                                    Colors.Grey.Lighten2
                                                )
                                                .Padding(4)
                                                .Text(
                                                    item.Periodo
                                                );

                                            tabla.Cell()
                                                .BorderBottom(
                                                    0.5f,
                                                    Unit.Point
                                                )
                                                .BorderColor(
                                                    Colors.Grey.Lighten2
                                                )
                                                .Padding(4)
                                                .Text(
                                                    item.LecturaActual
                                                );

                                            tabla.Cell()
                                                .BorderBottom(
                                                    0.5f,
                                                    Unit.Point
                                                )
                                                .BorderColor(
                                                    Colors.Grey.Lighten2
                                                )
                                                .Padding(4)
                                                .Text(
                                                    item.LecturaAnterior
                                                );

                                            tabla.Cell()
                                                .BorderBottom(
                                                    0.5f,
                                                    Unit.Point
                                                )
                                                .BorderColor(
                                                    Colors.Grey.Lighten2
                                                )
                                                .Padding(4)
                                                .Text(
                                                    item.ConsumoKwh
                                                )
                                                .Bold();

                                            tabla.Cell()
                                                .BorderBottom(
                                                    0.5f,
                                                    Unit.Point
                                                )
                                                .BorderColor(
                                                    Colors.Grey.Lighten2
                                                )
                                                .Padding(4)
                                                .Text(
                                                    item.TipoMov
                                                );

                                            tabla.Cell()
                                                .BorderBottom(
                                                    0.5f,
                                                    Unit.Point
                                                )
                                                .BorderColor(
                                                    Colors.Grey.Lighten2
                                                )
                                                .Padding(4)
                                                .Text(
                                                    item.Fecha
                                                );
                                        }
                                    });
                            }
                        });

                    // ========================================================
                    // FOOTER
                    // ========================================================

                    page.Footer()
                        .AlignRight()
                        .Text(x =>
                        {
                            x.Span("Página ");
                            x.CurrentPageNumber();
                            x.Span(" de ");
                            x.TotalPages();
                        });
                });

            }).GeneratePdf();

            // ============================================================
            // 14. DEVOLVER PDF
            // ============================================================

            string nombreArchivo =
                $"Reporte_{tipo}_{rpu}_{DateTime.Now:yyyyMMdd}.pdf";

            return File(
                pdfBytes,
                "application/pdf",
                nombreArchivo
            );
        }
    }
}