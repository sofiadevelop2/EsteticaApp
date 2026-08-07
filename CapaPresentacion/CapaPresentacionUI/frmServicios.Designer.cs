using CapaPresentacionUI.Common;

namespace CapaPresentacionUI
{
    partial class frmServicios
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
            this.pnlPrincipal   = new System.Windows.Forms.Panel();
            this.pnlOverlay     = new System.Windows.Forms.Panel();
            this.pnlTop         = new System.Windows.Forms.Panel();
            this.lblTitulo      = new System.Windows.Forms.Label();
            this.btnNuevo       = ButtonFactory.Primary("+ Nuevo Servicio", new System.Drawing.Size(178, 44));
            this.btnCategorias  = ButtonFactory.Primary("Gestionar", new System.Drawing.Size(160, 44));
            this.pnlFiltros     = new System.Windows.Forms.Panel();
            this.txtBuscar      = InputFactory.TextBox("Buscar servicio...", new System.Drawing.Size(280, 40));
            this.pnlChips       = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlEstado      = new Guna.UI2.WinForms.Guna2Panel();
            this.btnActivos     = new Guna.UI2.WinForms.Guna2Button();
            this.btnInactivos   = new Guna.UI2.WinForms.Guna2Button();
            this.pnlGrid        = new System.Windows.Forms.Panel();
            this.dgvServicios   = new Guna.UI2.WinForms.Guna2DataGridView();
            this.lblEstadoVacio = new System.Windows.Forms.Label();

            this.pnlPrincipal.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.pnlFiltros.SuspendLayout();
            this.pnlEstado.SuspendLayout();
            this.pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvServicios)).BeginInit();
            this.SuspendLayout();

            // ── pnlPrincipal ─────────────────────────────────────────
            this.pnlPrincipal.BackColor = UiTheme.GhostWhite;
            this.pnlPrincipal.Controls.Add(this.pnlOverlay);
            this.pnlPrincipal.Controls.Add(this.pnlGrid);
            this.pnlPrincipal.Controls.Add(this.pnlFiltros);
            this.pnlPrincipal.Controls.Add(this.pnlTop);
            this.pnlPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;

            // ── pnlTop ───────────────────────────────────────────────
            this.pnlTop.BackColor = UiTheme.GhostWhite;
            this.pnlTop.Controls.Add(this.lblTitulo);
            this.pnlTop.Controls.Add(this.btnCategorias);
            this.pnlTop.Controls.Add(this.btnNuevo);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Height = 88;
            this.pnlTop.Padding = new System.Windows.Forms.Padding(32, 0, 32, 0);

            // ── lblTitulo (título de página, 22F) ────────────────────
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font(UiTheme.FontFamily, 22F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = UiTheme.TextPrimary;
            this.lblTitulo.Location = new System.Drawing.Point(32, 32);
            this.lblTitulo.Text = "Servicios";

            // ── btnNuevo y btnCategorias (posición/anchor) ───────────
            this.btnNuevo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnNuevo.BorderRadius = 14;
            this.btnNuevo.Location = new System.Drawing.Point(1068, 18);

            this.btnCategorias.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnCategorias.BorderRadius = 14;
            this.btnCategorias.Location = new System.Drawing.Point(900, 18);

            // ── pnlOverlay (legacy — modal Gestionar centrado sin overlay) ──
            this.pnlOverlay.Visible = false;

            // ── pnlFiltros ───────────────────────────────────────────
            this.pnlFiltros.BackColor = UiTheme.GhostWhite;
            this.pnlFiltros.Controls.Add(this.txtBuscar);
            this.pnlFiltros.Controls.Add(this.pnlChips);
            this.pnlFiltros.Controls.Add(this.pnlEstado);
            this.pnlFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltros.Height = 62;
            this.pnlFiltros.Padding = new System.Windows.Forms.Padding(32, 0, 32, 0);

            // ── txtBuscar (override BorderRadius=20 para pill) ───────
            this.txtBuscar.BorderRadius = 20;
            this.txtBuscar.FillColor = System.Drawing.Color.White;
            this.txtBuscar.Location = new System.Drawing.Point(32, 11);

            // ── pnlChips (FlowLayoutPanel de chips de categoría) ─────
            this.pnlChips.BackColor = System.Drawing.Color.Transparent;
            this.pnlChips.Location = new System.Drawing.Point(328, 13);
            this.pnlChips.Size = new System.Drawing.Size(520, 36);
            this.pnlChips.WrapContents = false;

            // ── pnlEstado (pill Activos / Inactivos) ─────────────────
            this.pnlEstado.Name = "pnlEstado";
            this.pnlEstado.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.pnlEstado.BackColor = System.Drawing.Color.Transparent;
            this.pnlEstado.BorderRadius = 20;
            this.pnlEstado.FillColor = UiTheme.PillBackground;
            this.pnlEstado.Controls.Add(this.btnActivos);
            this.pnlEstado.Controls.Add(this.btnInactivos);
            this.pnlEstado.Location = new System.Drawing.Point(946, 11);
            this.pnlEstado.Size = new System.Drawing.Size(288, 40);

            ConfigurarPillButton(this.btnActivos,   "Activos",   new System.Drawing.Point(2, 3),   isFirst: true);
            ConfigurarPillButton(this.btnInactivos, "Inactivos", new System.Drawing.Point(146, 3), isFirst: false);

            // ── pnlGrid ──────────────────────────────────────────────
            this.pnlGrid.BackColor = UiTheme.GhostWhite;
            this.pnlGrid.Controls.Add(this.dgvServicios);
            this.pnlGrid.Controls.Add(this.lblEstadoVacio);
            this.pnlGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGrid.Padding = new System.Windows.Forms.Padding(32, 12, 32, 32);

            // ── dgvServicios ─────────────────────────────────────────
            this.dgvServicios.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvServicios.BackgroundColor = UiTheme.GhostWhite;
            this.dgvServicios.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvServicios.RowTemplate.Height = 62;
            this.dgvServicios.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // ── lblEstadoVacio (mensaje "sin resultados") ────────────
            this.lblEstadoVacio.Text = "No se encontraron resultados...";
            this.lblEstadoVacio.Font = new System.Drawing.Font(UiTheme.FontFamily, 12F);
            this.lblEstadoVacio.ForeColor = System.Drawing.Color.Gray;
            this.lblEstadoVacio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEstadoVacio.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEstadoVacio.Visible = false;

            // ── frmServicios ─────────────────────────────────────────
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.pnlPrincipal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmServicios";

            this.pnlPrincipal.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlFiltros.ResumeLayout(false);
            this.pnlEstado.ResumeLayout(false);
            this.pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvServicios)).EndInit();
            this.ResumeLayout(false);
        }

        /// <summary>
        /// Configura los botones radio del pill (Activos/Inactivos) — patrón específico
        /// del pnlEstado: transparente cuando inactivo, blanco cuando checked, hover azulado.
        /// </summary>
        private void ConfigurarPillButton(Guna.UI2.WinForms.Guna2Button btn, string text, System.Drawing.Point location, bool isFirst)
        {
            btn.Name                   = isFirst ? "btnActivos" : "btnInactivos";
            btn.BorderRadius           = 14;
            btn.ButtonMode             = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            btn.FillColor              = System.Drawing.Color.Transparent;
            btn.CheckedState.FillColor = System.Drawing.Color.White;
            btn.CheckedState.ForeColor = UiTheme.Strawberry;
            btn.Cursor                 = System.Windows.Forms.Cursors.Hand;
            btn.ForeColor              = UiTheme.MistySteel;
            btn.HoverState.FillColor   = UiTheme.AccentPurpleLight;
            btn.HoverState.ForeColor   = UiTheme.Strawberry;
            btn.Font                   = new System.Drawing.Font(UiTheme.FontFamily, 9F, System.Drawing.FontStyle.Bold);
            btn.Location               = location;
            btn.Size                   = new System.Drawing.Size(140, 34);
            btn.Text                   = text;
            if (isFirst) btn.Checked = true;
        }

        #endregion

        private System.Windows.Forms.Panel pnlPrincipal;
        private System.Windows.Forms.Panel pnlOverlay;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitulo;
        private Guna.UI2.WinForms.Guna2Button btnNuevo;
        private Guna.UI2.WinForms.Guna2Button btnCategorias;
        private System.Windows.Forms.Panel pnlFiltros;
        private Guna.UI2.WinForms.Guna2TextBox txtBuscar;
        private System.Windows.Forms.FlowLayoutPanel pnlChips;
        private Guna.UI2.WinForms.Guna2Panel pnlEstado;
        private Guna.UI2.WinForms.Guna2Button btnActivos;
        private Guna.UI2.WinForms.Guna2Button btnInactivos;
        private System.Windows.Forms.Panel pnlGrid;
        private Guna.UI2.WinForms.Guna2DataGridView dgvServicios;
        private System.Windows.Forms.Label lblEstadoVacio;
    }
}
