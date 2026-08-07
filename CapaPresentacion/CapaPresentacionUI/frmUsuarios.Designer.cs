using System.Drawing;
using System.Windows.Forms;
using CapaPresentacionUI.Common;

namespace CapaPresentacionUI
{
    partial class frmUsuarios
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
            this.pnlPrincipal    = new Panel();
            this.pnlTop          = new Panel();
            this.lblTitulo       = new Label();
            this.lblCounts       = new Label();
            this.btnNuevo        = ButtonFactory.Primary("+ Nuevo Usuario", new Size(178, 44));
            this.pnlFiltros      = new Panel();
            this.txtBuscar       = InputFactory.TextBox("Buscar usuario...", new Size(280, 40));
            this.pnlEstadoToggle = new Guna.UI2.WinForms.Guna2Panel();
            this.btnActivos      = new Guna.UI2.WinForms.Guna2Button();
            this.btnInactivos    = new Guna.UI2.WinForms.Guna2Button();
            this.cboFiltroRol    = InputFactory.ComboBox(new Size(240, 38));
            this.pnlGrid         = new Panel();
            this.dgvUsuarios     = new Guna.UI2.WinForms.Guna2DataGridView();

            this.pnlPrincipal.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.pnlFiltros.SuspendLayout();
            this.pnlEstadoToggle.SuspendLayout();
            this.pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.dgvUsuarios).BeginInit();
            this.SuspendLayout();

            // ── pnlTop ───────────────────────────────────────────────
            this.pnlTop.BackColor = UiTheme.GhostWhite;
            this.pnlTop.Controls.Add(this.btnNuevo);
            this.pnlTop.Controls.Add(this.lblCounts);
            this.pnlTop.Controls.Add(this.lblTitulo);
            this.pnlTop.Dock = DockStyle.Top;
            this.pnlTop.Height = 88;
            this.pnlTop.Padding = new Padding(32, 0, 32, 0);

            // ── lblTitulo (título página, 22F) ───────────────────────
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new Font(UiTheme.FontFamily, 22F, FontStyle.Bold);
            this.lblTitulo.ForeColor = UiTheme.TextPrimary;
            this.lblTitulo.Location = new Point(32, 32);
            this.lblTitulo.Text = "Usuarios";

            // ── lblCounts (oculto por default — lo activa el .cs) ────
            this.lblCounts.AutoSize = true;
            this.lblCounts.Font = new Font(UiTheme.FontFamily, 9.5F);
            this.lblCounts.ForeColor = UiTheme.MistySteel;
            this.lblCounts.Location = new Point(34, 62);
            this.lblCounts.Text = "0 activos · 0 total";
            this.lblCounts.Visible = false;

            // ── btnNuevo (negro) ─────────────────────────────────────
            this.btnNuevo.Anchor      = AnchorStyles.Top | AnchorStyles.Right;
            this.btnNuevo.BorderRadius = 14;
            this.btnNuevo.Location    = new Point(1068, 18);

            // ── pnlFiltros ───────────────────────────────────────────
            this.pnlFiltros.BackColor = UiTheme.GhostWhite;
            this.pnlFiltros.Controls.Add(this.cboFiltroRol);
            this.pnlFiltros.Controls.Add(this.pnlEstadoToggle);
            this.pnlFiltros.Controls.Add(this.txtBuscar);
            this.pnlFiltros.Dock = DockStyle.Top;
            this.pnlFiltros.Height = 62;
            this.pnlFiltros.Padding = new Padding(32, 0, 32, 0);

            // ── txtBuscar (override BorderRadius=20) ─────────────────
            this.txtBuscar.BorderRadius = 20;
            this.txtBuscar.FillColor    = Color.White;
            this.txtBuscar.Location     = new Point(32, 11);

            // ── cboFiltroRol (override BorderRadius=20) ──────────────
            this.cboFiltroRol.BorderRadius = 20;
            this.cboFiltroRol.FillColor    = Color.White;
            this.cboFiltroRol.Font         = new Font(UiTheme.FontFamily, 9.5F);
            this.cboFiltroRol.ForeColor    = UiTheme.TextSecondary;
            this.cboFiltroRol.ItemHeight   = 34;
            this.cboFiltroRol.Location     = new Point(328, 12);

            // ── pnlEstadoToggle (pill Activos/Inactivos) ─────────────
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

            // ── pnlGrid ─────────────────────────────────────────────
            this.pnlGrid.BackColor = UiTheme.GhostWhite;
            this.pnlGrid.Dock = DockStyle.Fill;
            this.pnlGrid.Padding = new Padding(32, 12, 32, 32);
            this.pnlGrid.Controls.Add(this.dgvUsuarios);

            // ── dgvUsuarios ──────────────────────────────────────────
            this.dgvUsuarios.Dock = DockStyle.Fill;
            this.dgvUsuarios.BackgroundColor = UiTheme.GhostWhite;
            this.dgvUsuarios.BorderStyle = BorderStyle.None;
            this.dgvUsuarios.RowTemplate.Height = 62;
            this.dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // ── pnlPrincipal ─────────────────────────────────────────
            this.pnlPrincipal.BackColor = UiTheme.GhostWhite;
            this.pnlPrincipal.Controls.Add(this.pnlGrid);
            this.pnlPrincipal.Controls.Add(this.pnlFiltros);
            this.pnlPrincipal.Controls.Add(this.pnlTop);
            this.pnlPrincipal.Dock = DockStyle.Fill;

            // ── frmUsuarios ──────────────────────────────────────────
            this.ClientSize = new Size(1280, 720);
            this.Controls.Add(this.pnlPrincipal);
            this.FormBorderStyle = FormBorderStyle.None;
            this.Name = "frmUsuarios";

            this.pnlPrincipal.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlFiltros.ResumeLayout(false);
            this.pnlEstadoToggle.ResumeLayout(false);
            this.pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)this.dgvUsuarios).EndInit();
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
        private System.Windows.Forms.Label lblCounts;
        private Guna.UI2.WinForms.Guna2Button btnNuevo;
        private System.Windows.Forms.Panel pnlFiltros;
        private Guna.UI2.WinForms.Guna2TextBox txtBuscar;
        private Guna.UI2.WinForms.Guna2Panel pnlEstadoToggle;
        private Guna.UI2.WinForms.Guna2Button btnActivos;
        private Guna.UI2.WinForms.Guna2Button btnInactivos;
        private Guna.UI2.WinForms.Guna2ComboBox cboFiltroRol;
        private System.Windows.Forms.Panel pnlGrid;
        private Guna.UI2.WinForms.Guna2DataGridView dgvUsuarios;
    }
}
