using System.Drawing;
using System.Windows.Forms;

namespace CapaPresentacionUI.Common
{
    /// <summary>
    /// Crea Labels estandarizadas (campo, hint, título, contador) con el estilo global del sistema.
    /// Centraliza fuentes y colores definidos en UiTheme — evita 26+ duplicaciones en code-behinds.
    /// </summary>
    public static class LabelFactory
    {
        /// <summary>Label de campo: Segoe UI 9F Bold, color secundario. Encima del input.</summary>
        public static Label FieldLabel(string text, Point? location = null) => new Label
        {
            Text      = text,
            Font      = UiTheme.LabelFont(),
            ForeColor = UiTheme.TextSecondary,
            AutoSize  = true,
            Location  = location ?? Point.Empty
        };

        /// <summary>Texto de ayuda debajo de un control: Segoe UI 8.5F, gris claro.</summary>
        public static Label Hint(string text, Point? location = null) => new Label
        {
            Text      = text,
            Font      = UiTheme.SmallFont(),
            ForeColor = Color.FromArgb(150, 150, 160),
            AutoSize  = true,
            Location  = location ?? Point.Empty
        };

        /// <summary>Título de modal / sección grande: Segoe UI 17F Bold, color primario.</summary>
        public static Label Title(string text, Point? location = null) => new Label
        {
            Text      = text,
            Font      = UiTheme.TitleFont(),
            ForeColor = UiTheme.TextPrimary,
            AutoSize  = true,
            Location  = location ?? Point.Empty
        };

        /// <summary>Heading de sección (14F Bold).</summary>
        public static Label Heading(string text, Point? location = null) => new Label
        {
            Text      = text,
            Font      = UiTheme.HeadingFont(),
            ForeColor = UiTheme.TextPrimary,
            AutoSize  = true,
            Location  = location ?? Point.Empty
        };

        /// <summary>Subheading uppercase (11F Bold). Para encabezados de bloque tipo "ALERGIAS", "CONDICIONES".</summary>
        public static Label Subheading(string text, Point? location = null) => new Label
        {
            Text      = text,
            Font      = UiTheme.SubheadingFont(),
            ForeColor = UiTheme.TextSecondary,
            AutoSize  = true,
            Location  = location ?? Point.Empty
        };

        /// <summary>Contador "N/Max caracteres" alineado a la derecha.</summary>
        public static Label Counter(string text = "", Point? location = null) => new Label
        {
            Text      = text,
            Font      = UiTheme.SmallFont(),
            ForeColor = Color.FromArgb(150, 150, 160),
            AutoSize  = true,
            Location  = location ?? Point.Empty
        };
    }
}
