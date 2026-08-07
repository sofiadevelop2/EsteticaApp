using CapaEntidad.Config;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.IO;

namespace CapaDeNegocio.Services
{
    /// <summary>
    /// Genera el PDF de "Consentimiento Informado" para que el cliente lo firme en papel.
    /// El texto es genérico (el cliente completa sus datos y firma a mano) y el nombre
    /// del negocio se resuelve dinámicamente desde la Configuración del sistema.
    /// </summary>
    public class ConsentimientoService
    {
        /// <summary>
        /// Crea el PDF en MyDocuments\AmeliaSpaConsentimientos y devuelve la ruta.
        /// </summary>
        public string GenerarConsentimientoPDF()
        {
            string baseDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "AmeliaSpaConsentimientos");
            Directory.CreateDirectory(baseDir);

            string nombreArchivo = $"Consentimiento_{DateTime.Now:yyyyMMddHHmmss}.pdf";
            string rutaArchivo = Path.Combine(baseDir, nombreArchivo);

            // Config fresca en cada llamada (mismo patrón que TicketService): invalidamos
            // cache así el nombre del negocio siempre sale actualizado si se editó recién.
            ConfigManager.InvalidarCache();
            var config = ConfigManager.Load();
            string nombreNegocio = !string.IsNullOrWhiteSpace(config.NombreNegocio)
                ? config.NombreNegocio
                : "Mi Negocio";

            // A4 con márgenes cómodos para lectura + firma manual.
            Document doc = new Document(iTextSharp.text.PageSize.A4, 40, 40, 40, 40);

            try
            {
                if (File.Exists(rutaArchivo)) File.Delete(rutaArchivo);
                PdfWriter.GetInstance(doc, new FileStream(rutaArchivo, FileMode.Create));
                doc.Open();

                var fTitulo = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 13);
                var fBold   = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
                var fReg    = FontFactory.GetFont(FontFactory.HELVETICA, 10);

                var titulo = new Paragraph(
                    "CONSENTIMIENTO INFORMADO PARA TRATAMIENTOS DE ESTÉTICA Y BELLEZA",
                    fTitulo)
                {
                    Alignment = Element.ALIGN_CENTER,
                    SpacingAfter = 20f
                };
                doc.Add(titulo);

                // Datos del cliente (líneas en blanco para completar a mano).
                doc.Add(new Paragraph("Datos del cliente:", fBold));
                doc.Add(new Paragraph("Nombre y Apellido: _______________________________________________", fReg));
                doc.Add(new Paragraph("DNI: ___________________________________________________________", fReg));
                doc.Add(new Paragraph("Fecha: _________________________________________________________", fReg));
                doc.Add(new Paragraph(" ", fReg));

                doc.Add(new Paragraph("Declaro que:", fBold) { SpacingAfter = 8f });

                AgregarParrafoNumerado(doc, "1.",
                    $"He sido informado/a de manera clara y comprensible sobre el tratamiento o servicio que voy a recibir en {nombreNegocio}, " +
                    "incluyendo su finalidad, duración estimada y cuidados posteriores recomendados.",
                    fReg);

                AgregarParrafoNumerado(doc, "2.",
                    "He informado al profesional que me atiende sobre mis antecedentes de salud relevantes, alergias conocidas, embarazo (si corresponde), " +
                    "tratamientos médicos o estéticos previos, y cualquier condición que pueda afectar el resultado o la seguridad del procedimiento.",
                    fReg);

                AgregarParrafoNumerado(doc, "3.",
                    "Entiendo que, como en cualquier procedimiento estético, pueden presentarse reacciones individuales imprevistas " +
                    "(enrojecimiento, sensibilidad, irritación leve u otras), y que el establecimiento no puede garantizar un resultado exacto " +
                    "o idéntico en todos los casos, dado que cada persona responde de manera distinta.",
                    fReg);

                AgregarParrafoNumerado(doc, "4.",
                    "Me comprometo a seguir las indicaciones de cuidado posteriores al tratamiento que me indique el profesional, " +
                    "y a informar de inmediato cualquier reacción adversa que note.",
                    fReg);

                AgregarParrafoNumerado(doc, "5.",
                    $"Autorizo a {nombreNegocio} a realizar el/los tratamiento(s) detallado(s) en mi ficha, prestado(s) por el/la profesional asignado/a.",
                    fReg);

                AgregarParrafoNumerado(doc, "6.",
                    "Autorizo el uso de fotografías de mi tratamiento (antes/después) con fines de difusión en redes sociales o publicidad " +
                    "del establecimiento, resguardando mi identidad si así lo solicito.     ☐ Sí     ☐ No",
                    fReg);

                doc.Add(new Paragraph(" ", fReg));
                var cierre = new Paragraph(
                    "Este consentimiento es válido para el tratamiento indicado y podrá ser revocado por el cliente en cualquier momento antes de iniciar el procedimiento.",
                    fReg)
                { SpacingAfter = 30f };
                doc.Add(cierre);

                doc.Add(new Paragraph("Firma del cliente: _______________________________________________", fReg) { SpacingAfter = 20f });
                doc.Add(new Paragraph("Firma del profesional: ___________________________________________", fReg) { SpacingAfter = 20f });
                doc.Add(new Paragraph("Aclaración del profesional: ______________________________________", fReg));
            }
            catch (Exception ex)
            {
                throw new Exception("Error al generar PDF de consentimiento: " + ex.Message);
            }
            finally
            {
                doc.Close();
            }

            return rutaArchivo;
        }

        private static void AgregarParrafoNumerado(Document doc, string numero, string texto, iTextSharp.text.Font f)
        {
            var p = new Paragraph($"{numero} {texto}", f)
            {
                SpacingAfter = 8f,
                Alignment = Element.ALIGN_JUSTIFIED,
                IndentationLeft = 12f
            };
            doc.Add(p);
        }
    }
}
