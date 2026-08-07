using Guna.UI2.WinForms;
using System.Drawing;
using System.Windows.Forms;

namespace CapaPresentacionUI
{
    public static class DataGridViewStyler
    {
        public static void ApplyModernStyle(Guna2DataGridView dgv)
        {
            if (dgv == null) return;

            // Modern Light Palette (Images 1, 13, 14, 15 style)
            Color colorHeader = Color.White;
            Color colorHeaderFore = Color.FromArgb(90, 99, 117);  // Blueberry Meadow TextSecondary
            Color colorFondoFilas = Color.White;
            Color colorFondoGeneral = Color.White;
            Color colorSeleccion = Color.FromArgb(232, 237, 248); // Light Blueberry selection
            Color colorGrid = Color.FromArgb(228, 225, 218);       // BorderLight

            // Configuration
            dgv.AutoGenerateColumns = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.RowHeadersVisible = false;
            dgv.EnableHeadersVisualStyles = false;
            dgv.GridColor = colorGrid;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.BackgroundColor = colorFondoGeneral;

            // Header Style
            dgv.ColumnHeadersDefaultCellStyle.BackColor = colorHeader;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = colorHeaderFore;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = colorHeader;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = colorHeaderFore;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font(UiTheme.FontFamily, 9F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersHeight = 50;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Rows Style
            dgv.DefaultCellStyle.BackColor = colorFondoFilas;
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(55, 65, 81); // Gray 700
            dgv.DefaultCellStyle.SelectionBackColor = colorSeleccion;
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(17, 24, 39); // Gray 900
            dgv.DefaultCellStyle.Font = new Font(UiTheme.FontFamily, 9F, FontStyle.Regular);
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.RowTemplate.Height = 55;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(254, 254, 254);

            // Guna Theme Sync
            dgv.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Default;
            dgv.ThemeStyle.HeaderStyle.BackColor = colorHeader;
            dgv.ThemeStyle.HeaderStyle.ForeColor = colorHeaderFore;
            dgv.ThemeStyle.RowsStyle.SelectionBackColor = colorSeleccion;
            dgv.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(17, 24, 39);
        }

        // Aliases for backward compatibility
        public static void AplicarEstilo(Guna2DataGridView dgv) => ApplyModernStyle(dgv);
        public static void ApplyStandardStyle(Guna2DataGridView dgv) => ApplyModernStyle(dgv);
    }
}