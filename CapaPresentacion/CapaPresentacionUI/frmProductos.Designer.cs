using System.Drawing;
using System.Windows.Forms;
using CapaPresentacionUI.Common;

namespace CapaPresentacionUI
{
    partial class frmProductos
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
            this.pnlPrincipal     = new Panel();
            this.pnlTop           = new Panel();
            this.lblTitulo        = new Label();
            this.btnNuevo         = ButtonFactory.Primary("+ Nuevo Producto", new Size(178, 44));
            this.btnGestionar     = ButtonFactory.Primary("Gestionar", new Size(160, 44));
            this.btnStock         = ButtonFactory.ChipLilac("Stock");
            this.btnBajoStockCount = ButtonFactory.ChipDanger("Bajo Stock (0)");
            this.btnPorVencer     = ButtonFactory.ChipWarning("Por Vencer (0)");
            this.pnlFiltros       = new Panel();
            this.txtBuscar        = InputFactory.TextBox("Buscar producto o marca...", new Size(280, 40));
            this.pnlChips         = new FlowLayoutPanel();
            this.pnlEstado        = new Guna.UI2.WinForms.Guna2Panel();
            this.btnActivos       = new Guna.UI2.WinForms.Guna2Button();
            this.btnInactivos     = new Guna.UI2.WinForms.Guna2Button();
            this.pnlGrid          = new Panel();
            this.dgvProductos     = new Guna.UI2.WinForms.Guna2DataGridView();
            this.lblEstadoVacio   = new Label();

            this.pnlPrincipal.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.pnlFiltros.SuspendLayout();
            this.pnlEstado.SuspendLayout();
            this.pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).BeginInit();
            this.SuspendLayout();

            // ── pnlPrincipal ─────────────────────────────────────────
            this.pnlPrincipal.BackColor = UiTheme.GhostWhite;
            this.pnlPrincipal.Controls.Add(this.pnlGrid);
            this.pnlPrincipal.Controls.Add(this.pnlFiltros);
            this.pnlPrincipal.Controls.Add(this.pnlTop);
            this.pnlPrincipal.Dock = DockStyle.Fill;

            // ── pnlTop ───────────────────────────────────────────────
            this.pnlTop.BackColor = UiTheme.GhostWhite;
            this.pnlTop.Controls.Add(this.btnPorVencer);
            this.pnlTop.Controls.Add(this.btnBajoStockCount);
            this.pnlTop.Controls.Add(this.btnStock);
            this.pnlTop.Controls.Add(this.btnGestionar);
            this.pnlTop.Controls.Add(this.lblTitulo);
            this.pnlTop.Controls.Add(this.btnNuevo);
            this.pnlTop.Dock = DockStyle.Top;
            this.pnlTop.Height = 88;
            this.pnlTop.Padding = new Padding(32, 0, 32, 0);

            // ── lblTitulo (título de página, 22F) ────────────────────
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new Font(UiTheme.FontFamily, 22F, FontStyle.Bold);
            this.lblTitulo.ForeColor = UiTheme.TextPrimary;
            this.lblTitulo.Location = new Point(32, 32);
            this.lblTitulo.Text = "Inventario";

            // ── Botones derecha (anchor + posiciones — el .cs reordena en runtime) ──
            this.btnNuevo.Anchor      = AnchorStyles.Top | AnchorStyles.Right;
            this.btnNuevo.BorderRadius = 14;
            this.btnNuevo.Location    = new Point(1068, 18);

            this.btnGestionar.Anchor      = AnchorStyles.Top | AnchorStyles.Right;
            this.btnGestionar.BorderRadius = 14;
            this.btnGestionar.Location    = new Point(1086, 11);

            this.btnStock.Anchor   = AnchorStyles.Top | AnchorStyles.Right;
            this.btnStock.Location = new Point(590, 11);
            this.btnStock.Size     = new Size(132, 40);

            this.btnBajoStockCount.Anchor   = AnchorStyles.Top | AnchorStyles.Right;
            this.btnBajoStockCount.Location = new Point(730, 20);
            this.btnBajoStockCount.Size     = new Size(158, 40);

            this.btnPorVencer.Anchor   = AnchorStyles.Top | AnchorStyles.Right;
            this.btnPorVencer.Location = new Point(896, 20);
            this.btnPorVencer.Size     = new Size(158, 40);

            // ── pnlFiltros ───────────────────────────────────────────
            this.pnlFiltros.BackColor = UiTheme.GhostWhite;
            this.pnlFiltros.Controls.Add(this.pnlEstado);
            this.pnlFiltros.Controls.Add(this.pnlChips);
            this.pnlFiltros.Controls.Add(this.txtBuscar);
            this.pnlFiltros.Dock = DockStyle.Top;
            this.pnlFiltros.Height = 62;
            this.pnlFiltros.Padding = new Padding(32, 0, 32, 0);

            // ── txtBuscar (override BorderRadius=20 para pill) ───────
            this.txtBuscar.BorderRadius = 20;
            this.txtBuscar.FillColor    = Color.White;
            this.txtBuscar.Location     = new Point(32, 11);

            // ── pnlChips ─────────────────────────────────────────────
            this.pnlChips.BackColor    = Color.Transparent;
            this.pnlChips.Location     = new Point(328, 13);
            this.pnlChips.Size         = new Size(520, 36);
            this.pnlChips.WrapContents = false;

            // ── pnlEstado (pill Activos / Inactivos) ─────────────────
            this.pnlEstado.Name        = "pnlEstado";
            this.pnlEstado.Anchor      = AnchorStyles.Top | AnchorStyles.Right;
            this.pnlEstado.BackColor   = Color.Transparent;
            this.pnlEstado.BorderRadius = 20;
            this.pnlEstado.FillColor   = UiTheme.PillBackground;
            this.pnlEstado.Location    = new Point(946, 11);
            this.pnlEstado.Size        = new Size(288, 40);
            this.pnlEstado.Controls.Add(this.btnActivos);
            this.pnlEstado.Controls.Add(this.btnInactivos);

            ConfigurarPillButton(this.btnActivos,   "Activos",   new Point(2, 3),   isFirst: true);
            ConfigurarPillButton(this.btnInactivos, "Inactivos", new Point(146, 3), isFirst: false);

            // ── pnlGrid ──────────────────────────────────────────────
            this.pnlGrid.BackColor = UiTheme.GhostWhite;
            this.pnlGrid.Controls.Add(this.dgvProductos);
            this.pnlGrid.Controls.Add(this.lblEstadoVacio);
            this.pnlGrid.Dock = DockStyle.Fill;
            this.pnlGrid.Padding = new Padding(32, 12, 32, 32);

            // ── dgvProductos ─────────────────────────────────────────
            this.dgvProductos.Dock = DockStyle.Fill;
            this.dgvProductos.BackgroundColor = UiTheme.GhostWhite;
            this.dgvProductos.BorderStyle = BorderStyle.None;
            this.dgvProductos.RowTemplate.Height = 62;
            this.dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // ── lblEstadoVacio ───────────────────────────────────────
            this.lblEstadoVacio.Text = "No se encontraron resultados...";
            this.lblEstadoVacio.Font = new Font(UiTheme.FontFamily, 12F);
            this.lblEstadoVacio.ForeColor = Color.Gray;
            this.lblEstadoVacio.Dock = DockStyle.Fill;
            this.lblEstadoVacio.TextAlign = ContentAlignment.MiddleCenter;
            this.lblEstadoVacio.Visible = false;

            // ── Form ─────────────────────────────────────────────────
            this.ClientSize = new Size(1280, 720);
            this.Controls.Add(this.pnlPrincipal);
            this.FormBorderStyle = FormBorderStyle.None;
            this.Name = "frmProductos";

            this.pnlPrincipal.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlFiltros.ResumeLayout(false);
            this.pnlEstado.ResumeLayout(false);
            this.pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).EndInit();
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
        private Guna.UI2.WinForms.Guna2Button btnBajoStockCount;
        private Guna.UI2.WinForms.Guna2Button btnPorVencer;
        private System.Windows.Forms.Panel pnlFiltros;
        private Guna.UI2.WinForms.Guna2TextBox txtBuscar;
        private System.Windows.Forms.FlowLayoutPanel pnlChips;
        private Guna.UI2.WinForms.Guna2Panel pnlEstado;
        private Guna.UI2.WinForms.Guna2Button btnStock;
        private Guna.UI2.WinForms.Guna2Button btnGestionar;
        private Guna.UI2.WinForms.Guna2Button btnActivos;
        private Guna.UI2.WinForms.Guna2Button btnInactivos;
        private System.Windows.Forms.Panel pnlGrid;
        private Guna.UI2.WinForms.Guna2DataGridView dgvProductos;
        private System.Windows.Forms.Label lblEstadoVacio;
    }
}
