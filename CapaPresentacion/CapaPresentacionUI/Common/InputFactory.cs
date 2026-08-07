using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace CapaPresentacionUI.Common
{
    /// <summary>
    /// Crea inputs Guna2 estandarizados (TextBox, NumericUpDown, DateTimePicker, ComboBox)
    /// con los estilos repetidos en 70+ ubicaciones del proyecto.
    /// </summary>
    public static class InputFactory
    {
        // ── TextBox ─────────────────────────────────────────────────────────
        public static Guna2TextBox TextBox(string placeholder = "", Size? size = null, bool multiline = false)
        {
            var t = new Guna2TextBox
            {
                BorderRadius    = 10,
                BorderColor     = UiTheme.BorderLight,
                FillColor       = UiTheme.InputFill,
                Font            = UiTheme.BodyFont(),
                ForeColor       = UiTheme.TextPrimary,
                PlaceholderText = placeholder,
                PlaceholderForeColor = UiTheme.TextInactive,
                Multiline       = multiline,
                Size            = size ?? new Size(280, 45)
            };
            t.FocusedState.BorderColor = UiTheme.FocusBorder;
            return t;
        }

        /// <summary>TextBox de password con caracter punto.</summary>
        public static Guna2TextBox PasswordBox(string placeholder = "********", Size? size = null)
        {
            var t = TextBox(placeholder, size);
            t.PasswordChar = '●';
            return t;
        }

        // ── NumericUpDown ───────────────────────────────────────────────────
        public static Guna2NumericUpDown NumericUpDown(decimal max = 100000, int decimalPlaces = 0, Size? size = null)
        {
            return new Guna2NumericUpDown
            {
                BorderRadius        = 10,
                BorderColor         = UiTheme.BorderLight,
                FillColor           = UiTheme.InputFill,
                BackColor           = Color.Transparent,
                Font                = UiTheme.BodyFont(),
                ForeColor           = UiTheme.TextPrimary,
                UpDownButtonFillColor = Color.FromArgb(17, 24, 39),  // spinner +/- en negro (antes el azul default de Guna)
                UpDownButtonForeColor = Color.White,                 // flechas blancas sobre el fondo oscuro
                Cursor              = Cursors.IBeam,
                Maximum             = max,
                DecimalPlaces       = decimalPlaces,
                ThousandsSeparator  = decimalPlaces == 0,
                Size                = size ?? new Size(280, 45)
            };
        }

        // ── DateTimePicker ──────────────────────────────────────────────────
        public static Guna2DateTimePicker DateTimePicker(Size? size = null)
        {
            return new Guna2DateTimePicker
            {
                BorderRadius = 8,
                BorderColor  = UiTheme.BorderLight,
                FillColor    = Color.White,
                Font         = UiTheme.BodyFont(),
                ForeColor    = UiTheme.TextPrimary,
                Format       = DateTimePickerFormat.Short,
                Size         = size ?? new Size(150, 32)
            };
        }

        // ── ComboBox ────────────────────────────────────────────────────────
        public static Guna2ComboBox ComboBox(Size? size = null)
        {
            var c = new Guna2ComboBox
            {
                BorderRadius    = 10,
                BorderColor     = UiTheme.BorderLight,
                FillColor       = Color.White,
                BackColor       = Color.Transparent,
                Font            = UiTheme.BodyFont(),
                ForeColor       = UiTheme.TextPrimary,
                DropDownStyle   = ComboBoxStyle.DropDownList,
                DrawMode        = DrawMode.OwnerDrawFixed,
                ItemHeight      = 34,
                Size            = size ?? new Size(280, 40)
            };
            c.FocusedState.BorderColor = UiTheme.FocusBorder;
            return c;
        }
    }
}
