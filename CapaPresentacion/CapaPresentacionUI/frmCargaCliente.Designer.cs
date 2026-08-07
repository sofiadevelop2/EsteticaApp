using CapaPresentacionUI.Common;

namespace CapaPresentacionUI
{
    partial class frmCargaCliente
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
            this.pnlTop          = new System.Windows.Forms.Panel();
            this.lblTitulo       = LabelFactory.Title("Nuevo Cliente", new System.Drawing.Point(24, 22));
            this.btnCerrar       = new Guna.UI2.WinForms.Guna2ControlBox();
            this.pnlContenido    = new System.Windows.Forms.Panel();
            this.label1          = LabelFactory.FieldLabel("Nombre completo *", new System.Drawing.Point(30, 20));
            this.txtNombre       = InputFactory.TextBox("Ej: María López", new System.Drawing.Size(580, 45));
            this.label2          = LabelFactory.FieldLabel("Contacto *", new System.Drawing.Point(30, 105));
            this.txtContacto     = InputFactory.TextBox("+54 11 0000-0000", new System.Drawing.Size(280, 45));
            this.label3          = LabelFactory.FieldLabel("Correo", new System.Drawing.Point(330, 105));
            this.txtCorreo       = InputFactory.TextBox("email@ejemplo.com", new System.Drawing.Size(280, 45));
            this.label4          = LabelFactory.FieldLabel("DNI", new System.Drawing.Point(30, 190));
            this.txtDNI          = InputFactory.TextBox("00.000.000", new System.Drawing.Size(280, 45));
            this.lblLimite       = LabelFactory.FieldLabel("Límite de compras", new System.Drawing.Point(330, 190));
            this.txtLimite       = InputFactory.TextBox("Dejar vacío para sin límite", new System.Drawing.Size(280, 45));
            this.chkConsentimiento = new System.Windows.Forms.CheckBox();
            this.chkActivo       = new Guna.UI2.WinForms.Guna2ToggleSwitch();
            this.labelEstado     = new System.Windows.Forms.Label();
            this.lblEstadoHint   = LabelFactory.Hint("Controla si el cliente aparece como activo.", new System.Drawing.Point(30, 351));
            this.pnlFooter       = new System.Windows.Forms.Panel();
            this.btnEliminar     = ButtonFactory.Danger("Eliminar", new System.Drawing.Size(118, 44));
            this.btnGuardar      = ButtonFactory.Primary("Crear cliente", new System.Drawing.Size(185, 44));
            this.btnCancelar     = ButtonFactory.Outline("Cancelar", new System.Drawing.Size(126, 44));

            this.pnlTop.SuspendLayout();
            this.pnlContenido.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();

            // ── pnlTop ──────────────────────────────────────────────────────
            this.pnlTop.BackColor = UiTheme.CardWhite;
            this.pnlTop.Controls.Add(this.lblTitulo);
            this.pnlTop.Controls.Add(this.btnCerrar);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Size = new System.Drawing.Size(640, 70);

            // ── btnCerrar (X — oculta, se cierra con Cancelar) ─────────────
            this.btnCerrar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnCerrar.FillColor = System.Drawing.Color.Transparent;
            this.btnCerrar.IconColor = System.Drawing.Color.Gray;
            this.btnCerrar.Location = new System.Drawing.Point(590, 10);
            this.btnCerrar.Size = new System.Drawing.Size(40, 40);

            // ── pnlContenido ───────────────────────────────────────────────
            this.pnlContenido.AutoScroll = true;
            this.pnlContenido.BackColor = System.Drawing.Color.White;
            this.pnlContenido.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.label1, this.txtNombre,
                this.label2, this.txtContacto,
                this.label3, this.txtCorreo,
                this.label4, this.txtDNI,
                this.lblLimite, this.txtLimite,
                this.chkConsentimiento,
                this.chkActivo, this.labelEstado, this.lblEstadoHint
            });
            this.pnlContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenido.Size = new System.Drawing.Size(640, 480);

            // ── Posiciones de inputs (label encima, ya seteada por factory) ──
            this.txtNombre.Location   = new System.Drawing.Point(30, 40);   this.txtNombre.TabIndex   = 1;
            this.txtContacto.Location = new System.Drawing.Point(30, 125);  this.txtContacto.TabIndex = 3;
            this.txtCorreo.Location   = new System.Drawing.Point(330, 125); this.txtCorreo.TabIndex   = 5;
            this.txtDNI.Location      = new System.Drawing.Point(30, 210);  this.txtDNI.TabIndex      = 7;
            this.txtLimite.Location   = new System.Drawing.Point(330, 210); this.txtLimite.TabIndex   = 8;

            // ── chkConsentimiento (CheckBox nativo) ────────────────────────
            this.chkConsentimiento.AutoSize = true;
            this.chkConsentimiento.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkConsentimiento.Font = new System.Drawing.Font(UiTheme.FontFamily, 9.5F);
            this.chkConsentimiento.ForeColor = UiTheme.TextPrimary;
            this.chkConsentimiento.Location = new System.Drawing.Point(30, 277);
            this.chkConsentimiento.Text = "Consentimiento informado firmado";
            this.chkConsentimiento.TabIndex = 8;

            // ── chkActivo (toggle inline) ──────────────────────────────────
            this.chkActivo.Checked = true;
            this.chkActivo.CheckedState.FillColor = UiTheme.CheckboxAccent;
            this.chkActivo.CheckedState.InnerColor = System.Drawing.Color.White;
            this.chkActivo.UncheckedState.FillColor = System.Drawing.Color.FromArgb(224, 224, 224);
            this.chkActivo.Location = new System.Drawing.Point(30, 325);
            this.chkActivo.Size = new System.Drawing.Size(35, 20);
            this.chkActivo.TabIndex = 9;

            // ── labelEstado (al lado del toggle) ───────────────────────────
            this.labelEstado.AutoSize = true;
            this.labelEstado.Font = UiTheme.BodyFont();
            this.labelEstado.ForeColor = UiTheme.TextPrimary;
            this.labelEstado.Location = new System.Drawing.Point(75, 327);
            this.labelEstado.Text = "Cliente activo";
            this.labelEstado.TabIndex = 10;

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

            this.btnGuardar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnGuardar.Location = new System.Drawing.Point(431, 18);
            this.btnGuardar.TabIndex = 0;

            this.btnCancelar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnCancelar.Location = new System.Drawing.Point(289, 18);
            this.btnCancelar.TabIndex = 1;

            // ── Form ────────────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(640, 640);
            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmCargaCliente";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;

            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlContenido.ResumeLayout(false);
            this.pnlContenido.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitulo;
        private Guna.UI2.WinForms.Guna2ControlBox btnCerrar;
        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2TextBox txtNombre;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2TextBox txtContacto;
        private System.Windows.Forms.Label label3;
        private Guna.UI2.WinForms.Guna2TextBox txtCorreo;
        private System.Windows.Forms.Label label4;
        private Guna.UI2.WinForms.Guna2TextBox txtDNI;
        private System.Windows.Forms.Label lblLimite;
        private Guna.UI2.WinForms.Guna2TextBox txtLimite;
        private System.Windows.Forms.CheckBox chkConsentimiento;
        private Guna.UI2.WinForms.Guna2ToggleSwitch chkActivo;
        private System.Windows.Forms.Label labelEstado;
        private System.Windows.Forms.Label lblEstadoHint;
        private System.Windows.Forms.Panel pnlFooter;
        private Guna.UI2.WinForms.Guna2Button btnEliminar;
        private Guna.UI2.WinForms.Guna2Button btnGuardar;
        private Guna.UI2.WinForms.Guna2Button btnCancelar;
    }
}
