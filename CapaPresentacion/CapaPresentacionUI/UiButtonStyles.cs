using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace CapaPresentacionUI
{
    internal enum UiButtonKind
    {
        Primary,
        Success,
        Neutral,
        Ghost,
        Danger,
        DangerOutline,
        SuccessOutline,
        Info,
        Warning
    }

    internal static class UiButtonStyles
    {
        public static void Apply(Guna2Button button, UiButtonKind kind, bool compact = false)
        {
            var (fill, fore, border, hoverFill, hoverFore) = Palette(kind);

            button.BorderRadius = compact ? 6 : 10;
            button.BorderThickness = 1;
            button.BorderColor = border;
            button.FillColor = fill;
            button.ForeColor = fore;
            button.HoverState.FillColor = hoverFill;
            button.HoverState.ForeColor = hoverFore;
            button.HoverState.BorderColor = border;
            button.Font = new Font(UiTheme.FontFamily, compact ? 11F : 9.5F, FontStyle.Bold);

            if (compact)
            {
                button.Height = 26;
                button.Padding = new Padding(10, 0, 10, 0);
            }
        }

        public static void ApplyDisabled(Guna2Button button)
        {
            button.FillColor = UiTheme.BtnNeutralBg;
            button.ForeColor = UiTheme.BtnGhostFore;
            button.BorderColor = UiTheme.BtnNeutralBorder;
            button.HoverState.FillColor = UiTheme.BtnNeutralBg;
            button.HoverState.ForeColor = UiTheme.BtnGhostFore;
            button.HoverState.BorderColor = UiTheme.BtnNeutralBorder;
        }

        public static void ApplyGridColumn(DataGridViewButtonColumn column, UiButtonKind kind, int width)
        {
            var (fill, fore, _, hoverFill, hoverFore) = Palette(kind);

            column.Width = width;
            column.FlatStyle = FlatStyle.Flat;
            column.DefaultCellStyle.BackColor = fill;
            column.DefaultCellStyle.ForeColor = fore;
            column.DefaultCellStyle.SelectionBackColor = hoverFill;
            column.DefaultCellStyle.SelectionForeColor = hoverFore;
            column.DefaultCellStyle.Font = new Font(UiTheme.FontFamily, 11F, FontStyle.Bold);
            column.DefaultCellStyle.Padding = new Padding(10, 0, 10, 0);
        }

        private static (Color fill, Color fore, Color border, Color hoverFill, Color hoverFore) Palette(UiButtonKind kind)
        {
            return kind switch
            {
                UiButtonKind.Primary => (UiTheme.BtnPrimaryBg, UiTheme.BtnPrimaryFore, UiTheme.BtnPrimaryBorder, UiTheme.BtnPrimaryBg, UiTheme.BtnPrimaryFore),
                UiButtonKind.Success => (UiTheme.BtnSuccessBg, UiTheme.BtnSuccessFore, UiTheme.BtnSuccessBorder, UiTheme.BtnSuccessBg, UiTheme.BtnSuccessFore),
                UiButtonKind.Neutral => (UiTheme.BtnNeutralBg, UiTheme.BtnNeutralFore, UiTheme.BtnNeutralBorder, UiTheme.BtnNeutralBg, UiTheme.BtnNeutralFore),
                UiButtonKind.Ghost => (UiTheme.BtnGhostBg, UiTheme.BtnGhostFore, UiTheme.BtnGhostBorder, UiTheme.BtnNeutralBg, UiTheme.BtnGhostFore),
                UiButtonKind.Danger => (UiTheme.BtnDangerBg, UiTheme.BtnDangerFore, UiTheme.BtnDangerBorder, UiTheme.BtnDangerBg, UiTheme.BtnDangerFore),
                UiButtonKind.DangerOutline => (UiTheme.BtnGhostBg, UiTheme.BtnDangerOutlineFore, UiTheme.BtnDangerBorder, UiTheme.BtnDangerBg, UiTheme.BtnDangerOutlineFore),
                UiButtonKind.SuccessOutline => (Color.Transparent, UiTheme.BtnSuccessFore, UiTheme.BtnSuccessFore, Color.FromArgb(22, 163, 74), Color.White),
                UiButtonKind.Info => (UiTheme.BtnInfoBg, UiTheme.BtnInfoFore, UiTheme.BtnInfoBorder, UiTheme.BtnInfoBg, UiTheme.BtnInfoFore),
                UiButtonKind.Warning => (UiTheme.BtnWarningBg, UiTheme.BtnWarningFore, UiTheme.BtnWarningBorder, UiTheme.BtnWarningBg, UiTheme.BtnWarningFore),
                _ => (UiTheme.BtnNeutralBg, UiTheme.BtnNeutralFore, UiTheme.BtnNeutralBorder, UiTheme.BtnNeutralBg, UiTheme.BtnNeutralFore)
            };
        }
    }
}
