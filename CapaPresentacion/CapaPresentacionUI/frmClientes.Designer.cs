using System.Drawing;
using System.Windows.Forms;
using CapaPresentacionUI.Common;

namespace CapaPresentacionUI
{
    partial class frmClientes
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
            this.pnlPrincipal       = new Panel();
            this.pnlContenido       = new Panel();
            this.dgvClientes        = new Guna.UI2.WinForms.Guna2DataGridView();
            this.pnlFiltros         = new Panel();
            this.pnlEstadoToggle    = new Guna.UI2.WinForms.Guna2Panel();
            this.btnActivos         = new Guna.UI2.WinForms.Guna2Button();
            this.btnInactivos       = new Guna.UI2.WinForms.Guna2Button();
            this.btnConAlergias     = ButtonFactory.ChipWarning("Con alergias");
            this.btnConDeuda        = ButtonFactory.ChipDanger("Con deuda");
            this.cboConsentimientos = InputFactory.ComboBox(new Size(260, 36));
            this.txtBuscar          = InputFactory.TextBox("Buscar por nombre, teléfono, email...", new Size(280, 40));
            this.pnlTop             = new Panel();
            this.btnNuevo           = ButtonFactory.Primary("+ Nuevo Cliente", new Size(178, 44));
            this.btnHistorial       = ButtonFactory.Outline("Ver historial", new Size(158, 40));
            this.lblTitulo          = new Label();

            this.pnlPrincipal.SuspendLayout();
            this.pnlContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientes)).BeginInit();
            this.pnlFiltros.SuspendLayout();
            this.pnlEstadoToggle.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();

            // ── pnlPrincipal ─────────────────────────────────────────────────
            this.pnlPrincipal.BackColor = UiTheme.GhostWhite;
            this.pnlPrincipal.Controls.Add(this.pnlContenido);
            this.pnlPrincipal.Controls.Add(this.pnlFiltros);
            this.pnlPrincipal.Controls.Add(this.pnlTop);
            this.pnlPrincipal.Dock = DockStyle.Fill;

            // ── pnlTop ───────────────────────────────────────────────────────
            this.pnlTop.BackColor = UiTheme.GhostWhite;
            this.pnlTop.Controls.Add(this.btnNuevo);
            this.pnlTop.Controls.Add(this.btnHistorial);
            this.pnlTop.Controls.Add(this.lblTitulo);
            this.pnlTop.Dock = DockStyle.Top;
            this.pnlTop.Height = 88;
            this.pnlTop.Padding = new Padding(32, 0, 32, 0);

            // ── lblTitulo (título de página, 22F) ────────────────────────────
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new Font(UiTheme.FontFamily, 22F, FontStyle.Bold);
            this.lblTitulo.ForeColor = UiTheme.TextPrimary;
            this.lblTitulo.Location = new Point(32, 32);
            this.lblTitulo.Text = "Clientes";

            // ── btnNuevo (negro) y btnHistorial (outline) ────────────────────
            this.btnNuevo.Anchor      = AnchorStyles.Top | AnchorStyles.Right;
            this.btnNuevo.BorderRadius = 14;
            this.btnNuevo.Location    = new Point(1068, 18);

            this.btnHistorial.Anchor      = AnchorStyles.Top | AnchorStyles.Right;
            this.btnHistorial.BorderRadius = 14;
            this.btnHistorial.Enabled     = false;
            this.btnHistorial.Font        = new Font(UiTheme.FontFamily, 9.5F, FontStyle.Bold);
            this.btnHistorial.ForeColor   = UiTheme.MistySteel;
            this.btnHistorial.HoverState.FillColor = UiTheme.GhostWhite;
            this.btnHistorial.HoverState.ForeColor = UiTheme.TextPrimary;
            this.btnHistorial.Location    = new Point(900, 20);

            // ── pnlFiltros ───────────────────────────────────────────────────
            this.pnlFiltros.BackColor = UiTheme.GhostWhite;
            this.pnlFiltros.Controls.Add(this.pnlEstadoToggle);
            this.pnlFiltros.Controls.Add(this.btnConAlergias);
            this.pnlFiltros.Controls.Add(this.btnConDeuda);
            this.pnlFiltros.Controls.Add(this.cboConsentimientos);
            this.pnlFiltros.Controls.Add(this.txtBuscar);
            this.pnlFiltros.Dock = DockStyle.Top;
            this.pnlFiltros.Height = 62;
            this.pnlFiltros.Padding = new Padding(32, 0, 32, 0);

            // ── txtBuscar (override BorderRadius=20 para pill) ───────────────
            this.txtBuscar.BorderRadius = 20;
            this.txtBuscar.FillColor    = Color.White;
            this.txtBuscar.Location     = new Point(32, 11);

            // ── cboConsentimientos (override BorderRadius=20) ────────────────
            this.cboConsentimientos.BorderRadius = 20;
            this.cboConsentimientos.BorderColor  = UiTheme.BorderLight;
            this.cboConsentimientos.Font         = new Font(UiTheme.FontFamily, 9.5F);
            this.cboConsentimientos.ForeColor    = UiTheme.TextSecondary;
            this.cboConsentimientos.ItemHeight   = 30;
            this.cboConsentimientos.Location     = new Point(328, 13);

            // ── Chips Con deuda (rojo) + Con alergias (amarillo) ─────────────
            this.btnConDeuda.Location    = new Point(598, 15);
            this.btnConDeuda.Size        = new Size(132, 32);
            this.btnConDeuda.BorderRadius = 16;

            this.btnConAlergias.Location    = new Point(740, 15);
            this.btnConAlergias.Size        = new Size(146, 32);
            this.btnConAlergias.BorderRadius = 16;

            // ── pnlEstadoToggle (pill Activos/Inactivos) ─────────────────────
            this.pnlEstadoToggle.Name        = "pnlEstadoToggle";
            this.pnlEstadoToggle.Anchor      = AnchorStyles.Top | AnchorStyles.Right;
            this.pnlEstadoToggle.BackColor   = Color.Transparent;
            this.pnlEstadoToggle.BorderRadius = 20;
            this.pnlEstadoToggle.FillColor   = UiTheme.PillBackground;
            this.pnlEstadoToggle.Controls.Add(this.btnActivos);
            this.pnlEstadoToggle.Controls.Add(this.btnInactivos);
            this.pnlEstadoToggle.Location    = new Point(946, 11);
            this.pnlEstadoToggle.Size        = new Size(288, 40);

            ConfigurarPillButton(this.btnActivos,   "Activos",   new Point(2, 3),   isFirst: true);
            ConfigurarPillButton(this.btnInactivos, "Inactivos", new Point(146, 3), isFirst: false);

            // ── pnlContenido (grilla) ────────────────────────────────────────
            this.pnlContenido.BackColor = UiTheme.GhostWhite;
            this.pnlContenido.Controls.Add(this.dgvClientes);
            this.pnlContenido.Dock = DockStyle.Fill;
            this.pnlContenido.Padding = new Padding(32, 12, 32, 32);

            // ── dgvClientes ──────────────────────────────────────────────────
            this.dgvClientes.Dock = DockStyle.Fill;
            this.dgvClientes.BackgroundColor = UiTheme.GhostWhite;
            this.dgvClientes.BorderStyle = BorderStyle.None;
            this.dgvClientes.RowTemplate.Height = 62;
            this.dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // ── frmClientes ──────────────────────────────────────────────────
            this.ClientSize = new Size(1280, 720);
            this.Controls.Add(this.pnlPrincipal);
            this.FormBorderStyle = FormBorderStyle.None;
            this.Name = "frmClientes";

            this.pnlPrincipal.ResumeLayout(false);
            this.pnlContenido.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientes)).EndInit();
            this.pnlFiltros.ResumeLayout(false);
            this.pnlEstadoToggle.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);
        }

        /// <summary>Botones radio del pill Activos/Inactivos (patrón específico).</summary>
        private void ConfigurarPillButton(Guna.UI2.WinForms.Guna2Button btn, string text, Point location, bool isFirst)
        {
            btn.Name                   = isFirst ? "btnActivos" : "btnInactivos";
            btn.BorderRadius           = 14;
            btn.ButtonMode             = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            btn.FillColor              = Color.Transparent;
            btn.CheckedState.FillColor = Color.White;
            btn.CheckedState.ForeColor = UiTheme.Strawberry;
            btn.Cursor                 = Cursors.Hand;
            btn.ForeColor              = UiTheme.MistySteel;
            btn.HoverState.FillColor   = UiTheme.AccentPurpleLight;
            btn.HoverState.ForeColor   = UiTheme.Strawberry;
            btn.Font                   = new Font(UiTheme.FontFamily, 9F, FontStyle.Bold);
            btn.Location               = location;
            btn.Size                   = new Size(140, 34);
            btn.Text                   = text;
            if (isFirst) btn.Checked = true;
        }

        #endregion

        private System.Windows.Forms.Panel pnlPrincipal;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitulo;
        private Guna.UI2.WinForms.Guna2Button btnNuevo;
        private Guna.UI2.WinForms.Guna2Button btnHistorial;
        private System.Windows.Forms.Panel pnlFiltros;
        private Guna.UI2.WinForms.Guna2TextBox txtBuscar;
        private Guna.UI2.WinForms.Guna2ComboBox cboConsentimientos;
        private Guna.UI2.WinForms.Guna2Button btnConDeuda;
        private Guna.UI2.WinForms.Guna2Button btnConAlergias;
        private Guna.UI2.WinForms.Guna2Panel pnlEstadoToggle;
        private Guna.UI2.WinForms.Guna2Button btnActivos;
        private Guna.UI2.WinForms.Guna2Button btnInactivos;
        private System.Windows.Forms.Panel pnlContenido;
        private Guna.UI2.WinForms.Guna2DataGridView dgvClientes;
    }
}
