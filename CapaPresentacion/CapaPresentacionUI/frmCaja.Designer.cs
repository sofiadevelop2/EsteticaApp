using System.Drawing;
using System.Windows.Forms;
using CapaPresentacionUI.Common;

namespace CapaPresentacionUI
{
    partial class frmCaja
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
            pnlTop          = new Panel();
            lblTitulo       = new Label();
            lblSubtitulo    = new Label();
            tblStats        = new TableLayoutPanel();
            pnlCellEstado   = new Panel();
            lblCapEstado    = new Label();
            lblEstadoVal    = new Label();
            pnlCellInicio   = new Panel();
            lblCapInicio    = new Label();
            lblInicioVal    = new Label();
            pnlCellVentas   = new Panel();
            lblCapVentas    = new Label();
            lblVentasVal    = new Label();
            pnlCellEnCaja   = new Panel();
            lblCapEnCaja    = new Label();
            lblEnCajaVal    = new Label();
            pnlStatsDivider = new Panel();
            pnlBottom       = new Panel();
            pnlBtnLeft      = new FlowLayoutPanel();
            pnlBtnRight     = new FlowLayoutPanel();
            btnAbrirCaja    = new Guna.UI2.WinForms.Guna2Button();
            btnIngreso      = new Guna.UI2.WinForms.Guna2Button();
            btnEgreso       = new Guna.UI2.WinForms.Guna2Button();
            btnCerrarCaja   = new Guna.UI2.WinForms.Guna2Button();
            pnlBody         = new Panel();
            pnlMovimientos  = new Panel();
            pnlFormulario   = new Panel();
            lblMovimientos  = new Label();
            dgvMovimientos  = new Guna.UI2.WinForms.Guna2DataGridView();

            pnlTop.SuspendLayout();
            tblStats.SuspendLayout();
            pnlCellEstado.SuspendLayout();
            pnlCellInicio.SuspendLayout();
            pnlCellVentas.SuspendLayout();
            pnlCellEnCaja.SuspendLayout();
            pnlBottom.SuspendLayout();
            pnlBtnLeft.SuspendLayout();
            pnlBtnRight.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlMovimientos.SuspendLayout();
            pnlFormulario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMovimientos).BeginInit();
            SuspendLayout();

            // ── pnlTop (title bar: título 18F + subtítulo) ───────────────────
            pnlTop.BackColor = Color.White;
            pnlTop.Dock      = DockStyle.Top;
            pnlTop.Height    = 76;
            pnlTop.Controls.Add(lblSubtitulo);
            pnlTop.Controls.Add(lblTitulo);
            pnlTop.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = UiTheme.BorderLight });

            // Título custom 18F (no es Title estándar 17F — es del header de página)
            lblTitulo.Text      = "Control de Caja";
            lblTitulo.Font      = new Font(UiTheme.FontFamily, 18F, FontStyle.Bold);
            lblTitulo.ForeColor = UiTheme.TextPrimary;
            lblTitulo.AutoSize  = true;
            lblTitulo.Location  = new Point(28, 12);

            lblSubtitulo.Text      = "Sin sesión activa";
            lblSubtitulo.Font      = new Font(UiTheme.FontFamily, 9.5F);
            lblSubtitulo.ForeColor = UiTheme.TextSecondary;
            lblSubtitulo.AutoSize  = true;
            lblSubtitulo.Location  = new Point(30, 46);

            // ── tblStats (grid 4 cols con celdas Estado/Inicio/Ventas/EnCaja) ──
            tblStats.BackColor       = Color.White;
            tblStats.Dock            = DockStyle.Top;
            tblStats.Height          = 96;
            tblStats.ColumnCount     = 4;
            tblStats.RowCount        = 1;
            tblStats.CellBorderStyle = TableLayoutPanelCellBorderStyle.None;
            tblStats.Padding         = new Padding(20, 0, 20, 0);
            tblStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblStats.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblStats.Controls.Add(pnlCellEstado, 0, 0);
            tblStats.Controls.Add(pnlCellInicio, 1, 0);
            tblStats.Controls.Add(pnlCellVentas, 2, 0);
            tblStats.Controls.Add(pnlCellEnCaja, 3, 0);

            ConfigurarStatCell(pnlCellEstado, lblCapEstado, lblEstadoVal, "ESTADO", "CERRADO",
                               colorValor: Color.FromArgb(156, 163, 175), conDivisor: true);
            ConfigurarStatCell(pnlCellInicio, lblCapInicio, lblInicioVal, "INICIO", "—",
                               colorValor: UiTheme.TextPrimary, conDivisor: true);
            ConfigurarStatCell(pnlCellVentas, lblCapVentas, lblVentasVal, "VENTAS", "—",
                               colorValor: Color.FromArgb(21, 128, 61), conDivisor: true);
            ConfigurarStatCell(pnlCellEnCaja, lblCapEnCaja, lblEnCajaVal, "EN CAJA", "—",
                               colorValor: UiTheme.TextPrimary, conDivisor: false);

            // ── pnlBottom (action buttons) ───────────────────────────────────
            pnlBottom.BackColor = Color.White;
            pnlBottom.Dock      = DockStyle.Bottom;
            pnlBottom.Height    = 68;
            pnlBottom.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 1, BackColor = UiTheme.BorderLight });
            pnlBottom.Controls.Add(pnlBtnRight);
            pnlBottom.Controls.Add(pnlBtnLeft);

            // Grupo izquierdo: Abrir Caja (success verde)
            pnlBtnLeft.BackColor     = Color.Transparent;
            pnlBtnLeft.Dock          = DockStyle.Left;
            pnlBtnLeft.Width         = 200;
            pnlBtnLeft.FlowDirection = FlowDirection.LeftToRight;
            pnlBtnLeft.Padding       = new Padding(24, 12, 0, 12);
            pnlBtnLeft.WrapContents  = false;
            pnlBtnLeft.Controls.Add(btnAbrirCaja);

            btnAbrirCaja.BorderRadius             = 10;
            btnAbrirCaja.Font                     = new Font(UiTheme.FontFamily, 9.5F, FontStyle.Bold);
            btnAbrirCaja.Size                     = new Size(160, 44);
            btnAbrirCaja.Margin                   = new Padding(0);
            btnAbrirCaja.Text                     = "Abrir Caja";
            btnAbrirCaja.Cursor                   = Cursors.Hand;
            btnAbrirCaja.ShadowDecoration.Enabled = true;
            btnAbrirCaja.ShadowDecoration.Depth   = 3;
            UiButtonStyles.Apply(btnAbrirCaja, UiButtonKind.Success);

            // Grupo derecho: Cerrar Caja (danger outline rojo)
            pnlBtnRight.BackColor     = Color.Transparent;
            pnlBtnRight.Dock          = DockStyle.Right;
            pnlBtnRight.Width         = 240;
            pnlBtnRight.FlowDirection = FlowDirection.LeftToRight;
            pnlBtnRight.Padding       = new Padding(0, 12, 24, 12);
            pnlBtnRight.WrapContents  = false;
            pnlBtnRight.Controls.Add(btnCerrarCaja);

            btnCerrarCaja.BorderRadius             = 10;
            btnCerrarCaja.Font                     = new Font(UiTheme.FontFamily, 9.5F, FontStyle.Bold);
            btnCerrarCaja.Size                     = new Size(196, 44);
            btnCerrarCaja.Margin                   = new Padding(0);
            btnCerrarCaja.Text                     = "Cerrar Caja";
            btnCerrarCaja.Cursor                   = Cursors.Hand;
            btnCerrarCaja.ShadowDecoration.Enabled = true;
            btnCerrarCaja.ShadowDecoration.Depth   = 3;
            UiButtonStyles.Apply(btnCerrarCaja, UiButtonKind.DangerOutline);

            // ── pnlStatsDivider (separador 1px entre stats y body) ──────────
            pnlStatsDivider.BackColor = UiTheme.BorderLight;
            pnlStatsDivider.Dock      = DockStyle.Top;
            pnlStatsDivider.Height    = 1;

            // ── pnlBody (split: movimientos a la izquierda, form a la derecha) ──
            pnlBody.BackColor = UiTheme.PageBackground;
            pnlBody.Dock      = DockStyle.Fill;
            pnlBody.Controls.Add(pnlMovimientos);
            pnlBody.Controls.Add(pnlFormulario);

            // pnlMovimientos (Fill — ~70% con DGV)
            pnlMovimientos.BackColor = UiTheme.PageBackground;
            pnlMovimientos.Dock      = DockStyle.Fill;
            pnlMovimientos.Padding   = new Padding(24, 16, 8, 16);
            pnlMovimientos.Controls.Add(dgvMovimientos);
            pnlMovimientos.Controls.Add(lblMovimientos);

            lblMovimientos.Text      = "Movimientos de Hoy";
            lblMovimientos.Font      = new Font(UiTheme.FontFamily, 12F, FontStyle.Bold);
            lblMovimientos.ForeColor = UiTheme.TextPrimary;
            lblMovimientos.Dock      = DockStyle.Top;
            lblMovimientos.Height    = 40;
            lblMovimientos.TextAlign = ContentAlignment.MiddleLeft;

            dgvMovimientos.AllowUserToAddRows    = false;
            dgvMovimientos.AllowUserToDeleteRows = false;
            dgvMovimientos.RowHeadersVisible     = false;
            dgvMovimientos.ReadOnly              = true;
            dgvMovimientos.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
            dgvMovimientos.Dock                  = DockStyle.Fill;
            dgvMovimientos.RowTemplate.Height    = 50;

            // pnlFormulario (Right — ~25% con formulario inline)
            pnlFormulario.BackColor   = UiTheme.PageBackground;
            pnlFormulario.Dock        = DockStyle.Right;
            pnlFormulario.Width       = 330;
            pnlFormulario.Padding     = new Padding(0, 16, 0, 0);
            pnlFormulario.BorderStyle = BorderStyle.None;

            // ── Form ──────────────────────────────────────────────────────────
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode       = AutoScaleMode.Font;
            BackColor           = UiTheme.PageBackground;
            ClientSize          = new Size(1320, 800);
            // Orden: primero añadido = procesa último (menor prioridad de docking)
            Controls.Add(pnlBody);
            Controls.Add(pnlBottom);
            Controls.Add(pnlStatsDivider);
            Controls.Add(tblStats);
            Controls.Add(pnlTop);
            Font            = new Font(UiTheme.FontFamily, 9.5F);
            FormBorderStyle = FormBorderStyle.None;
            Name            = "frmCaja";
            Text            = "Control de Caja";

            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            tblStats.ResumeLayout(false);
            pnlCellEstado.ResumeLayout(false);
            pnlCellEstado.PerformLayout();
            pnlCellInicio.ResumeLayout(false);
            pnlCellInicio.PerformLayout();
            pnlCellVentas.ResumeLayout(false);
            pnlCellVentas.PerformLayout();
            pnlCellEnCaja.ResumeLayout(false);
            pnlCellEnCaja.PerformLayout();
            pnlBottom.ResumeLayout(false);
            pnlBtnLeft.ResumeLayout(false);
            pnlBtnRight.ResumeLayout(false);
            pnlMovimientos.ResumeLayout(false);
            pnlFormulario.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMovimientos).EndInit();
            ResumeLayout(false);
        }

        /// <summary>
        /// Configura una celda de la grilla de stats (caption uppercase 8F + valor 16F).
        /// Las 4 stats del header (Estado, Inicio, Ventas, EnCaja) comparten el mismo patrón visual.
        /// </summary>
        private static void ConfigurarStatCell(Panel cell, Label caption, Label valor,
                                                string textoCaption, string textoValor,
                                                Color colorValor, bool conDivisor)
        {
            cell.BackColor = Color.Transparent;
            cell.Dock      = DockStyle.Fill;
            cell.Margin    = new Padding(0);
            if (conDivisor)
                cell.Controls.Add(new Panel { Dock = DockStyle.Right, Width = 1, BackColor = UiTheme.BorderLight });
            cell.Controls.Add(valor);
            cell.Controls.Add(caption);

            caption.Text      = textoCaption;
            caption.Font      = new Font(UiTheme.FontFamily, 8F, FontStyle.Bold);
            caption.ForeColor = Color.FromArgb(107, 114, 128);
            caption.AutoSize  = true;
            caption.Location  = new Point(20, 18);

            valor.Text      = textoValor;
            valor.Font      = new Font(UiTheme.FontFamily, 16F, FontStyle.Bold);
            valor.ForeColor = colorValor;
            valor.AutoSize  = true;
            valor.Location  = new Point(18, 38);
        }

        #endregion

        private Panel                                pnlTop;
        private Label                                lblTitulo;
        private Label                                lblSubtitulo;
        private TableLayoutPanel                     tblStats;
        private Panel                                pnlCellEstado;
        private Label                                lblCapEstado;
        private Label                                lblEstadoVal;
        private Panel                                pnlCellInicio;
        private Label                                lblCapInicio;
        private Label                                lblInicioVal;
        private Panel                                pnlCellVentas;
        private Label                                lblCapVentas;
        private Label                                lblVentasVal;
        private Panel                                pnlCellEnCaja;
        private Label                                lblCapEnCaja;
        private Label                                lblEnCajaVal;
        private Panel                                pnlStatsDivider;
        private Panel                                pnlBottom;
        private FlowLayoutPanel                      pnlBtnLeft;
        private FlowLayoutPanel                      pnlBtnRight;
        private Guna.UI2.WinForms.Guna2Button        btnAbrirCaja;
        private Guna.UI2.WinForms.Guna2Button        btnIngreso;
        private Guna.UI2.WinForms.Guna2Button        btnEgreso;
        private Guna.UI2.WinForms.Guna2Button        btnCerrarCaja;
        private Panel                                pnlBody;
        private Panel                                pnlMovimientos;
        private Panel                                pnlFormulario;
        private Label                                lblMovimientos;
        private Guna.UI2.WinForms.Guna2DataGridView  dgvMovimientos;
    }
}
