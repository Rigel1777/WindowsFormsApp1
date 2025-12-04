using QuestPDF.Fluent;        // Extensiones para Page(), Table(), Text(), etc.
using QuestPDF.Helpers;       // Acceso a colores, tamaños y herramientas
using QuestPDF.Infrastructure;// IDocument, IContainer, DocumentMetadata, etc.
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;


namespace WindowsFormsApp1.Reportes
{
    namespace Prueba_XYZ.Reportes
    {

        public class ReporteVentasDocumento : IDocument
        {

            // Modelo donde vienen los datos del reporte
            private readonly ReporteVentasModel Modelo;

            // Constructor que recibe el modelo de ventas
            public ReporteVentasDocumento(ReporteVentasModel modelo)
            {
                Modelo = modelo;
            }

            // =============================
            // 1) METADATA DEL DOCUMENTO PDF
            // =============================
            public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

            // ===================================
            // 2) CONFIGURACIONES DEL DOCUMENTO PDF
            // ===================================
            public DocumentSettings GetSettings() => new DocumentSettings();

            // ==========================================
            // 3) COMPOSICIÓN: AQUI SE DIBUJA EL DOCUMENTO
            // ==========================================
            public void Compose(IDocumentContainer container)
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);

                    // ENCABEZADO
                    page.Header().Column(col =>
                    {
                        col.Item().Text("CAFÉ DULCE AROMA")
                            .Bold().FontSize(20);

                        col.Item().Text("Reporte de Ventas por Período")
                            .FontSize(14);

                        col.Item().Text($"Desde {Modelo.Inicio:dd/MM/yyyy} — Hasta {Modelo.Fin:dd/MM/yyyy}")
                            .FontSize(11);
                    });

                    // CONTENIDO PRINCIPAL
                    page.Content().PaddingTop(20)
                        .Element(GenerarTabla);

                    // PIE DE PÁGINA
                    page.Footer().AlignCenter().Text(txt =>
                    {
                        txt.Span("Generado el ").SemiBold();
                        txt.Span(DateTime.Now.ToString("dd/MM/yyyy HH:mm"));
                        txt.Line(" — Sistema POS Café Dulce Aroma");
                    });
                });
            }

            // ===========================================================
            // MÉTODO QUE DIBUJA LA TABLA DE VENTAS EN EL CUERPO DEL PDF
            // ===========================================================
            private void GenerarTabla(IContainer container)
            {
                container.Table(table =>
                {
                    table.ColumnsDefinition(cols =>
                    {
                        cols.RelativeColumn(3);
                        cols.RelativeColumn(1);
                        cols.RelativeColumn(1);
                        cols.RelativeColumn(1);
                    });

                    table.Header(header =>
                    {
                        header.Cell().Background("#EAEAEA").Padding(5).Text("Producto").SemiBold();
                        header.Cell().Background("#EAEAEA").Padding(5).Text("Cantidad").SemiBold();
                        header.Cell().Background("#EAEAEA").Padding(5).Text("Precio").SemiBold();
                        header.Cell().Background("#EAEAEA").Padding(5).Text("Subtotal").SemiBold();
                    });

                    decimal totalGeneral = 0;

                    foreach (DataRow row in Modelo.Tabla.Rows)
                    {
                        string producto = row["Nombre"].ToString();
                        int cantidad = Convert.ToInt32(row["Cantidad"]);
                        decimal precio = Convert.ToDecimal(row["PrecioUnitario"]);
                        decimal subtotal = Convert.ToDecimal(row["SubTotal"]);

                        totalGeneral += subtotal;

                        table.Cell().Padding(4).Text(producto);
                        table.Cell().Padding(4).Text(cantidad.ToString());
                        table.Cell().Padding(4).Text(precio.ToString("C2"));
                        table.Cell().Padding(4).Text(subtotal.ToString("C2"));
                    }

                    table.Cell().ColumnSpan(4).AlignRight().Padding(10)
                        .Text($"TOTAL GENERAL: {totalGeneral:C2}")
                        .Bold().FontSize(14);
                });
            }
        }
    }
}








