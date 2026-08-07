using System.Drawing;
using System.Windows.Forms;
using CapaPresentacionUI.Common;

namespace CapaPresentacionUI
{
    partial class frmProfesionales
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
            btnVerHorario    = new Guna.UI2.WinForms.Guna2Button();
            btnNuevo         = new Guna.UI2.WinForms.Guna2Button();
            pnlFiltros       = new Panel();
            txtBuscar        = new Guna.UI2.WinForms.Guna2TextBox();
            pnlEstado        = new Guna.UI2.WinForms.Guna2Panel();
            btnActivos       = ConfigurarPillButton("Activos",   new Point(2,   3), isChecked: true);
            btnInactivos     = ConfigurarPillButton("Inactivos", new Point(146, 3));
            pnlContenido     = new Panel();
            dgvProfesionales = new Guna.UI2.WinForms.Guna2DataGridView();

            pnlPrincipal.SuspendLayout();
            pnlTop.SuspendLayout();
            pnlFiltros.SuspendLayout();
            pnlEstado.SuspendLayout();
            pnlContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProfesionales).BeginInit();
            SuspendLayout();

            // ── pnlPrincipal ─────────────────────────────────────────
            pnlPrincipal.BackColor = UiTheme.GhostWhite;
            pnlPrincipal.Dock      = DockStyle.Fill;
            pnlPrincipal.Controls.Add(pnlContenido);
            pnlPrincipal.Controls.Add(pnlFiltros);
            pnlPrincipal.Controls.Add(pnlTop);

            // ── pnlTop ───────────────────────────────────────────────
            pnlTop.BackColor = UiTheme.GhostWhite;
            pnlTop.Dock      = DockStyle.Top;
            pnlTop.Height    = 88;
            pnlTop.Padding   = new Padding(32, 0, 32, 0);
            pnlTop.Controls.Add(btnVerHorario);
            pnlTop.Controls.Add(lblTitulo);
            pnlTop.Controls.Add(btnNuevo);

            // Título página (22F Bold)
            lblTitulo.AutoSize  = true;
            lblTitulo.Font      = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitulo.ForeColor = UiTheme.TextPrimary;
            lblTitulo.Location  = new Point(32, 32);
            lblTitulo.Text      = "Profesionales";

            // btnNuevo (lleno strawberry)
            btnNuevo.Anchor                 = AnchorStyles.Top | AnchorStyles.Right;
            btnNuevo.BorderRadius           = 14;
            btnNuevo.FillColor              = UiTheme.Strawberry;
            btnNuevo.HoverState.FillColor   = UiTheme.StrawberryHover;
            btnNuevo.Font                   = new Font(UiTheme.FontFamily, 10F, FontStyle.Bold);
            btnNuevo.ForeColor              = Color.White;
            btnNuevo.Cursor                 = Cursors.Hand;
            btnNuevo.Location               = new Point(1068, 18);
            btnNuevo.Size                   = new Size(178, 44);
            btnNuevo.Text                   = "+ Nuevo Profesional";

            // btnVerHorario (outline)
            btnVerHorario.Anchor               = AnchorStyles.Top | AnchorStyles.Right;
            btnVerHorario.BorderRadius         = 14;
            btnVerHorario.BorderThickness      = 1;
            btnVerHorario.BorderColor          = UiTheme.AliceBlue;
            btnVerHorario.FillColor            = Color.White;
            btnVerHorario.Font                 = new Font(UiTheme.FontFamily, 9.5F, FontStyle.Bold);
            btnVerHorario.ForeColor            = UiTheme.TextInactive;
            btnVerHorario.HoverState.FillColor = UiTheme.GhostWhite;
            btnVerHorario.HoverState.ForeColor = UiTheme.TextPrimary;
            btnVerHorario.Cursor               = Cursors.Hand;
            btnVerHorario.Location             = new Point(900, 20);
            btnVerHorario.Size                 = new Size(158, 40);
            btnVerHorario.Text                 = "Ver horario";

            // ── pnlFiltros ───────────────────────────────────────────
            pnlFiltros.BackColor = UiTheme.GhostWhite;
            pnlFiltros.Dock      = DockStyle.Top;
            pnlFiltros.Height    = 62;
            pnlFiltros.Padding   = new Padding(32, 0, 32, 0);
            pnlFiltros.Controls.Add(pnlEstado);
            pnlFiltros.Controls.Add(txtBuscar);

            // txtBuscar
            txtBuscar.BackColor       = Color.White;
            txtBuscar.BorderRadius    = 20;
            txtBuscar.Location        = new Point(32, 11);
            txtBuscar.Size            = new Size(280, 40);
            txtBuscar.PlaceholderText = "Buscar profesional...";
            txtBuscar.Font            = new Font("Segoe UI", 10F);

            // pnlEstado (pill — Activos / Inactivos)
            pnlEstado.Anchor       = AnchorStyles.Top | AnchorStyles.Right;
            pnlEstado.BackColor    = Color.Transparent;
            pnlEstado.BorderRadius = 20;
            pnlEstado.FillColor    = UiTheme.PillBackground;
            pnlEstado.Location     = new Point(946, 11);
            pnlEstado.Size         = new Size(288, 40);
            pnlEstado.Controls.Add(btnActivos);
            pnlEstado.Controls.Add(btnInactivos);

            // ── pnlContenido ─────────────────────────────────────────
            pnlContenido.BackColor = UiTheme.GhostWhite;
            pnlContenido.Dock      = DockStyle.Fill;
            pnlContenido.Padding   = new Padding(32, 12, 32, 32);
            pnlContenido.Controls.Add(dgvProfesionales);

            // dgvProfesionales
            dgvProfesionales.Dock             = DockStyle.Fill;
            dgvProfesionales.BackgroundColor  = UiTheme.GhostWhite;
            dgvProfesionales.BorderStyle      = BorderStyle.None;
            dgvProfesionales.RowTemplate.Height = 62;
            dgvProfesionales.SelectionMode    = DataGridViewSelectionMode.FullRowSelect;

            // ── frmProfesionales ─────────────────────────────────────
            ClientSize      = new Size(1280, 720);
            Controls.Add(pnlPrincipal);
            FormBorderStyle = FormBorderStyle.None;
            Name            = "frmProfesionales";

            pnlPrincipal.ResumeLayout(false);
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlFiltros.ResumeLayout(false);
            pnlEstado.ResumeLayout(false);
            pnlContenido.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProfesionales).EndInit();
            ResumeLayout(false);
        }

        /// <summary>Botón radio del pill Activos/Inactivos (mismo patrón que frmServicios, frmProductos, etc.).</summary>
        private static Guna.UI2.WinForms.Guna2Button ConfigurarPillButton(string text, Point location, bool isChecked = false)
        {
            var b = new Guna.UI2.WinForms.Guna2Button
            {
                BorderRadius = 14,
                ButtonMode   = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton,
                FillColor    = Color.Transparent,
                ForeColor    = UiTheme.TextInactive,
                Font         = new Font(UiTheme.FontFamily, 9F, FontStyle.Bold),
                Location     = location,
                Size         = new Size(140, 34),
                Text         = text,
                Cursor       = Cursors.Hand,
                Checked      = isChecked
            };
            b.CheckedState.FillColor   = Color.White;
            b.CheckedState.ForeColor   = UiTheme.Strawberry;
            b.HoverState.FillColor     = UiTheme.AccentPurpleLight;
            b.HoverState.ForeColor     = UiTheme.Strawberry;
            return b;
        }

        #endregion

        private Panel                                pnlPrincipal;
        private Panel                                pnlTop;
        private Label                                lblTitulo;
        private Guna.UI2.WinForms.Guna2Button       btnVerHorario;
        private Guna.UI2.WinForms.Guna2Button       btnNuevo;
        private Panel                                pnlFiltros;
        private Guna.UI2.WinForms.Guna2TextBox      txtBuscar;
        private Guna.UI2.WinForms.Guna2Panel        pnlEstado;
        private Guna.UI2.WinForms.Guna2Button       btnActivos;
        private Guna.UI2.WinForms.Guna2Button       btnInactivos;
        private Panel                                pnlContenido;
        private Guna.UI2.WinForms.Guna2DataGridView dgvProfesionales;
    }
}
