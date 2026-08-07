namespace CapaPresentacionUI
{
    partial class frmHistorialCaja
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
            var ghostWhite = System.Drawing.Color.FromArgb(255, 253, 249);
            var aliceBlue  = System.Drawing.Color.FromArgb(228, 225, 218);
            var darkText   = System.Drawing.Color.FromArgb(38, 49, 63);
            var white      = System.Drawing.Color.White;

            pnlPrincipal         = new System.Windows.Forms.Panel();
            panelHeader          = new System.Windows.Forms.Panel();
            lblTituloPage        = new System.Windows.Forms.Label();
            panelFiltros         = new System.Windows.Forms.Panel();
            lblDesde             = new System.Windows.Forms.Label();
            dtpDesde             = new Guna.UI2.WinForms.Guna2DateTimePicker();
            lblHasta             = new System.Windows.Forms.Label();
            dtpHasta             = new Guna.UI2.WinForms.Guna2DateTimePicker();
            lblUsuario           = new System.Windows.Forms.Label();
            cboUsuarios          = new Guna.UI2.WinForms.Guna2ComboBox();
            lblBusqueda          = new System.Windows.Forms.Label();
            txtBusqueda          = new Guna.UI2.WinForms.Guna2TextBox();
            btnBuscar            = new Guna.UI2.WinForms.Guna2Button();
            lblDiferenciaTotal   = new System.Windows.Forms.Label();
            pnlDetalleContainer  = new System.Windows.Forms.Panel();
            lblDetalleHeader     = new System.Windows.Forms.Label();
            dgvDetalle           = new Guna.UI2.WinForms.Guna2DataGridView();
            panelTabla           = new System.Windows.Forms.Panel();
            dgvSesiones          = new Guna.UI2.WinForms.Guna2DataGridView();
            lblEstadoVacio       = new System.Windows.Forms.Label();

            pnlPrincipal.SuspendLayout();
            panelHeader.SuspendLayout();
            panelFiltros.SuspendLayout();
            pnlDetalleContainer.SuspendLayout();
            panelTabla.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSesiones).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).BeginInit();
            SuspendLayout();

            // pnlPrincipal — order: Fill first, then Bottom, then Top (last = topmost)
            pnlPrincipal.BackColor = ghostWhite;
            pnlPrincipal.Controls.Add(panelTabla);
            pnlPrincipal.Controls.Add(pnlDetalleContainer);
            pnlPrincipal.Controls.Add(panelFiltros);
            pnlPrincipal.Controls.Add(panelHeader);
            pnlPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlPrincipal.Size = new System.Drawing.Size(1200, 800);
            pnlPrincipal.Name = "pnlPrincipal";

            // panelHeader
            panelHeader.BackColor = ghostWhite;
            panelHeader.Controls.Add(lblTituloPage);
            panelHeader.Dock   = System.Windows.Forms.DockStyle.Top;
            panelHeader.Height = 58;
            panelHeader.Name   = "panelHeader";

            // lblTituloPage
            lblTituloPage.AutoSize  = true;
            lblTituloPage.Font      = new System.Drawing.Font(UiTheme.FontFamily, 22F, System.Drawing.FontStyle.Bold);
            lblTituloPage.ForeColor = darkText;
            lblTituloPage.Location  = new System.Drawing.Point(30, 10);
            lblTituloPage.Text      = "Historial de Caja";
            lblTituloPage.Name      = "lblTituloPage";

            // panelFiltros
            panelFiltros.BackColor = ghostWhite;
            panelFiltros.Controls.Add(lblDesde);
            panelFiltros.Controls.Add(dtpDesde);
            panelFiltros.Controls.Add(lblHasta);
            panelFiltros.Controls.Add(dtpHasta);
            panelFiltros.Controls.Add(lblUsuario);
            panelFiltros.Controls.Add(cboUsuarios);
            panelFiltros.Controls.Add(lblBusqueda);
            panelFiltros.Controls.Add(txtBusqueda);
            panelFiltros.Controls.Add(btnBuscar);
            panelFiltros.Controls.Add(lblDiferenciaTotal);
            panelFiltros.Dock   = System.Windows.Forms.DockStyle.Top;
            panelFiltros.Height = 110;
            panelFiltros.Name   = "panelFiltros";

            // lblDesde
            lblDesde.AutoSize  = true;
            lblDesde.Font      = new System.Drawing.Font(UiTheme.FontFamily, 8.5F, System.Drawing.FontStyle.Bold);
            lblDesde.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            lblDesde.Location  = new System.Drawing.Point(29, 8);
            lblDesde.Text      = "Desde";
            lblDesde.Name      = "lblDesde";

            // dtpDesde
            dtpDesde.BorderRadius    = 10;
            dtpDesde.BorderColor     = aliceBlue;
            dtpDesde.BorderThickness = 1;
            dtpDesde.Checked         = true;
            dtpDesde.FillColor       = white;
            dtpDesde.Font            = new System.Drawing.Font("Segoe UI", 9F);
            dtpDesde.ForeColor       = System.Drawing.Color.FromArgb(55, 65, 81);
            dtpDesde.Format          = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpDesde.Location        = new System.Drawing.Point(29, 28);
            dtpDesde.Size            = new System.Drawing.Size(150, 38);
            dtpDesde.Name            = "dtpDesde";

            // lblHasta
            lblHasta.AutoSize  = true;
            lblHasta.Font      = new System.Drawing.Font(UiTheme.FontFamily, 8.5F, System.Drawing.FontStyle.Bold);
            lblHasta.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            lblHasta.Location  = new System.Drawing.Point(195, 8);
            lblHasta.Text      = "Hasta";
            lblHasta.Name      = "lblHasta";

            // dtpHasta
            dtpHasta.BorderRadius    = 10;
            dtpHasta.BorderColor     = aliceBlue;
            dtpHasta.BorderThickness = 1;
            dtpHasta.Checked         = true;
            dtpHasta.FillColor       = white;
            dtpHasta.Font            = new System.Drawing.Font("Segoe UI", 9F);
            dtpHasta.ForeColor       = System.Drawing.Color.FromArgb(55, 65, 81);
            dtpHasta.Format          = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpHasta.Location        = new System.Drawing.Point(195, 28);
            dtpHasta.Size            = new System.Drawing.Size(150, 38);
            dtpHasta.Name            = "dtpHasta";

            // lblUsuario
            lblUsuario.AutoSize  = true;
            lblUsuario.Font      = new System.Drawing.Font(UiTheme.FontFamily, 8.5F, System.Drawing.FontStyle.Bold);
            lblUsuario.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            lblUsuario.Location  = new System.Drawing.Point(365, 8);
            lblUsuario.Text      = "Usuario";
            lblUsuario.Name      = "lblUsuario";

            // cboUsuarios
            cboUsuarios.BorderRadius             = 10;
            cboUsuarios.BorderColor              = aliceBlue;
            cboUsuarios.BorderThickness          = 1;
            cboUsuarios.DrawMode                 = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            cboUsuarios.DropDownStyle            = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboUsuarios.FillColor                = white;
            cboUsuarios.FocusedColor             = UiTheme.FocusBorder;
            cboUsuarios.FocusedState.BorderColor = UiTheme.FocusBorder;
            cboUsuarios.Font                     = new System.Drawing.Font("Segoe UI", 9F);
            cboUsuarios.ForeColor                = System.Drawing.Color.FromArgb(55, 65, 81);
            cboUsuarios.ItemHeight               = 30;
            cboUsuarios.Location                 = new System.Drawing.Point(365, 28);
            cboUsuarios.Size                     = new System.Drawing.Size(180, 38);
            cboUsuarios.Name                     = "cboUsuarios";

            // lblBusqueda
            lblBusqueda.AutoSize  = true;
            lblBusqueda.Font      = new System.Drawing.Font(UiTheme.FontFamily, 8.5F, System.Drawing.FontStyle.Bold);
            lblBusqueda.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            lblBusqueda.Location  = new System.Drawing.Point(565, 8);
            lblBusqueda.Text      = "Buscar";
            lblBusqueda.Name      = "lblBusqueda";

            // txtBusqueda
            txtBusqueda.BorderRadius             = 10;
            txtBusqueda.BorderColor              = aliceBlue;
            txtBusqueda.BorderThickness          = 1;
            txtBusqueda.DefaultText              = "";
            txtBusqueda.FillColor                = white;
            txtBusqueda.FocusedState.BorderColor = UiTheme.FocusBorder;
            txtBusqueda.Font                     = new System.Drawing.Font("Segoe UI", 9F);
            txtBusqueda.Location                 = new System.Drawing.Point(565, 28);
            txtBusqueda.PlaceholderText          = "Usuario, estado...";
            txtBusqueda.Size                     = new System.Drawing.Size(230, 38);
            txtBusqueda.Name                     = "txtBusqueda";

            // btnBuscar
            btnBuscar.BorderRadius = 10;
            btnBuscar.FillColor    = UiTheme.ButtonPrimary;
            btnBuscar.Font         = new System.Drawing.Font(UiTheme.FontFamily, 9F, System.Drawing.FontStyle.Bold);
            btnBuscar.ForeColor    = white;
            btnBuscar.Location     = new System.Drawing.Point(807, 28);
            btnBuscar.Size         = new System.Drawing.Size(100, 38);
            btnBuscar.Text         = "Buscar";
            btnBuscar.Cursor       = System.Windows.Forms.Cursors.Hand;
            btnBuscar.Name         = "btnBuscar";

            // lblDiferenciaTotal — second row, left-aligned, always visible
            lblDiferenciaTotal.Anchor    = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lblDiferenciaTotal.AutoSize  = true;
            lblDiferenciaTotal.Font      = new System.Drawing.Font(UiTheme.FontFamily, 9F, System.Drawing.FontStyle.Bold);
            lblDiferenciaTotal.ForeColor = darkText;
            lblDiferenciaTotal.Location  = new System.Drawing.Point(29, 76);
            lblDiferenciaTotal.Text      = "Cajas cerradas: 0 | Total Diferencias: $0";
            lblDiferenciaTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblDiferenciaTotal.Name      = "lblDiferenciaTotal";

            // pnlDetalleContainer (Bottom section — movements of selected session)
            pnlDetalleContainer.BackColor = ghostWhite;
            pnlDetalleContainer.Controls.Add(dgvDetalle);
            pnlDetalleContainer.Controls.Add(lblDetalleHeader);
            pnlDetalleContainer.Dock    = System.Windows.Forms.DockStyle.Bottom;
            pnlDetalleContainer.Height  = 230;
            pnlDetalleContainer.Padding = new System.Windows.Forms.Padding(20, 0, 20, 12);
            pnlDetalleContainer.Name    = "pnlDetalleContainer";

            // lblDetalleHeader
            lblDetalleHeader.Dock      = System.Windows.Forms.DockStyle.Top;
            lblDetalleHeader.Font      = new System.Drawing.Font(UiTheme.FontFamily, 8F, System.Drawing.FontStyle.Bold);
            lblDetalleHeader.ForeColor = System.Drawing.Color.FromArgb(150, 158, 170);
            lblDetalleHeader.Padding   = new System.Windows.Forms.Padding(0, 8, 0, 4);
            lblDetalleHeader.Text      = "MOVIMIENTOS DE LA SESIÓN";
            lblDetalleHeader.Height    = 28;
            lblDetalleHeader.Name      = "lblDetalleHeader";

            // dgvDetalle
            dgvDetalle.AllowUserToAddRows        = false;
            dgvDetalle.AllowUserToDeleteRows      = false;
            dgvDetalle.AutoGenerateColumns        = false;
            dgvDetalle.BackgroundColor            = white;
            dgvDetalle.BorderStyle                = System.Windows.Forms.BorderStyle.None;
            dgvDetalle.CellBorderStyle            = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDetalle.GridColor                  = System.Drawing.Color.FromArgb(243, 244, 246);
            dgvDetalle.Dock                       = System.Windows.Forms.DockStyle.Fill;
            dgvDetalle.RowHeadersVisible          = false;
            dgvDetalle.ReadOnly                   = true;
            dgvDetalle.SelectionMode              = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvDetalle.MultiSelect                = false;
            dgvDetalle.EnableHeadersVisualStyles  = false;
            dgvDetalle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDetalle.ColumnHeadersHeight        = 40;
            dgvDetalle.ColumnHeadersDefaultCellStyle.BackColor          = white;
            dgvDetalle.ColumnHeadersDefaultCellStyle.ForeColor          = System.Drawing.Color.FromArgb(75, 85, 99);
            dgvDetalle.ColumnHeadersDefaultCellStyle.SelectionBackColor = white;
            dgvDetalle.ColumnHeadersDefaultCellStyle.Font               = new System.Drawing.Font(UiTheme.FontFamily, 8.5F, System.Drawing.FontStyle.Bold);
            dgvDetalle.DefaultCellStyle.BackColor = white;
            dgvDetalle.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            dgvDetalle.DefaultCellStyle.Font      = new System.Drawing.Font("Segoe UI", 9F);
            dgvDetalle.RowTemplate.Height         = 36;
            dgvDetalle.Name                       = "dgvDetalle";

            // panelTabla (Fill — main sessions grid area)
            panelTabla.BackColor = ghostWhite;
            panelTabla.Controls.Add(dgvSesiones);
            panelTabla.Controls.Add(lblEstadoVacio);
            panelTabla.Dock    = System.Windows.Forms.DockStyle.Fill;
            panelTabla.Padding = new System.Windows.Forms.Padding(20, 12, 20, 4);
            panelTabla.Name    = "panelTabla";

            // dgvSesiones (main sessions grid)
            dgvSesiones.AllowUserToAddRows        = false;
            dgvSesiones.AllowUserToDeleteRows      = false;
            dgvSesiones.AutoGenerateColumns        = false;
            dgvSesiones.BackgroundColor            = white;
            dgvSesiones.BorderStyle                = System.Windows.Forms.BorderStyle.None;
            dgvSesiones.CellBorderStyle            = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvSesiones.GridColor                  = System.Drawing.Color.FromArgb(243, 244, 246);
            dgvSesiones.Dock                       = System.Windows.Forms.DockStyle.Fill;
            dgvSesiones.RowHeadersVisible          = false;
            dgvSesiones.ReadOnly                   = true;
            dgvSesiones.SelectionMode              = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvSesiones.MultiSelect                = false;
            dgvSesiones.EnableHeadersVisualStyles  = false;
            dgvSesiones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvSesiones.ColumnHeadersHeight        = 50;
            dgvSesiones.ColumnHeadersDefaultCellStyle.BackColor          = white;
            dgvSesiones.ColumnHeadersDefaultCellStyle.ForeColor          = System.Drawing.Color.FromArgb(75, 85, 99);
            dgvSesiones.ColumnHeadersDefaultCellStyle.SelectionBackColor = white;
            dgvSesiones.ColumnHeadersDefaultCellStyle.Font               = new System.Drawing.Font(UiTheme.FontFamily, 9F, System.Drawing.FontStyle.Bold);
            dgvSesiones.ColumnHeadersDefaultCellStyle.Alignment          = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dgvSesiones.DefaultCellStyle.BackColor          = white;
            dgvSesiones.DefaultCellStyle.ForeColor          = System.Drawing.Color.FromArgb(55, 65, 81);
            dgvSesiones.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(249, 250, 251);
            dgvSesiones.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            dgvSesiones.DefaultCellStyle.Font               = new System.Drawing.Font("Segoe UI", 9F);
            dgvSesiones.DefaultCellStyle.Alignment          = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dgvSesiones.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(254, 254, 254);
            dgvSesiones.RowTemplate.Height = 52;
            dgvSesiones.Name               = "dgvSesiones";

            // lblEstadoVacio
            lblEstadoVacio.Text = "No hay sesiones en este rango...";
            lblEstadoVacio.Font = new System.Drawing.Font("Segoe UI", 12F);
            lblEstadoVacio.ForeColor = System.Drawing.Color.Gray;
            lblEstadoVacio.Dock = System.Windows.Forms.DockStyle.Fill;
            lblEstadoVacio.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lblEstadoVacio.Visible = false;

            // frmHistorialCaja
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            BackColor           = ghostWhite;
            ClientSize          = new System.Drawing.Size(1200, 800);
            Controls.Add(pnlPrincipal);
            Font                = new System.Drawing.Font("Segoe UI", 9.5F);
            FormBorderStyle     = System.Windows.Forms.FormBorderStyle.None;
            Name                = "frmHistorialCaja";
            Text                = "Historial de Caja";

            pnlPrincipal.ResumeLayout(false);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelFiltros.ResumeLayout(false);
            panelFiltros.PerformLayout();
            pnlDetalleContainer.ResumeLayout(false);
            pnlDetalleContainer.PerformLayout();
            panelTabla.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSesiones).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlPrincipal;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTituloPage;
        private System.Windows.Forms.Panel panelFiltros;
        private System.Windows.Forms.Label lblDesde;
        private System.Windows.Forms.Label lblHasta;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpDesde;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpHasta;
        private System.Windows.Forms.Label lblUsuario;
        private Guna.UI2.WinForms.Guna2ComboBox cboUsuarios;
        private System.Windows.Forms.Label lblBusqueda;
        private Guna.UI2.WinForms.Guna2TextBox txtBusqueda;
        private Guna.UI2.WinForms.Guna2Button btnBuscar;
        private System.Windows.Forms.Label lblDiferenciaTotal;
        private System.Windows.Forms.Panel pnlDetalleContainer;
        private System.Windows.Forms.Label lblDetalleHeader;
        private Guna.UI2.WinForms.Guna2DataGridView dgvDetalle;
        private System.Windows.Forms.Panel panelTabla;
        private Guna.UI2.WinForms.Guna2DataGridView dgvSesiones;
        private System.Windows.Forms.Label lblEstadoVacio;
    }
}
