using CapaPresentacionUI.Common;

namespace CapaPresentacionUI
{
    partial class frmCargaServicio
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
            this.pnlTop            = new System.Windows.Forms.Panel();
            this.btnCerrar         = new Guna.UI2.WinForms.Guna2ControlBox();
            this.lblTitulo         = LabelFactory.Title("Nuevo Servicio", new System.Drawing.Point(24, 22));
            this.pnlFooter         = new System.Windows.Forms.Panel();
            this.btnEliminar       = ButtonFactory.Danger("Eliminar", new System.Drawing.Size(118, 44));
            this.btnGuardar        = ButtonFactory.Primary("Crear servicio", new System.Drawing.Size(185, 44));
            this.btnCancelar       = ButtonFactory.Outline("Cancelar", new System.Drawing.Size(126, 44));
            this.pnlContenido      = new System.Windows.Forms.Panel();
            this.lblNombre         = LabelFactory.FieldLabel("Nombre del Servicio *", new System.Drawing.Point(30, 20));
            this.txtNombre         = InputFactory.TextBox("Nombre del servicio", new System.Drawing.Size(580, 45));
            this.lblCategoria      = LabelFactory.FieldLabel("Categoría *", new System.Drawing.Point(30, 105));
            this.txtCategoria      = InputFactory.TextBox("Categoría del servicio", new System.Drawing.Size(543, 45));
            this.btnNuevaCategoria = new Guna.UI2.WinForms.Guna2Button();
            this.lblDuracion       = LabelFactory.FieldLabel("Duración (min)", new System.Drawing.Point(30, 190));
            this.numDuracion       = InputFactory.NumericUpDown(max: 1440);
            this.lblPrecio         = LabelFactory.FieldLabel("Precio", new System.Drawing.Point(330, 190));
            this.numPrecio         = InputFactory.NumericUpDown(max: 9999999, decimalPlaces: 2);
            this.lblDescripcion    = LabelFactory.FieldLabel("Descripción", new System.Drawing.Point(30, 275));
            this.txtDescripcion    = InputFactory.TextBox("Breve detalle del servicio...", new System.Drawing.Size(580, 70), multiline: true);
            this.chkConsentimiento = new Guna.UI2.WinForms.Guna2ToggleSwitch();
            this.lblConsentimiento = new System.Windows.Forms.Label();
            this.chkEstado         = new Guna.UI2.WinForms.Guna2ToggleSwitch();
            this.lblEstado         = new System.Windows.Forms.Label();
            this.lblEstadoHint     = LabelFactory.Hint("Controla si el servicio aparece disponible.", new System.Drawing.Point(30, 456));

            // ── Sección "Productos que consume este servicio" ──────────────
            this.lblSeccionProductos = LabelFactory.Title("Productos que consume este servicio", new System.Drawing.Point(30, 500));
            this.lblSeccionProductos.Font = new System.Drawing.Font(UiTheme.FontFamily, 11F, System.Drawing.FontStyle.Bold);
            this.lblProductosHint    = LabelFactory.Hint("Se descuentan del stock al completar cada reserva de este servicio.", new System.Drawing.Point(30, 528));
            this.dgvProductos        = new Guna.UI2.WinForms.Guna2DataGridView();
            this.btnAgregarProducto  = ButtonFactory.Outline("+ Agregar producto", new System.Drawing.Size(180, 40));

            this.pnlTop.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.pnlContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPrecio)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDuracion)).BeginInit();
            this.SuspendLayout();

            // ── pnlTop ──────────────────────────────────────────────────────
            this.pnlTop.BackColor = UiTheme.CardWhite;
            this.pnlTop.Controls.Add(this.btnCerrar);
            this.pnlTop.Controls.Add(this.lblTitulo);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Size = new System.Drawing.Size(640, 70);

            // ── btnCerrar (oculto en .cs) ──────────────────────────────────
            this.btnCerrar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnCerrar.FillColor = System.Drawing.Color.Transparent;
            this.btnCerrar.IconColor = System.Drawing.Color.Gray;
            this.btnCerrar.Location = new System.Drawing.Point(590, 10);
            this.btnCerrar.Size = new System.Drawing.Size(40, 40);

            // ── pnlFooter ───────────────────────────────────────────────────
            this.pnlFooter.BackColor = UiTheme.GhostWhite;
            this.pnlFooter.Controls.Add(this.btnEliminar);
            this.pnlFooter.Controls.Add(this.btnGuardar);
            this.pnlFooter.Controls.Add(this.btnCancelar);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Size = new System.Drawing.Size(640, 90);

            // ── Botones del footer ──────────────────────────────────────────
            this.btnEliminar.Location = new System.Drawing.Point(24, 18);
            this.btnEliminar.Visible = false;
            this.btnEliminar.TabIndex = 2;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);

            this.btnGuardar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnGuardar.Location = new System.Drawing.Point(431, 18);
            this.btnGuardar.TabIndex = 0;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            this.btnCancelar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnCancelar.Location = new System.Drawing.Point(289, 18);
            this.btnCancelar.TabIndex = 1;

            // ── pnlContenido ───────────────────────────────────────────────
            this.pnlContenido.AutoScroll = true;
            this.pnlContenido.BackColor = System.Drawing.Color.White;
            this.pnlContenido.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.lblNombre, this.txtNombre,
                this.lblCategoria, this.txtCategoria, this.btnNuevaCategoria,
                this.lblDuracion, this.numDuracion,
                this.lblPrecio, this.numPrecio,
                this.lblDescripcion, this.txtDescripcion,
                this.chkConsentimiento, this.lblConsentimiento,
                this.chkEstado, this.lblEstado, this.lblEstadoHint,
                this.lblSeccionProductos, this.lblProductosHint,
                this.dgvProductos, this.btnAgregarProducto
            });
            this.pnlContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenido.Size = new System.Drawing.Size(640, 480);

            // ── Posiciones de inputs ────────────────────────────────────────
            this.txtNombre.Location      = new System.Drawing.Point(30, 40);   this.txtNombre.TabIndex      = 1;
            this.txtCategoria.Location   = new System.Drawing.Point(30, 125);  this.txtCategoria.TabIndex   = 3;
            this.numDuracion.Location    = new System.Drawing.Point(30, 210);  this.numDuracion.TabIndex    = 5;
            this.numPrecio.Location      = new System.Drawing.Point(330, 210); this.numPrecio.TabIndex      = 7;
            this.txtDescripcion.Location = new System.Drawing.Point(30, 295);  this.txtDescripcion.TabIndex = 9;

            // ── btnNuevaCategoria ("+" — oculto en .cs) ────────────────────
            this.btnNuevaCategoria.BorderRadius = 8;
            this.btnNuevaCategoria.FillColor = UiTheme.ButtonPrimary;
            this.btnNuevaCategoria.ForeColor = System.Drawing.Color.White;
            this.btnNuevaCategoria.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnNuevaCategoria.Text = "+";
            this.btnNuevaCategoria.Location = new System.Drawing.Point(578, 125);
            this.btnNuevaCategoria.Size = new System.Drawing.Size(32, 45);
            this.btnNuevaCategoria.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNuevaCategoria.TabIndex = 20;
            this.btnNuevaCategoria.Click += new System.EventHandler(this.btnNuevaCategoria_Click);

            // ── chkConsentimiento (toggle inline) ──────────────────────────
            this.chkConsentimiento.CheckedState.FillColor = UiTheme.CheckboxAccent;
            this.chkConsentimiento.UncheckedState.FillColor = System.Drawing.Color.FromArgb(224, 224, 224);
            this.chkConsentimiento.Location = new System.Drawing.Point(30, 390);
            this.chkConsentimiento.Size = new System.Drawing.Size(35, 20);
            this.chkConsentimiento.TabIndex = 10;

            this.lblConsentimiento.AutoSize = true;
            this.lblConsentimiento.Font = UiTheme.BodyFont();
            this.lblConsentimiento.ForeColor = UiTheme.TextPrimary;
            this.lblConsentimiento.Location = new System.Drawing.Point(75, 392);
            this.lblConsentimiento.Text = "Requiere Consentimiento Médico";
            this.lblConsentimiento.TabIndex = 11;

            // ── chkEstado (toggle inline) ──────────────────────────────────
            this.chkEstado.Checked = true;
            this.chkEstado.CheckedState.FillColor = UiTheme.CheckboxAccent;
            this.chkEstado.CheckedState.InnerColor = System.Drawing.Color.White;
            this.chkEstado.UncheckedState.FillColor = System.Drawing.Color.FromArgb(224, 224, 224);
            this.chkEstado.Location = new System.Drawing.Point(30, 430);
            this.chkEstado.Size = new System.Drawing.Size(35, 20);
            this.chkEstado.TabIndex = 12;

            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = UiTheme.BodyFont();
            this.lblEstado.ForeColor = UiTheme.TextPrimary;
            this.lblEstado.Location = new System.Drawing.Point(75, 432);
            this.lblEstado.Text = "Servicio activo";
            this.lblEstado.TabIndex = 13;

            // ── Sección "Productos que consume este servicio" ──────────────
            // Grid: Producto (combo), Cantidad (numérico), botón X para quitar la fila.
            this.dgvProductos.AllowUserToAddRows       = false;
            this.dgvProductos.AllowUserToResizeRows    = false;
            this.dgvProductos.BackgroundColor          = System.Drawing.Color.White;
            this.dgvProductos.BorderStyle              = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProductos.Location                 = new System.Drawing.Point(30, 560);
            this.dgvProductos.Size                     = new System.Drawing.Size(580, 160);
            this.dgvProductos.RowHeadersVisible        = false;
            this.dgvProductos.SelectionMode            = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvProductos.MultiSelect              = false;
            this.dgvProductos.Font                     = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dgvProductos.TabIndex                 = 14;

            this.btnAgregarProducto.Location           = new System.Drawing.Point(30, 730);
            this.btnAgregarProducto.TabIndex           = 15;

            // ── Form ────────────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(640, 860);
            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmCargaServicio";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "frmCargaServicio";
            this.Load += new System.EventHandler(this.frmCargaServicio_Load);

            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.pnlContenido.ResumeLayout(false);
            this.pnlContenido.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPrecio)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDuracion)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private Guna.UI2.WinForms.Guna2ControlBox btnCerrar;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel pnlFooter;
        private Guna.UI2.WinForms.Guna2Button btnGuardar;
        private Guna.UI2.WinForms.Guna2Button btnCancelar;
        private Guna.UI2.WinForms.Guna2Button btnEliminar;
        private System.Windows.Forms.Panel pnlContenido;
        private Guna.UI2.WinForms.Guna2TextBox txtNombre;
        private System.Windows.Forms.Label lblNombre;
        private Guna.UI2.WinForms.Guna2TextBox txtCategoria;
        private System.Windows.Forms.Label lblCategoria;
        private Guna.UI2.WinForms.Guna2Button btnNuevaCategoria;
        private Guna.UI2.WinForms.Guna2NumericUpDown numDuracion;
        private System.Windows.Forms.Label lblDuracion;
        private Guna.UI2.WinForms.Guna2NumericUpDown numPrecio;
        private System.Windows.Forms.Label lblPrecio;
        private Guna.UI2.WinForms.Guna2TextBox txtDescripcion;
        private System.Windows.Forms.Label lblDescripcion;
        private Guna.UI2.WinForms.Guna2ToggleSwitch chkConsentimiento;
        private System.Windows.Forms.Label lblConsentimiento;
        private Guna.UI2.WinForms.Guna2ToggleSwitch chkEstado;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Label lblEstadoHint;
        private System.Windows.Forms.Label lblSeccionProductos;
        private System.Windows.Forms.Label lblProductosHint;
        private Guna.UI2.WinForms.Guna2DataGridView dgvProductos;
        private Guna.UI2.WinForms.Guna2Button btnAgregarProducto;
    }
}
