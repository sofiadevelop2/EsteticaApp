namespace CapaPresentacionUI
{
    partial class frmReportes
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlPrincipal = new System.Windows.Forms.Panel();
            this.pnlGridContainer = new Guna.UI2.WinForms.Guna2Panel();
            this.dgvReportes = new Guna.UI2.WinForms.Guna2DataGridView();
            this.pnlResumen = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTotalPeriodo = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnlFiltros = new Guna.UI2.WinForms.Guna2Panel();
            this.btnExportar = new Guna.UI2.WinForms.Guna2Button();
            this.btnGenerar = new Guna.UI2.WinForms.Guna2Button();
            this.cboTipoReporte = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cboProfesional = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblProfesional = new System.Windows.Forms.Label();
            this.lblTipoReporte = new System.Windows.Forms.Label();
            this.dtpHasta = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.dtpDesde = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.cboFiltroRapido = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblFiltroRapido = new System.Windows.Forms.Label();
            this.lblFiltroFechas = new System.Windows.Forms.Label();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlPrincipal.SuspendLayout();
            this.pnlGridContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReportes)).BeginInit();
            this.pnlResumen.SuspendLayout();
            this.pnlFiltros.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlPrincipal
            // 
            this.pnlPrincipal.Controls.Add(this.pnlGridContainer);
            this.pnlPrincipal.Controls.Add(this.pnlResumen);
            this.pnlPrincipal.Controls.Add(this.pnlFiltros);
            this.pnlPrincipal.Controls.Add(this.pnlTop);
            this.pnlPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPrincipal.Location = new System.Drawing.Point(0, 0);
            this.pnlPrincipal.Name = "pnlPrincipal";
            this.pnlPrincipal.Size = new System.Drawing.Size(1200, 800);
            this.pnlPrincipal.TabIndex = 0;
            // 
            // pnlGridContainer
            // 
            this.pnlGridContainer.BorderRadius = 15;
            this.pnlGridContainer.Controls.Add(this.dgvReportes);
            this.pnlGridContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGridContainer.FillColor = System.Drawing.Color.White;
            this.pnlGridContainer.Location = new System.Drawing.Point(0, 195);
            this.pnlGridContainer.Name = "pnlGridContainer";
            this.pnlGridContainer.Padding = new System.Windows.Forms.Padding(1);
            this.pnlGridContainer.Size = new System.Drawing.Size(1200, 545);
            this.pnlGridContainer.TabIndex = 3;
            // 
            // dgvReportes
            // 
            this.dgvReportes.AllowUserToAddRows = false;
            this.dgvReportes.BackgroundColor = System.Drawing.Color.White;
            this.dgvReportes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvReportes.ColumnHeadersHeight = 45;
            this.dgvReportes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReportes.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.dgvReportes.Location = new System.Drawing.Point(1, 1);
            this.dgvReportes.Name = "dgvReportes";
            this.dgvReportes.RowHeadersVisible = false;
            this.dgvReportes.RowTemplate.Height = 50;
            this.dgvReportes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReportes.Size = new System.Drawing.Size(1198, 543);
            this.dgvReportes.TabIndex = 0;
            this.dgvReportes.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(174)))), ((int)(((byte)(192)))));
            // 
            // pnlResumen
            // 
            this.pnlResumen.Controls.Add(this.lblTotalPeriodo);
            this.pnlResumen.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlResumen.FillColor = System.Drawing.Color.White;
            this.pnlResumen.Location = new System.Drawing.Point(0, 740);
            this.pnlResumen.Name = "pnlResumen";
            this.pnlResumen.Size = new System.Drawing.Size(1200, 60);
            this.pnlResumen.TabIndex = 4;
            // 
            // lblTotalPeriodo
            // 
            this.lblTotalPeriodo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalPeriodo.AutoSize = false;
            this.lblTotalPeriodo.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalPeriodo.Font = new System.Drawing.Font("Segoe UI Bold", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalPeriodo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.lblTotalPeriodo.Location = new System.Drawing.Point(40, 15);
            this.lblTotalPeriodo.Name = "lblTotalPeriodo";
            this.lblTotalPeriodo.Size = new System.Drawing.Size(1120, 30);
            this.lblTotalPeriodo.TabIndex = 0;
            this.lblTotalPeriodo.Text = "Total del Período: $ 0.00";
            this.lblTotalPeriodo.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlFiltros
            // 
            this.pnlFiltros.BackColor = System.Drawing.Color.White;
            this.pnlFiltros.Controls.Add(this.btnExportar);
            this.pnlFiltros.Controls.Add(this.btnGenerar);
            this.pnlFiltros.Controls.Add(this.cboTipoReporte);
            this.pnlFiltros.Controls.Add(this.lblProfesional);
            this.pnlFiltros.Controls.Add(this.cboProfesional);
            this.pnlFiltros.Controls.Add(this.lblTipoReporte);
            this.pnlFiltros.Controls.Add(this.dtpHasta);
            this.pnlFiltros.Controls.Add(this.dtpDesde);
            this.pnlFiltros.Controls.Add(this.cboFiltroRapido);
            this.pnlFiltros.Controls.Add(this.lblFiltroRapido);
            this.pnlFiltros.Controls.Add(this.lblFiltroFechas);
            this.pnlFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltros.Location = new System.Drawing.Point(0, 110);
            this.pnlFiltros.Name = "pnlFiltros";
            this.pnlFiltros.Size = new System.Drawing.Size(1200, 145);
            this.pnlFiltros.TabIndex = 2;
            // 
            // btnExportar
            //
            this.btnExportar.Location = new System.Drawing.Point(1005, 30);
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Size = new System.Drawing.Size(155, 40);
            this.btnExportar.TabIndex = 8;
            this.btnExportar.Text = "Excel";
            this.btnExportar.Cursor = System.Windows.Forms.Cursors.Hand;
            UiButtonStyles.Apply(this.btnExportar, UiButtonKind.SuccessOutline);
            //
            // btnGenerar
            //
            this.btnGenerar.Location = new System.Drawing.Point(860, 30);
            this.btnGenerar.Name = "btnGenerar";
            this.btnGenerar.Size = new System.Drawing.Size(130, 40);
            this.btnGenerar.TabIndex = 7;
            this.btnGenerar.Text = "Generar";
            this.btnGenerar.Cursor = System.Windows.Forms.Cursors.Hand;
            UiButtonStyles.Apply(this.btnGenerar, UiButtonKind.Primary);
            // 
            // cboTipoReporte
            // 
            this.cboTipoReporte.BackColor = System.Drawing.Color.Transparent;
            this.cboTipoReporte.BorderRadius = 10;
            this.cboTipoReporte.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboTipoReporte.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTipoReporte.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(174)))), ((int)(((byte)(192)))));
            this.cboTipoReporte.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboTipoReporte.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.cboTipoReporte.ItemHeight = 34;
            this.cboTipoReporte.Location = new System.Drawing.Point(590, 30);
            this.cboTipoReporte.Name = "cboTipoReporte";
            this.cboTipoReporte.Size = new System.Drawing.Size(250, 40);
            this.cboTipoReporte.TabIndex = 6;

            // cboProfesional — segunda fila (Y=90) para no pisar los botones Generar/Excel
            // de la primera fila. Solo aplica al reporte "Consumo Interno"; en otros
            // reportes queda deshabilitado (mismo patrón que dtpDesde/dtpHasta).
            this.cboProfesional.BackColor = System.Drawing.Color.Transparent;
            this.cboProfesional.BorderRadius = 10;
            this.cboProfesional.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboProfesional.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProfesional.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(174)))), ((int)(((byte)(192)))));
            this.cboProfesional.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboProfesional.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.cboProfesional.ItemHeight = 34;
            this.cboProfesional.Location = new System.Drawing.Point(40, 100);
            this.cboProfesional.Name = "cboProfesional";
            this.cboProfesional.Size = new System.Drawing.Size(280, 40);
            this.cboProfesional.TabIndex = 7;

            this.lblProfesional.AutoSize = true;
            this.lblProfesional.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblProfesional.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.lblProfesional.Location = new System.Drawing.Point(40, 82);
            this.lblProfesional.Name = "lblProfesional";
            this.lblProfesional.Text = "PROFESIONAL (solo para Consumo Interno)";
            // 
            // lblTipoReporte
            // 
            this.lblTipoReporte.AutoSize = true;
            this.lblTipoReporte.Font = new System.Drawing.Font(UiTheme.FontFamily, 8.5F, System.Drawing.FontStyle.Bold);
            this.lblTipoReporte.ForeColor = System.Drawing.Color.Gray;
            this.lblTipoReporte.Location = new System.Drawing.Point(590, 10);
            this.lblTipoReporte.Name = "lblTipoReporte";
            this.lblTipoReporte.Size = new System.Drawing.Size(91, 15);
            this.lblTipoReporte.TabIndex = 5;
            this.lblTipoReporte.Text = "Tipo de Reporte";
            // 
            // dtpHasta
            // 
            this.dtpHasta.BorderRadius = 8;
            this.dtpHasta.Checked = true;
            this.dtpHasta.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.dtpHasta.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHasta.Location = new System.Drawing.Point(165, 30);
            this.dtpHasta.Name = "dtpHasta";
            this.dtpHasta.Size = new System.Drawing.Size(120, 40);
            this.dtpHasta.TabIndex = 2;
            this.dtpHasta.Value = new System.DateTime(2026, 4, 18, 0, 0, 0, 0);
            // 
            // dtpDesde
            // 
            this.dtpDesde.BorderRadius = 8;
            this.dtpDesde.Checked = true;
            this.dtpDesde.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.dtpDesde.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDesde.Location = new System.Drawing.Point(40, 30);
            this.dtpDesde.Name = "dtpDesde";
            this.dtpDesde.Size = new System.Drawing.Size(120, 40);
            this.dtpDesde.TabIndex = 1;
            this.dtpDesde.Value = new System.DateTime(2026, 4, 18, 0, 0, 0, 0);
            // 
            // cboFiltroRapido
            // 
            this.cboFiltroRapido.BackColor = System.Drawing.Color.Transparent;
            this.cboFiltroRapido.BorderRadius = 10;
            this.cboFiltroRapido.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboFiltroRapido.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFiltroRapido.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(174)))), ((int)(((byte)(192)))));
            this.cboFiltroRapido.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboFiltroRapido.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.cboFiltroRapido.ItemHeight = 34;
            this.cboFiltroRapido.Items.AddRange(new object[] {
            "Hoy",
            "Esta Semana",
            "Este Mes"});
            this.cboFiltroRapido.Location = new System.Drawing.Point(320, 30);
            this.cboFiltroRapido.Name = "cboFiltroRapido";
            this.cboFiltroRapido.Size = new System.Drawing.Size(180, 40);
            this.cboFiltroRapido.TabIndex = 4;
            // 
            // lblFiltroRapido
            // 
            this.lblFiltroRapido.AutoSize = true;
            this.lblFiltroRapido.Font = new System.Drawing.Font(UiTheme.FontFamily, 8.5F, System.Drawing.FontStyle.Bold);
            this.lblFiltroRapido.ForeColor = System.Drawing.Color.Gray;
            this.lblFiltroRapido.Location = new System.Drawing.Point(320, 10);
            this.lblFiltroRapido.Name = "lblFiltroRapido";
            this.lblFiltroRapido.Size = new System.Drawing.Size(76, 15);
            this.lblFiltroRapido.TabIndex = 3;
            this.lblFiltroRapido.Text = "Filtro Rápido";
            // 
            // lblFiltroFechas
            // 
            this.lblFiltroFechas.AutoSize = true;
            this.lblFiltroFechas.Font = new System.Drawing.Font(UiTheme.FontFamily, 8.5F, System.Drawing.FontStyle.Bold);
            this.lblFiltroFechas.ForeColor = System.Drawing.Color.Gray;
            this.lblFiltroFechas.Location = new System.Drawing.Point(40, 10);
            this.lblFiltroFechas.Name = "lblFiltroFechas";
            this.lblFiltroFechas.Size = new System.Drawing.Size(107, 15);
            this.lblFiltroFechas.TabIndex = 0;
            this.lblFiltroFechas.Text = "Período de Tiempo";
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.lblSubtitulo);
            this.pnlTop.Controls.Add(this.lblTitulo);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Padding = new System.Windows.Forms.Padding(40, 30, 40, 0);
            this.pnlTop.Size = new System.Drawing.Size(1200, 110);
            this.pnlTop.TabIndex = 1;
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitulo.Location = new System.Drawing.Point(44, 75);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(326, 19);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Analice el desempeño de su negocio con datos reales";
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font(UiTheme.FontFamily, 24F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.lblTitulo.Location = new System.Drawing.Point(40, 25);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(389, 45);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Informes y Estadísticas";
            // 
            // frmReportes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(252)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Controls.Add(this.pnlPrincipal);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmReportes";
            this.Text = "frmReportes";
            this.pnlPrincipal.ResumeLayout(false);
            this.pnlGridContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReportes)).EndInit();
            this.pnlResumen.ResumeLayout(false);
            this.pnlFiltros.ResumeLayout(false);
            this.pnlFiltros.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlPrincipal;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private Guna.UI2.WinForms.Guna2Panel pnlFiltros;
        private Guna.UI2.WinForms.Guna2ComboBox cboFiltroRapido;
        private System.Windows.Forms.Label lblFiltroRapido;
        private System.Windows.Forms.Label lblFiltroFechas;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpDesde;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpHasta;
        private Guna.UI2.WinForms.Guna2ComboBox cboTipoReporte;
        private Guna.UI2.WinForms.Guna2ComboBox cboProfesional;
        private System.Windows.Forms.Label lblProfesional;
        private System.Windows.Forms.Label lblTipoReporte;
        private Guna.UI2.WinForms.Guna2Button btnGenerar;
        private Guna.UI2.WinForms.Guna2Button btnExportar;
        private Guna.UI2.WinForms.Guna2Panel pnlGridContainer;
        private Guna.UI2.WinForms.Guna2DataGridView dgvReportes;
        private Guna.UI2.WinForms.Guna2Panel pnlResumen;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTotalPeriodo;
    }
}
