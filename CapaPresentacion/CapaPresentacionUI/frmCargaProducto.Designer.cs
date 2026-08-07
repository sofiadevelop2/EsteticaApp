using CapaPresentacionUI.Common;

namespace CapaPresentacionUI
{
    partial class frmCargaProducto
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
            // ── Containers ───────────────────────────────────────────────
            this.pnlHeader    = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlContainer = new System.Windows.Forms.Panel();
            this.pnlFooter    = new Guna.UI2.WinForms.Guna2Panel();
            this.btnCerrar    = new Guna.UI2.WinForms.Guna2ControlBox();
            this.lblTitulo    = LabelFactory.Title("Nuevo producto", new System.Drawing.Point(24, 22));

            // ── Inputs (las posiciones las recalcula CompactLayout en .cs) ──
            this.lblNombre        = LabelFactory.FieldLabel("Nombre *", new System.Drawing.Point(30, 33));
            this.txtNombre        = InputFactory.TextBox("Ej: Shampoo hidratante", new System.Drawing.Size(280, 45));

            this.lblCodigo        = LabelFactory.FieldLabel("Codigo de barras *", new System.Drawing.Point(30, 217));
            this.txtCodigoBarras  = InputFactory.TextBox("Escanee o escriba el codigo", new System.Drawing.Size(580, 45));

            this.lblMarca         = LabelFactory.FieldLabel("Marca", new System.Drawing.Point(330, 33));
            this.txtMarca         = InputFactory.TextBox("Marca o fabricante", new System.Drawing.Size(243, 45));
            this.btnNuevaMarca    = CrearBotonMas();

            this.lblCategoria     = LabelFactory.FieldLabel("Categoria *", new System.Drawing.Point(30, 125));
            this.txtCategoria     = InputFactory.TextBox("Categoría del producto", new System.Drawing.Size(243, 45));
            this.btnNuevaCategoria = CrearBotonMas();

            this.lblFormato       = LabelFactory.FieldLabel("Formato", new System.Drawing.Point(330, 125));
            this.txtFormato       = InputFactory.TextBox("Ej: 250 ml", new System.Drawing.Size(243, 45));
            this.btnNuevoFormato  = CrearBotonMas();

            this.lblPrecioVenta   = LabelFactory.FieldLabel("Precio venta ($)", new System.Drawing.Point(30, 391));
            this.numPrecioVenta   = InputFactory.NumericUpDown(max: 1000000, decimalPlaces: 2);

            this.lblCosto         = LabelFactory.FieldLabel("Costo ($)", new System.Drawing.Point(330, 391));
            this.numCosto         = InputFactory.NumericUpDown(max: 1000000, decimalPlaces: 2);

            this.lblStockActual   = LabelFactory.FieldLabel("Stock actual", new System.Drawing.Point(30, 483));
            this.numStockActual   = InputFactory.NumericUpDown(max: 100000);

            this.lblStockMin      = LabelFactory.FieldLabel("Stock minimo", new System.Drawing.Point(330, 483));
            this.numStockMinimo   = InputFactory.NumericUpDown(max: 100000);

            this.lblVencimiento     = LabelFactory.FieldLabel("Vencimiento", new System.Drawing.Point(330, 575));
            this.dtpVencimiento     = new System.Windows.Forms.DateTimePicker();
            this.lblVencimientoHint = new System.Windows.Forms.Label();

            // ── Toggles ─────────────────────────────────────────────────
            this.chkVentaPublico = new Guna.UI2.WinForms.Guna2ToggleSwitch();
            this.lblVentaPublico = new System.Windows.Forms.Label();
            this.chkInsumo       = new Guna.UI2.WinForms.Guna2ToggleSwitch();
            this.lblInsumo       = new System.Windows.Forms.Label();
            this.chkEstado       = new Guna.UI2.WinForms.Guna2ToggleSwitch();
            this.lblEstado       = new System.Windows.Forms.Label();
            this.lblEstadoHint   = LabelFactory.Hint("Controla si el producto aparece disponible.", new System.Drawing.Point(30, 686));

            // ── Footer ──────────────────────────────────────────────────
            this.btnEliminar = ButtonFactory.Danger("Eliminar", new System.Drawing.Size(118, 44));
            this.btnCancelar = ButtonFactory.Outline("Cancelar", new System.Drawing.Size(126, 44));
            this.btnGuardar  = ButtonFactory.Primary("Crear producto", new System.Drawing.Size(185, 44));

            this.pnlContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numStockMinimo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStockActual)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCosto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrecioVenta)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();

            // ── pnlContainer (las posiciones las recoloca CompactLayout) ─
            this.pnlContainer.AutoScroll = true;
            this.pnlContainer.BackColor = UiTheme.CardWhite;
            this.pnlContainer.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.chkEstado, this.lblEstado, this.lblEstadoHint,
                this.lblVencimientoHint, this.dtpVencimiento, this.lblVencimiento,
                this.numStockMinimo, this.lblStockMin,
                this.numStockActual, this.lblStockActual,
                this.numCosto, this.lblCosto,
                this.numPrecioVenta, this.lblPrecioVenta,
                this.chkInsumo, this.lblInsumo,
                this.chkVentaPublico, this.lblVentaPublico,
                this.txtFormato, this.btnNuevoFormato, this.lblFormato,
                this.txtCategoria, this.btnNuevaCategoria, this.lblCategoria,
                this.txtMarca, this.btnNuevaMarca, this.lblMarca,
                this.txtCodigoBarras, this.lblCodigo,
                this.txtNombre, this.lblNombre
            });
            this.pnlContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContainer.Size = new System.Drawing.Size(640, 480);
            this.pnlContainer.TabIndex = 2;

            // ── Posiciones iniciales (default antes de CompactLayout) ────
            this.txtNombre.Location       = new System.Drawing.Point(30, 53);     this.txtNombre.TabIndex       = 1;
            this.txtCodigoBarras.Location = new System.Drawing.Point(30, 237);    this.txtCodigoBarras.Size     = new System.Drawing.Size(580, 45); this.txtCodigoBarras.TabIndex = 3;
            this.txtMarca.Location        = new System.Drawing.Point(330, 53);    this.txtMarca.TabIndex        = 5;
            this.txtCategoria.Location    = new System.Drawing.Point(30, 145);    this.txtCategoria.TabIndex    = 7;
            this.txtFormato.Location      = new System.Drawing.Point(330, 145);   this.txtFormato.TabIndex      = 9;
            this.numPrecioVenta.Location  = new System.Drawing.Point(30, 411);    this.numPrecioVenta.TabIndex  = 15;
            this.numCosto.Location        = new System.Drawing.Point(330, 411);   this.numCosto.TabIndex        = 17;
            this.numStockActual.Location  = new System.Drawing.Point(30, 503);    this.numStockActual.TabIndex  = 19;
            this.numStockMinimo.Location  = new System.Drawing.Point(330, 503);   this.numStockMinimo.TabIndex  = 21;
            this.btnNuevaMarca.Location    = new System.Drawing.Point(578, 53);
            this.btnNuevaCategoria.Location = new System.Drawing.Point(278, 145);
            this.btnNuevoFormato.Location  = new System.Drawing.Point(578, 145);
            this.btnNuevoFormato.Click    += new System.EventHandler(this.btnNuevoFormato_Click);
            this.btnNuevaCategoria.Click  += new System.EventHandler(this.btnNuevaCategoria_Click);
            this.btnNuevaMarca.Click      += new System.EventHandler(this.btnNuevaMarca_Click);

            // ── DateTimePicker Vencimiento (Windows nativo — el factory es Guna2) ──
            this.dtpVencimiento.CalendarMonthBackground = System.Drawing.Color.White;
            this.dtpVencimiento.Font = new System.Drawing.Font(UiTheme.FontFamily, 10F);
            this.dtpVencimiento.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpVencimiento.Location = new System.Drawing.Point(330, 595);
            this.dtpVencimiento.ShowCheckBox = true;
            this.dtpVencimiento.Size = new System.Drawing.Size(280, 25);
            this.dtpVencimiento.TabIndex = 23;

            // Hint de vencimiento (estilo distinto al hint estándar)
            this.lblVencimientoHint.AutoSize = true;
            this.lblVencimientoHint.Font = new System.Drawing.Font(UiTheme.FontFamily, 8F);
            this.lblVencimientoHint.ForeColor = UiTheme.VencimientoHintFore;
            this.lblVencimientoHint.Location = new System.Drawing.Point(330, 626);
            this.lblVencimientoHint.Text = "Marque solo si el producto vence.";
            this.lblVencimientoHint.TabIndex = 24;

            // ── Toggles + sus labels inline ─────────────────────────────
            ConfigurarToggle(this.chkVentaPublico, new System.Drawing.Point(30, 309),  tabIndex: 11);
            this.lblVentaPublico.AutoSize = true;
            this.lblVentaPublico.Font = UiTheme.ChipFont();
            this.lblVentaPublico.ForeColor = UiTheme.TextSecondary;
            this.lblVentaPublico.Location = new System.Drawing.Point(81, 313);
            this.lblVentaPublico.Text = "Venta al publico";
            this.lblVentaPublico.TabIndex = 10;

            ConfigurarToggle(this.chkInsumo, new System.Drawing.Point(330, 309), tabIndex: 13);
            this.lblInsumo.AutoSize = true;
            this.lblInsumo.Font = UiTheme.ChipFont();
            this.lblInsumo.ForeColor = UiTheme.TextSecondary;
            this.lblInsumo.Location = new System.Drawing.Point(381, 313);
            this.lblInsumo.Text = "Uso profesional";
            this.lblInsumo.TabIndex = 12;

            ConfigurarToggle(this.chkEstado, new System.Drawing.Point(30, 660), tabIndex: 1, checkedDefault: true);
            this.chkEstado.Size = new System.Drawing.Size(35, 20);
            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = UiTheme.ChipFont();
            this.lblEstado.ForeColor = UiTheme.TextPrimary;
            this.lblEstado.Location = new System.Drawing.Point(75, 662);
            this.lblEstado.Text = "Producto activo";
            this.lblEstado.TabIndex = 0;

            // ── pnlFooter (Guna2Panel) ──────────────────────────────────
            this.pnlFooter.FillColor = UiTheme.GhostWhite;
            this.pnlFooter.BorderThickness = 0;
            this.pnlFooter.Controls.Add(this.btnEliminar);
            this.pnlFooter.Controls.Add(this.btnCancelar);
            this.pnlFooter.Controls.Add(this.btnGuardar);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Size = new System.Drawing.Size(640, 90);

            this.btnEliminar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.btnEliminar.Location = new System.Drawing.Point(24, 18);
            this.btnEliminar.TabIndex = 3;
            this.btnEliminar.Visible = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);

            this.btnCancelar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnCancelar.Location = new System.Drawing.Point(289, 18);
            this.btnCancelar.TabIndex = 1;
            this.btnCancelar.Click += new System.EventHandler(this.btnCerrar_Click);

            this.btnGuardar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnGuardar.Location = new System.Drawing.Point(431, 18);
            this.btnGuardar.TabIndex = 0;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            // ── pnlHeader (Guna2Panel) ──────────────────────────────────
            this.pnlHeader.FillColor = UiTheme.CardWhite;
            this.pnlHeader.BorderThickness = 0;
            this.pnlHeader.Controls.Add(this.btnCerrar);
            this.pnlHeader.Controls.Add(this.lblTitulo);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(640, 70);

            this.btnCerrar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnCerrar.FillColor = System.Drawing.Color.Transparent;
            this.btnCerrar.IconColor = System.Drawing.Color.Gray;
            this.btnCerrar.Location = new System.Drawing.Point(590, 10);
            this.btnCerrar.Size = new System.Drawing.Size(40, 40);
            this.btnCerrar.TabIndex = 2;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);

            // ── Form ────────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = UiTheme.GhostWhite;
            this.ClientSize = new System.Drawing.Size(900, 820);
            this.Controls.Add(this.pnlContainer);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmCargaProducto";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "frmCargaProducto";
            this.Load += new System.EventHandler(this.frmCargaProducto_Load);

            this.pnlContainer.ResumeLayout(false);
            this.pnlContainer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numStockMinimo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStockActual)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCosto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrecioVenta)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
        }

        /// <summary>Botón "+" lila al lado de Marca/Categoría/Formato (ocultos en runtime via .cs).</summary>
        private static Guna.UI2.WinForms.Guna2Button CrearBotonMas()
        {
            return new Guna.UI2.WinForms.Guna2Button
            {
                BorderRadius = 8,
                FillColor    = UiTheme.ButtonPrimary,
                ForeColor    = System.Drawing.Color.White,
                Font         = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold),
                Text         = "+",
                Size         = new System.Drawing.Size(32, 45),
                Cursor       = System.Windows.Forms.Cursors.Hand
            };
        }

        /// <summary>Toggle estándar de Guna2 (Venta público / Insumo / Estado).</summary>
        private static void ConfigurarToggle(Guna.UI2.WinForms.Guna2ToggleSwitch toggle, System.Drawing.Point location, int tabIndex, bool checkedDefault = false)
        {
            toggle.CheckedState.FillColor = UiTheme.CheckboxAccent;
            toggle.CheckedState.InnerColor = System.Drawing.Color.White;
            toggle.UncheckedState.FillColor = System.Drawing.Color.FromArgb(224, 224, 224);
            toggle.UncheckedState.InnerColor = System.Drawing.Color.White;
            toggle.Location = location;
            toggle.Size = new System.Drawing.Size(45, 22);
            toggle.TabIndex = tabIndex;
            toggle.Checked = checkedDefault;
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnlHeader;
        private Guna.UI2.WinForms.Guna2ControlBox btnCerrar;
        private System.Windows.Forms.Label lblTitulo;
        private Guna.UI2.WinForms.Guna2Panel pnlFooter;
        private Guna.UI2.WinForms.Guna2Button btnGuardar;
        private Guna.UI2.WinForms.Guna2Button btnCancelar;
        private Guna.UI2.WinForms.Guna2Button btnEliminar;
        private System.Windows.Forms.Panel pnlContainer;
        private Guna.UI2.WinForms.Guna2TextBox txtNombre;
        private System.Windows.Forms.Label lblNombre;
        private Guna.UI2.WinForms.Guna2TextBox txtCodigoBarras;
        private System.Windows.Forms.Label lblCodigo;
        private Guna.UI2.WinForms.Guna2TextBox txtFormato;
        private System.Windows.Forms.Label lblFormato;
        private Guna.UI2.WinForms.Guna2TextBox txtCategoria;
        private System.Windows.Forms.Label lblCategoria;
        private Guna.UI2.WinForms.Guna2TextBox txtMarca;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.Label lblPrecioVenta;
        private Guna.UI2.WinForms.Guna2NumericUpDown numPrecioVenta;
        private System.Windows.Forms.Label lblCosto;
        private Guna.UI2.WinForms.Guna2NumericUpDown numCosto;
        private System.Windows.Forms.Label lblStockMin;
        private Guna.UI2.WinForms.Guna2NumericUpDown numStockMinimo;
        private System.Windows.Forms.Label lblStockActual;
        private Guna.UI2.WinForms.Guna2NumericUpDown numStockActual;
        private System.Windows.Forms.DateTimePicker dtpVencimiento;
        private System.Windows.Forms.Label lblVencimiento;
        private System.Windows.Forms.Label lblVencimientoHint;
        private Guna.UI2.WinForms.Guna2ToggleSwitch chkVentaPublico;
        private System.Windows.Forms.Label lblVentaPublico;
        private Guna.UI2.WinForms.Guna2ToggleSwitch chkInsumo;
        private System.Windows.Forms.Label lblInsumo;
        private System.Windows.Forms.Label lblEstadoHint;
        private Guna.UI2.WinForms.Guna2ToggleSwitch chkEstado;
        private System.Windows.Forms.Label lblEstado;
        private Guna.UI2.WinForms.Guna2Button btnNuevaMarca;
        private Guna.UI2.WinForms.Guna2Button btnNuevaCategoria;
        private Guna.UI2.WinForms.Guna2Button btnNuevoFormato;
    }
}
