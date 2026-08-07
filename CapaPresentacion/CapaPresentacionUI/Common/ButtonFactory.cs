using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace CapaPresentacionUI.Common
{
    /// <summary>
    /// Crea botones Guna2 estandarizados (primario negro, outline cancelar, danger, chip toggle).
    /// Usar en lugar de crear botones manualmente — consolida 15+ patrones repetidos.
    /// </summary>
    public static class ButtonFactory
    {
        // ── Primario negro (acciones principales: Guardar, Crear, Confirmar) ──
        public static Guna2Button Primary(string text, Size? size = null)
        {
            var b = new Guna2Button
            {
                Text         = text,
                Size         = size ?? new Size(140, 44),
                BorderRadius = 12,
                FillColor    = UiTheme.BlackButtonBg,
                ForeColor    = Color.White,
                Font         = UiTheme.ButtonFont(),
                Cursor       = Cursors.Hand
            };
            b.HoverState.FillColor = UiTheme.BlackButtonHover;
            return b;
        }

        // ── Outline (Cancelar) ─────────────────────────────────────────────
        public static Guna2Button Outline(string text, Size? size = null)
        {
            return new Guna2Button
            {
                Text            = text,
                Size            = size ?? new Size(126, 44),
                BorderRadius    = 12,
                BorderThickness = 1,
                BorderColor     = UiTheme.ButtonOutlineBorder,
                FillColor       = Color.White,
                ForeColor       = UiTheme.ButtonSecondaryFg,
                Font            = UiTheme.ButtonFont(),
                Cursor          = Cursors.Hand
            };
        }

        // ── Danger (Eliminar) ──────────────────────────────────────────────
        public static Guna2Button Danger(string text, Size? size = null)
        {
            var b = new Guna2Button
            {
                Text            = text,
                Size            = size ?? new Size(140, 44),
                BorderRadius    = 10,
                BorderThickness = 1,
                BorderColor     = UiTheme.BtnDangerBorder,
                FillColor       = Color.White,
                ForeColor       = UiTheme.BtnDangerFore,
                Font            = UiTheme.ButtonFont(),
                Cursor          = Cursors.Hand
            };
            b.HoverState.FillColor = UiTheme.BtnDangerBg;
            return b;
        }

        // ── Chip Toggle (filtros: Activos/Inactivos, Pagadas/Pendientes) ──
        /// <summary>
        /// Chip estilo toggle/radio: inactivo con borde/texto del color y fondo transparente;
        /// activo con fondo solido y texto contrastante.
        /// </summary>
        public static Guna2Button Chip(
            string text,
            Color activeColor,
            Color borderColor,
            Color hoverColor,
            Color? checkedForeColor = null,
            bool radioMode = false)
        {
            var font  = UiTheme.ChipFont();
            int textW = TextRenderer.MeasureText(text, font).Width;
            var b = new Guna2Button
            {
                Text            = text,
                Size            = new Size(textW + 36, 36),
                BorderRadius    = 18,
                BorderThickness = 1,
                BorderColor     = borderColor,
                FillColor       = Color.Transparent,
                ForeColor       = activeColor,
                Font            = font,
                Cursor          = Cursors.Hand,
                ButtonMode      = radioMode
                    ? Guna.UI2.WinForms.Enums.ButtonMode.RadioButton
                    : Guna.UI2.WinForms.Enums.ButtonMode.ToogleButton
            };
            var foreActive = checkedForeColor ?? Color.White;
            b.CheckedState.FillColor   = activeColor;
            b.CheckedState.ForeColor   = foreActive;
            b.CheckedState.BorderColor = activeColor;
            b.HoverState.FillColor   = hoverColor;
            b.HoverState.ForeColor   = activeColor;
            b.HoverState.BorderColor = borderColor;  // sin esto Guna2 cae al borde gris default en hover
            // PressedState igual al activo — evita el gris genérico de Guna al click.
            b.PressedColor = activeColor;
            b.PressedDepth = 0;
            return b;
        }

        // ── Atajos para chips de estados comunes ───────────────────────────
        public static Guna2Button ChipSuccess(string text, bool radioMode = false) =>
            Chip(text, UiTheme.ChipGreenActive, UiTheme.ChipGreenBorder, UiTheme.ChipGreenHover, Color.White, radioMode);

        public static Guna2Button ChipDanger(string text, bool radioMode = false) =>
            Chip(text, UiTheme.ChipRedActive, UiTheme.ChipRedBorder, UiTheme.ChipRedHover, Color.White, radioMode);

        public static Guna2Button ChipWarning(string text, bool radioMode = false) =>
            Chip(text, UiTheme.ChipYellowActive, UiTheme.ChipYellowBorder, UiTheme.ChipYellowHover, UiTheme.ChipBlackActive, radioMode);

        public static Guna2Button ChipNeutral(string text, bool radioMode = false) =>
            Chip(text, UiTheme.ChipBlackActive, UiTheme.ChipBlackBorder, UiTheme.ChipBlackHover, Color.White, radioMode);

        public static Guna2Button ChipLilac(string text, bool radioMode = false) =>
            Chip(text, UiTheme.ChipPurpleActive, UiTheme.ChipPurpleBorder, UiTheme.ChipPurpleHover, Color.White, radioMode);

        public static Guna2Button DestructiveChip(string text, Size? size = null)
        {
            var b = Danger(text, size);
            b.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.DefaultButton;
            b.Checked = false;
            b.BorderRadius = 18;
            b.Font = UiTheme.ChipFont();
            b.CheckedState.FillColor = Color.White;
            b.CheckedState.ForeColor = UiTheme.BtnDangerFore;
            b.CheckedState.BorderColor = UiTheme.BtnDangerBorder;
            b.HoverState.FillColor = UiTheme.BtnDangerBg;
            b.HoverState.ForeColor = UiTheme.BtnDangerFore;
            b.HoverState.BorderColor = UiTheme.BtnDangerBorder;
            b.PressedColor = UiTheme.BtnDangerBg;
            b.PressedDepth = 0;
            return b;
        }
    }
}
