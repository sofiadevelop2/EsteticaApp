using CapaEntidad;
using CapaEntidad.Config;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.IO;
using System.Linq;

namespace CapaDeNegocio
{
    public class TicketService
    {
        // Formato térmico 80mm: 80 mm × 2.834 pt/mm ≈ 227 pt de ancho.
        // Alto generoso (800 pt) — los rollos térmicos son continuos, el driver corta al final del contenido.
        private const float PageWidth = 227f;
        private const float PageHeight = 800f;
        private const float PageMarginH = 6f;
        private const float PageMarginV = 8f;

        public string GenerarTicketPDF(Sale venta)
        {
            // 1. Ruta destino
            string baseDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "AmeliaSpaTickets");
            Directory.CreateDirectory(baseDir);

            string nombreArchivo = $"Ticket_{venta.NumeroVenta ?? venta.SaleId.ToString()}_{DateTime.Now:yyyyMMddHHmmss}.pdf";
            string rutaArchivo = Path.Combine(baseDir, nombreArchivo);

            // 2. Config fresca: invalidamos el cache así siempre releemos del JSON en disco.
            // Sin esto, si el usuario cambia los datos del local desde otro proceso (raro pero posible)
            // el ticket seguiría viendo el snapshot cacheado en memoria.
            ConfigManager.InvalidarCache();
            var config = ConfigManager.Load();

            // 3. Documento — página 80mm térmica con márgenes chicos.
            var pageSize = new iTextSharp.text.Rectangle(PageWidth, PageHeight);
            Document doc = new Document(pageSize, PageMarginH, PageMarginH, PageMarginV, PageMarginV);

            try
            {
                if (File.Exists(rutaArchivo)) File.Delete(rutaArchivo);
                PdfWriter.GetInstance(doc, new FileStream(rutaArchivo, FileMode.Create));
                doc.Open();

                // Fuentes chicas: en 80mm no cabe mucho ancho, priorizamos que se lea sin cortarse.
                var fNegocio = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11);
                var fBold    = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 8);
                var fReg     = FontFactory.GetFont(FontFactory.HELVETICA, 8);
                var fSmall   = FontFactory.GetFont(FontFactory.HELVETICA, 7);

                // ── Encabezado del negocio (todos los datos leídos de Configuración en tiempo real) ──
                if (!string.IsNullOrWhiteSpace(config.NombreNegocio))
                    AddCentrado(doc, config.NombreNegocio, fNegocio);
                if (!string.IsNullOrWhiteSpace(config.Direccion))
                    AddCentrado(doc, config.Direccion, fReg);
                if (!string.IsNullOrWhiteSpace(config.Telefono))
                    AddCentrado(doc, $"Tel: {config.Telefono}", fReg);
                if (!string.IsNullOrWhiteSpace(config.Cuit))
                    AddCentrado(doc, $"CUIT: {config.Cuit}", fReg);
                AddSeparador(doc);

                // ── Datos de la venta ──
                string numero = venta.NumeroVenta ?? $"#{venta.SaleId}";
                doc.Add(new Paragraph($"Ticket: {numero}", fBold));
                doc.Add(new Paragraph($"Fecha:  {venta.SaleDate:dd/MM/yyyy HH:mm}", fReg));
                string cliente = venta.Client != null
                    ? $"{venta.Client.FirstName} {venta.Client.LastName}".Trim()
                    : "Consumidor Final";
                doc.Add(new Paragraph($"Cliente: {cliente}", fReg));
                AddSeparador(doc);

                // ── Ítems (descripción izq. / subtotal der.) ──
                if (venta.SaleDetails != null && venta.SaleDetails.Any())
                {
                    var tblItems = new PdfPTable(new float[] { 70f, 30f })
                    {
                        WidthPercentage = 100
                    };
                    tblItems.DefaultCell.Border = 0;
                    tblItems.DefaultCell.Padding = 1f;

                    foreach (var item in venta.SaleDetails)
                    {
                        string desc = item.Product != null ? item.Product.Name : (item.ItemName ?? "Item");

                        // Si es un auto-abono a una venta vieja, se muestra sin "x cantidad"
                        // (representa un pago aplicado a la venta anterior, no un ítem consumido).
                        if (item.OriginalSaleId.HasValue)
                        {
                            AddCellIzq(tblItems, desc, fReg);
                            AddCellDer(tblItems, $"${item.SubTotal:N0}", fReg);
                            continue;
                        }

                        // Ítem normal: nombre x cantidad + subtotal
                        AddCellIzq(tblItems, $"{desc} x{item.Quantity}", fReg);
                        AddCellDer(tblItems, $"${item.SubTotal:N0}", fReg);

                        // Si hay más de 1 unidad, aclaramos precio unitario en línea gris más chica
                        if (item.Quantity > 1)
                        {
                            AddCellIzq(tblItems, $"   Unit: ${item.UnitPrice:N0}", fSmall);
                            AddCellDer(tblItems, "", fSmall);
                        }
                    }

                    doc.Add(tblItems);
                    AddSeparador(doc);
                }

                // ── Totales ──
                var tblTotales = new PdfPTable(new float[] { 55f, 45f })
                {
                    WidthPercentage = 100
                };
                tblTotales.DefaultCell.Border = 0;
                tblTotales.DefaultCell.Padding = 1f;

                AddCellIzq(tblTotales, "TOTAL", fBold);
                AddCellDer(tblTotales, $"${venta.TotalAmount:N0}", fBold);

                decimal pagado = venta.AmountPaid ?? 0m;
                AddCellIzq(tblTotales, "Pagado", fReg);
                AddCellDer(tblTotales, $"${pagado:N0}", fReg);

                decimal saldo = venta.TotalAmount - pagado;
                if (saldo > 0.01m)
                {
                    AddCellIzq(tblTotales, "Saldo pendiente", fBold);
                    AddCellDer(tblTotales, $"${saldo:N0}", fBold);
                }

                doc.Add(tblTotales);
                AddSeparador(doc);

                // ── Forma de pago (con detalles de tarjeta si aplica) ──
                if (venta.Payments != null && venta.Payments.Any())
                {
                    doc.Add(new Paragraph("Forma de pago:", fBold));

                    foreach (var p in venta.Payments)
                    {
                        doc.Add(new Paragraph($"{p.PaymentMethod}: ${p.Amount:N0}", fReg));

                        // Cuotas (solo si > 1)
                        if (p.Installments.HasValue && p.Installments.Value > 1)
                        {
                            decimal porCuota = Math.Round(p.Amount / p.Installments.Value);
                            doc.Add(new Paragraph($"   {p.Installments.Value} cuotas de ${porCuota:N0}", fSmall));
                        }

                        // Entidad bancaria (tarjeta)
                        if (!string.IsNullOrWhiteSpace(p.EntidadBancaria))
                            doc.Add(new Paragraph($"   Entidad: {p.EntidadBancaria}", fSmall));

                        // Número de transacción (tarjeta)
                        if (!string.IsNullOrWhiteSpace(p.NumeroTransaccion))
                            doc.Add(new Paragraph($"   N° trans.: {p.NumeroTransaccion}", fSmall));

                        // Referencia de transferencia
                        if (!string.IsNullOrWhiteSpace(p.TransferReference))
                            doc.Add(new Paragraph($"   Ref: {p.TransferReference}", fSmall));
                    }

                    AddSeparador(doc);
                }
                else if (!string.IsNullOrWhiteSpace(venta.PaymentMethod))
                {
                    // Fallback: venta legacy sin lista de SalePayments detallada
                    doc.Add(new Paragraph($"Forma de pago: {venta.PaymentMethod}", fReg));
                    AddSeparador(doc);
                }

                // ── Pie ──
                AddCentrado(doc, "Comprobante no válido como factura", fSmall);
                doc.Add(new Paragraph(" ", fSmall));
                AddCentrado(doc, "¡Gracias por tu compra!", fReg);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al generar PDF: " + ex.Message);
            }
            finally
            {
                doc.Close();
            }

            return rutaArchivo;
        }

        // ── Helpers de layout ──────────────────────────────────────────────

        private static void AddCentrado(Document doc, string texto, iTextSharp.text.Font f)
        {
            var p = new Paragraph(texto, f) { Alignment = Element.ALIGN_CENTER };
            doc.Add(p);
        }

        private static void AddSeparador(Document doc)
        {
            var fSep = FontFactory.GetFont(FontFactory.HELVETICA, 7);
            var p = new Paragraph("--------------------------------", fSep) { Alignment = Element.ALIGN_CENTER };
            doc.Add(p);
        }

        private static void AddCellIzq(PdfPTable tbl, string texto, iTextSharp.text.Font f)
        {
            var c = new PdfPCell(new Phrase(texto, f))
            {
                Border = 0,
                Padding = 1f,
                HorizontalAlignment = Element.ALIGN_LEFT
            };
            tbl.AddCell(c);
        }

        private static void AddCellDer(PdfPTable tbl, string texto, iTextSharp.text.Font f)
        {
            var c = new PdfPCell(new Phrase(texto, f))
            {
                Border = 0,
                Padding = 1f,
                HorizontalAlignment = Element.ALIGN_RIGHT
            };
            tbl.AddCell(c);
        }
    }
}
