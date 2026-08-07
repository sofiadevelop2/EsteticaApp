using CapaPresentacionUI.Common;

namespace CapaPresentacionUI
{
    partial class frmVentasFacturadas
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlPrincipal     = new System.Windows.Forms.Panel();
            panelHeader      = new System.Windows.Forms.Panel();
            lblTitulo        = new System.Windows.Forms.Label();
            lblFechaHeader   = new System.Windows.Forms.Label();
            pnlCards         = new System.Windows.Forms.Panel();
            flpCards         = new System.Windows.Forms.FlowLayoutPanel();
            panelFiltros     = new System.Windows.Forms.Panel();
            lblDesde         = new System.Windows.Forms.Label();
            lblHasta         = new System.Windows.Forms.Label();
            dtpDesde         = new Guna.UI2.WinForms.Guna2DateTimePicker();
            dtpHasta         = new Guna.UI2.WinForms.Guna2DateTimePicker();
            lblTipoVenta     = new System.Windows.Forms.Label();
            cboTipoVenta     = new Guna.UI2.WinForms.Guna2ComboBox();
            lblBusqueda      = new System.Windows.Forms.Label();
            txtBusqueda      = new Guna.UI2.WinForms.Guna2TextBox();
            btnBuscar        = new Guna.UI2.WinForms.Guna2Button();
            lblTotalPeriodo  = new System.Windows.Forms.Label();
            btnAbonarModern  = new Guna.UI2.WinForms.Guna2Button();
            btnAnular        = ButtonFactory.DestructiveChip("Anular", new System.Drawing.Size(100, 34));
            btnTabTodas      = ButtonFactory.ChipNeutral("Todas", radioMode: true);
            btnTabCobradas   = ButtonFactory.ChipSuccess("Cobradas", radioMode: true);
            btnTabPendientes = ButtonFactory.ChipWarning("Pendientes", radioMode: true);
            panelTabla       = new System.Windows.Forms.Panel();
            dgvVentas        = new Guna.UI2.WinForms.Guna2DataGridView();
            lblEstadoVacio   = new System.Windows.Forms.Label();

            pnlPrincipal.SuspendLayout();
            panelHeader.SuspendLayout();
            pnlCards.SuspendLayout();
            panelFiltros.SuspendLayout();
            panelTabla.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVentas).BeginInit();
            SuspendLayout();

            // ── pnlPrincipal ────────────────────────────────────────────────
            pnlPrincipal.BackColor = UiTheme.PageBackground;
            pnlPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlPrincipal.Controls.Add(panelTabla);
            pnlPrincipal.Controls.Add(panelFiltros);
            pnlPrincipal.Controls.Add(panelHeader);

            // ── panelHeader (title + stats inline a la derecha) ─────────────
            panelHeader.BackColor = UiTheme.PageBackground;
            panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            panelHeader.Height = 44;
            panelHeader.Controls.Add(flpCards);
            panelHeader.Controls.Add(lblTitulo);

            // lblTitulo
            lblTitulo.Text = "Historial de Ventas";
            lblTitulo.Font = new System.Drawing.Font(UiTheme.FontFamily, 22F, System.Drawing.FontStyle.Bold);
            lblTitulo.ForeColor = UiTheme.TextPrimary;
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new System.Drawing.Point(32, 8);

            // flpCards — stats a la derecha del título (Anchor=Right, no Dock)
            flpCards.Anchor        = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            flpCards.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            flpCards.WrapContents  = false;
            flpCards.Size          = new System.Drawing.Size(680, 52);
            flpCards.Location      = new System.Drawing.Point(500, 8);
            flpCards.BackColor     = System.Drawing.Color.Transparent;

            // ── pnlCards (oculto — stats ahora en panelHeader) ──────────────
            pnlCards.BackColor = UiTheme.PageBackground;
            pnlCards.Dock = System.Windows.Forms.DockStyle.Top;
            pnlCards.Height = 0;
            pnlCards.Visible = false;

            // ── panelFiltros ─────────────────────────────────────────────────
            // Row 1 (Y=4): Desde [dtp]  Hasta [dtp]  Buscar [txt] [btnBuscar]  ... [stats right]
            // Row 2 (Y=90): chips Todas / Cobradas / Pendientes / Anular
            // Tamaños gigantes consistentemente matcheados (alto 40, ancho adaptado).
            panelFiltros.BackColor = UiTheme.PageBackground;
            panelFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            panelFiltros.Height = 140;

            // Desde inline (label a la izq del dtp)
            lblDesde.Text = "Desde";
            lblDesde.Font = new System.Drawing.Font(UiTheme.FontFamily, 9F, System.Drawing.FontStyle.Bold);
            lblDesde.ForeColor = UiTheme.TextSecondary;
            lblDesde.AutoSize = true;
            lblDesde.Location = new System.Drawing.Point(32, 4);

            dtpDesde.BorderRadius    = 8;
            dtpDesde.BorderColor     = UiTheme.BorderLight;
            dtpDesde.BorderThickness = 1;
            dtpDesde.FillColor       = System.Drawing.Color.White;
            dtpDesde.Font            = new System.Drawing.Font(UiTheme.FontFamily, 9.5F);
            dtpDesde.ForeColor       = UiTheme.TextPrimary;
            dtpDesde.Format          = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpDesde.Location        = new System.Drawing.Point(32, 32);
            dtpDesde.Size            = new System.Drawing.Size(140, 40);

            // Hasta inline
            lblHasta.Text = "Hasta";
            lblHasta.Font = new System.Drawing.Font(UiTheme.FontFamily, 9F, System.Drawing.FontStyle.Bold);
            lblHasta.ForeColor = UiTheme.TextSecondary;
            lblHasta.AutoSize = true;
            lblHasta.Location = new System.Drawing.Point(192, 4);

            dtpHasta.BorderRadius    = 8;
            dtpHasta.BorderColor     = UiTheme.BorderLight;
            dtpHasta.BorderThickness = 1;
            dtpHasta.FillColor       = System.Drawing.Color.White;
            dtpHasta.Font            = new System.Drawing.Font(UiTheme.FontFamily, 9.5F);
            dtpHasta.ForeColor       = UiTheme.TextPrimary;
            dtpHasta.Format          = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpHasta.Location        = new System.Drawing.Point(192, 32);
            dtpHasta.Size            = new System.Drawing.Size(140, 40);

            // Buscar inline (label + textbox + btnBuscar)
            lblBusqueda.Text = "Buscar";
            lblBusqueda.Font = new System.Drawing.Font(UiTheme.FontFamily, 9F, System.Drawing.FontStyle.Bold);
            lblBusqueda.ForeColor = UiTheme.TextSecondary;
            lblBusqueda.AutoSize = true;
            lblBusqueda.Location = new System.Drawing.Point(360, 4);

            txtBusqueda.BorderRadius             = 8;
            txtBusqueda.BorderColor              = UiTheme.BorderLight;
            txtBusqueda.BorderThickness          = 1;
            txtBusqueda.DefaultText              = "";
            txtBusqueda.FillColor                = UiTheme.InputFill;
            txtBusqueda.FocusedState.BorderColor = UiTheme.FocusBorder;
            txtBusqueda.Font                     = new System.Drawing.Font(UiTheme.FontFamily, 9.5F);
            txtBusqueda.ForeColor                = UiTheme.TextPrimary;
            txtBusqueda.PlaceholderText          = "Cliente, N° venta...";
            txtBusqueda.Location                 = new System.Drawing.Point(360, 32);
            txtBusqueda.Size                     = new System.Drawing.Size(240, 40);

            btnBuscar.BorderRadius = 10;
            btnBuscar.FillColor    = UiTheme.ButtonPrimary;
            btnBuscar.Font         = new System.Drawing.Font(UiTheme.FontFamily, 10F, System.Drawing.FontStyle.Bold);
            btnBuscar.ForeColor    = UiTheme.ButtonPrimaryText;
            btnBuscar.Location     = new System.Drawing.Point(616, 32);
            btnBuscar.Size         = new System.Drawing.Size(110, 40);
            btnBuscar.Text         = "Buscar";
            btnBuscar.Cursor       = System.Windows.Forms.Cursors.Hand;
            btnBuscar.Click       += btnBuscar_Click;

            // lblTotalPeriodo — pegado a la derecha (anchored)
            lblTotalPeriodo.Anchor    = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            lblTotalPeriodo.AutoSize  = false;
            lblTotalPeriodo.Font      = new System.Drawing.Font(UiTheme.FontFamily, 9F);
            lblTotalPeriodo.ForeColor = UiTheme.TextSecondary;
            lblTotalPeriodo.Location  = new System.Drawing.Point(760, 36);
            lblTotalPeriodo.Size      = new System.Drawing.Size(300, 24);
            lblTotalPeriodo.Text      = "";
            lblTotalPeriodo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            lblFechaHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            lblFechaHeader.AutoSize = false;
            lblFechaHeader.Font = new System.Drawing.Font(UiTheme.FontFamily, 8.5F, System.Drawing.FontStyle.Bold);
            lblFechaHeader.ForeColor = UiTheme.TextSecondary;
            lblFechaHeader.Location = new System.Drawing.Point(760, 90);
            lblFechaHeader.Size = new System.Drawing.Size(300, 18);
            lblFechaHeader.Text = "";
            lblFechaHeader.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // Row 2 — chips alineados, tamaños matchean Mov de Stock (36 alto)
            btnTabTodas.Location                    = new System.Drawing.Point(32, 90);
            btnTabTodas.Size                        = new System.Drawing.Size(76, 36);
            btnTabTodas.Checked                     = true;

            btnTabCobradas.Location                 = new System.Drawing.Point(116, 90);
            btnTabCobradas.Size                     = new System.Drawing.Size(100, 36);

            btnTabPendientes.Location               = new System.Drawing.Point(224, 90);
            btnTabPendientes.Size                   = new System.Drawing.Size(112, 36);

            // btnAnular — destructiva, sin toggle (red border + red text)
            btnAnular.Location                  = new System.Drawing.Point(352, 90);
            btnAnular.Size                      = new System.Drawing.Size(100, 36);
            btnAnular.Visible                   = true;

            // Hidden controls requeridos por el código .cs
            lblTipoVenta.Visible = false;
            cboTipoVenta.Visible = false;
            cboTipoVenta.Items.AddRange(new object[] { "Todos", "Productos", "Servicios", "Pendientes" });
            btnAbonarModern.Visible = false;

            panelFiltros.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblDesde, dtpDesde, lblHasta, dtpHasta,
                lblBusqueda, txtBusqueda, btnBuscar, lblTotalPeriodo,
                lblFechaHeader,
                btnTabTodas, btnTabCobradas, btnTabPendientes,
                lblTipoVenta, cboTipoVenta, btnAbonarModern, btnAnular
            });

            // ── panelTabla ──────────────────────────────────────────────────
            panelTabla.BackColor = UiTheme.PageBackground;
            panelTabla.Dock      = System.Windows.Forms.DockStyle.Fill;
            panelTabla.Padding   = new System.Windows.Forms.Padding(24, 8, 24, 20);
            panelTabla.Controls.Add(dgvVentas);
            panelTabla.Controls.Add(lblEstadoVacio);

            // ── dgvVentas ───────────────────────────────────────────────────
            DataGridViewStyler.ApplyModernStyle(dgvVentas);

            dgvVentas.AllowUserToAddRows    = false;
            dgvVentas.AllowUserToDeleteRows = false;
            dgvVentas.AutoGenerateColumns   = false;
            dgvVentas.Dock                  = System.Windows.Forms.DockStyle.Fill;
            dgvVentas.RowHeadersVisible     = false;
            dgvVentas.ReadOnly              = true;
            dgvVentas.SelectionMode         = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvVentas.MultiSelect           = false;
            dgvVentas.RowTemplate.Height    = 52;
            dgvVentas.CellContentClick     += dgvVentas_CellContentClick_1;
            dgvVentas.AlternatingRowsDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle
            {
                BackColor = System.Drawing.Color.White,
                Font = new System.Drawing.Font("Segoe UI", 9F)
            };

            // ── lblEstadoVacio ───────────────────────────────────────────────
            lblEstadoVacio.Text = "No se encontraron resultados...";
            lblEstadoVacio.Font = new System.Drawing.Font("Segoe UI", 12F);
            lblEstadoVacio.ForeColor = System.Drawing.Color.Gray;
            lblEstadoVacio.Dock = System.Windows.Forms.DockStyle.Fill;
            lblEstadoVacio.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lblEstadoVacio.Visible = false;

            // ── Form ─────────────────────────────────────────────────────────
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            BackColor           = UiTheme.PageBackground;
            ClientSize          = new System.Drawing.Size(1200, 800);
            Controls.Add(pnlPrincipal);
            Font                = new System.Drawing.Font(UiTheme.FontFamily, 9F);
            FormBorderStyle     = System.Windows.Forms.FormBorderStyle.None;
            Name                = "frmVentasFacturadas";
            Text                = "Historial de Ventas";

            pnlPrincipal.ResumeLayout(false);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            pnlCards.ResumeLayout(false);
            panelFiltros.ResumeLayout(false);
            panelFiltros.PerformLayout();
            panelTabla.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvVentas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel              pnlPrincipal;
        private System.Windows.Forms.Panel              panelHeader;
        private System.Windows.Forms.Label              lblTitulo;
        private System.Windows.Forms.Label              lblFechaHeader;
        private System.Windows.Forms.Panel              pnlCards;
        private System.Windows.Forms.FlowLayoutPanel    flpCards;
        private System.Windows.Forms.Panel              panelFiltros;
        private System.Windows.Forms.Label              lblDesde;
        private System.Windows.Forms.Label              lblHasta;
        private Guna.UI2.WinForms.Guna2DateTimePicker   dtpDesde;
        private Guna.UI2.WinForms.Guna2DateTimePicker   dtpHasta;
        private System.Windows.Forms.Label              lblTipoVenta;
        private Guna.UI2.WinForms.Guna2ComboBox         cboTipoVenta;
        private System.Windows.Forms.Label              lblBusqueda;
        private Guna.UI2.WinForms.Guna2TextBox          txtBusqueda;
        private Guna.UI2.WinForms.Guna2Button           btnBuscar;
        private System.Windows.Forms.Label              lblTotalPeriodo;
        private Guna.UI2.WinForms.Guna2Button           btnAbonarModern;
        private Guna.UI2.WinForms.Guna2Button           btnAnular;
        private Guna.UI2.WinForms.Guna2Button           btnTabTodas;
        private Guna.UI2.WinForms.Guna2Button           btnTabCobradas;
        private Guna.UI2.WinForms.Guna2Button           btnTabPendientes;
        private System.Windows.Forms.Panel              panelTabla;
        private Guna.UI2.WinForms.Guna2DataGridView     dgvVentas;
        private System.Windows.Forms.Label              lblEstadoVacio;
    }
}
