using System.Drawing;
using System.Windows.Forms;
using CapaPresentacionUI.Common;

namespace CapaPresentacionUI
{
    partial class frmMovimientos
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlPrincipal     = new Panel();
            pnlTop           = new Panel();
            lblTitulo        = new Label();
            pnlFiltros       = new Panel();
            cboProducto      = new Guna.UI2.WinForms.Guna2ComboBox();
            lblProducto      = new Label();
            // Desde/Hasta inline con Y=8/28
            lblDesde         = new Label();
            dtpDesde         = ConfigurarRangoFecha(new Point(29, 28));
            lblHasta         = new Label();
            dtpHasta         = ConfigurarRangoFecha(new Point(195, 28));
            btnBuscar        = ButtonFactory.Primary("Buscar", new Size(100, 38));
            lblCount         = new Label();
            pnlGrid          = new Panel();
            pnlGridContainer = new Guna.UI2.WinForms.Guna2Panel();
            dgvMovimientos   = new Guna.UI2.WinForms.Guna2DataGridView();

            pnlPrincipal.SuspendLayout();
            pnlTop.SuspendLayout();
            pnlFiltros.SuspendLayout();
            pnlGrid.SuspendLayout();
            pnlGridContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMovimientos).BeginInit();
            SuspendLayout();

            // ── pnlPrincipal ─────────────────────────────────────────
            pnlPrincipal.BackColor = UiTheme.GhostWhite;
            pnlPrincipal.Dock      = DockStyle.Fill;
            pnlPrincipal.Controls.Add(pnlGrid);
            pnlPrincipal.Controls.Add(pnlFiltros);
            pnlPrincipal.Controls.Add(pnlTop);

            // ── pnlTop ───────────────────────────────────────────────
            pnlTop.BackColor = UiTheme.GhostWhite;
            pnlTop.Dock      = DockStyle.Top;
            pnlTop.Height    = 62;
            pnlTop.Padding   = new Padding(32, 0, 32, 0);
            pnlTop.Controls.Add(lblTitulo);

            // lblTitulo — custom 22F Bold (página principal, no modal)
            lblTitulo.AutoSize  = true;
            lblTitulo.Font      = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitulo.ForeColor = UiTheme.TextPrimary;
            lblTitulo.Location  = new Point(32, 12);
            lblTitulo.Text      = "Movimientos de Stock";

            // ── pnlFiltros ───────────────────────────────────────────
            // Sin chips de tipo: la grilla siempre muestra salidas por venta.
            pnlFiltros.BackColor = UiTheme.GhostWhite;
            pnlFiltros.Dock      = DockStyle.Top;
            pnlFiltros.Height    = 76;
            pnlFiltros.Padding   = new Padding(0);
            pnlFiltros.Controls.Add(lblDesde);
            pnlFiltros.Controls.Add(dtpDesde);
            pnlFiltros.Controls.Add(lblHasta);
            pnlFiltros.Controls.Add(dtpHasta);
            pnlFiltros.Controls.Add(lblProducto);
            pnlFiltros.Controls.Add(cboProducto);
            pnlFiltros.Controls.Add(btnBuscar);
            pnlFiltros.Controls.Add(lblCount);

            // lblDesde
            lblDesde.Text = "Desde";
            lblDesde.Font = new Font(UiTheme.FontFamily, 8.5F, FontStyle.Bold);
            lblDesde.ForeColor = UiTheme.TextSecondary;
            lblDesde.AutoSize = true;
            lblDesde.Location = new Point(29, 8);

            // lblHasta
            lblHasta.Text = "Hasta";
            lblHasta.Font = new Font(UiTheme.FontFamily, 8.5F, FontStyle.Bold);
            lblHasta.ForeColor = UiTheme.TextSecondary;
            lblHasta.AutoSize = true;
            lblHasta.Location = new Point(195, 8);

            // lblProducto
            lblProducto.Text = "Producto";
            lblProducto.Font = new Font(UiTheme.FontFamily, 8.5F, FontStyle.Bold);
            lblProducto.ForeColor = UiTheme.TextSecondary;
            lblProducto.AutoSize = true;
            lblProducto.Location = new Point(365, 8);

            // cboProducto — overrides para consistencia total con txtBusqueda de Ventas
            cboProducto.BorderRadius = 10;
            cboProducto.BorderColor  = UiTheme.BorderLight;
            cboProducto.BorderThickness = 1;
            cboProducto.FillColor    = Color.White;
            cboProducto.FocusedState.BorderColor = UiTheme.FocusBorder;
            cboProducto.Font         = new Font(UiTheme.FontFamily, 9.5F);
            cboProducto.ForeColor    = UiTheme.TextPrimary;
            cboProducto.Location     = new Point(365, 28);
            cboProducto.Size         = new Size(180, 38);

            // btnBuscar — primario negro, alineado vertical con los dtp
            btnBuscar.BorderRadius = 10;
            btnBuscar.Font         = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBuscar.Location     = new Point(560, 28);
            btnBuscar.Size         = new Size(100, 38);

            // lblCount
            lblCount.Anchor    = AnchorStyles.Top | AnchorStyles.Right;
            lblCount.AutoSize  = true;
            lblCount.Font      = new Font("Segoe UI", 9F);
            lblCount.ForeColor = UiTheme.TextInactive;
            lblCount.Location  = new Point(1120, 32);
            lblCount.Text      = "";

            // ── pnlGrid ──────────────────────────────────────────────
            pnlGrid.BackColor = UiTheme.GhostWhite;
            pnlGrid.Dock      = DockStyle.Fill;
            pnlGrid.Padding   = new Padding(32, 12, 32, 20);
            pnlGrid.Controls.Add(pnlGridContainer);

            // pnlGridContainer (card)
            pnlGridContainer.BorderRadius = 16;
            pnlGridContainer.FillColor    = Color.White;
            pnlGridContainer.Dock         = DockStyle.Fill;
            pnlGridContainer.Controls.Add(dgvMovimientos);

            // dgvMovimientos
            dgvMovimientos.AllowUserToAddRows  = false;
            dgvMovimientos.BackgroundColor     = Color.White;
            dgvMovimientos.BorderStyle         = BorderStyle.None;
            dgvMovimientos.Dock                = DockStyle.Fill;
            dgvMovimientos.ReadOnly            = true;
            dgvMovimientos.RowHeadersVisible   = false;
            dgvMovimientos.RowTemplate.Height  = 62;
            dgvMovimientos.SelectionMode       = DataGridViewSelectionMode.FullRowSelect;

            // ── frmMovimientos ───────────────────────────────────────
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode       = AutoScaleMode.Font;
            ClientSize      = new Size(1280, 720);
            Controls.Add(pnlPrincipal);
            FormBorderStyle = FormBorderStyle.None;
            Name            = "frmMovimientos";

            pnlPrincipal.ResumeLayout(false);
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlFiltros.ResumeLayout(false);
            pnlFiltros.PerformLayout();
            pnlGrid.ResumeLayout(false);
            pnlGridContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMovimientos).EndInit();
            ResumeLayout(false);
        }

        /// <summary>DateTimePicker de filtro de rango (label arriba + dtp formato corto).</summary>
        private static Guna.UI2.WinForms.Guna2DateTimePicker ConfigurarRangoFecha(Point location)
        {
            return new Guna.UI2.WinForms.Guna2DateTimePicker
            {
                BorderRadius    = 10,
                BorderColor     = UiTheme.BorderLight,
                BorderThickness = 1,
                FillColor       = Color.White,
                Font            = new Font(UiTheme.FontFamily, 9.5F),
                ForeColor       = UiTheme.TextPrimary,
                Format          = DateTimePickerFormat.Short,
                Location        = location,
                Size            = new Size(150, 38)
            };
        }

        #endregion

        private Panel                                pnlPrincipal;
        private Panel                                pnlTop;
        private Label                                lblTitulo;
        private Panel                                pnlFiltros;
        private Label                                lblProducto;
        private Guna.UI2.WinForms.Guna2ComboBox     cboProducto;
        private Label                                lblDesde;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpDesde;
        private Label                                lblHasta;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpHasta;
        private Guna.UI2.WinForms.Guna2Button       btnBuscar;
        private Label                                lblCount;
        private Panel                                pnlGrid;
        private Guna.UI2.WinForms.Guna2Panel        pnlGridContainer;
        private Guna.UI2.WinForms.Guna2DataGridView dgvMovimientos;
    }
}
