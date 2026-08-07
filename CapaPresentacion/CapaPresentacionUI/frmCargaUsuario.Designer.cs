using System.Drawing;
using System.Windows.Forms;
using CapaPresentacionUI.Common;

namespace CapaPresentacionUI
{
    partial class frmCargaUsuario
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
            this.pnlTop          = new Panel();
            this.lblTitulo       = LabelFactory.Title("Nuevo Usuario", new Point(24, 22));
            this.btnCerrar       = new Guna.UI2.WinForms.Guna2ControlBox();
            this.pnlContenido    = new Panel();

            this.lblNombre       = LabelFactory.FieldLabel("Nombre completo *", new Point(30, 20));
            this.txtNombre       = InputFactory.TextBox("Ej: Luciana Paredes", new Size(580, 45));
            this.lblEmail        = LabelFactory.FieldLabel("Email", new Point(30, 97));
            this.txtEmail        = InputFactory.TextBox("email@salonpro.com", new Size(280, 45));
            this.lblTelefono     = LabelFactory.FieldLabel("Teléfono", new Point(330, 97));
            this.txtTelefono     = InputFactory.TextBox("+54 11 0000-0000", new Size(280, 45));
            this.lblRol          = LabelFactory.FieldLabel("Rol / Cargo", new Point(30, 174));
            this.cboRol          = InputFactory.ComboBox(new Size(280, 45));
            this.lblDNI          = LabelFactory.FieldLabel("DNI", new Point(330, 174));
            this.txtDNI          = InputFactory.TextBox("00.000.000", new Size(280, 45));
            this.lblUsername     = LabelFactory.FieldLabel("Usuario *", new Point(30, 251));
            this.txtUsername     = InputFactory.TextBox("ej: lparedes", new Size(280, 45));
            this.lblPass         = LabelFactory.FieldLabel("Contraseña", new Point(30, 328));
            this.txtPass         = InputFactory.PasswordBox(size: new Size(280, 45));
            this.lblConfirmar    = LabelFactory.FieldLabel("Confirmar contraseña", new Point(330, 328));
            this.txtConfirmar    = InputFactory.PasswordBox(size: new Size(280, 45));

            this.chkEstado       = new Guna.UI2.WinForms.Guna2ToggleSwitch();
            this.lblEstadoCaption = new Label();
            this.lblEstadoHint   = LabelFactory.Hint("Controla si el usuario puede iniciar sesión.", new Point(30, 431));

            this.pnlFooter       = new Panel();
            this.btnGuardar      = ButtonFactory.Primary("Crear usuario", new Size(185, 44));
            this.btnCancelar     = ButtonFactory.Outline("Cancelar", new Size(126, 44));
            this.btnEliminar     = ButtonFactory.Danger("Eliminar", new Size(118, 44));
            this.txtApellido     = new Guna.UI2.WinForms.Guna2TextBox(); // compat legacy

            this.pnlTop.SuspendLayout();
            this.pnlContenido.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();

            // ── pnlTop ──────────────────────────────────────────────────────
            this.pnlTop.BackColor = UiTheme.CardWhite;
            this.pnlTop.Controls.Add(this.lblTitulo);
            this.pnlTop.Controls.Add(this.btnCerrar);
            this.pnlTop.Dock = DockStyle.Top;
            this.pnlTop.Size = new Size(640, 70);

            // ── btnCerrar (oculto en .cs vía ModalHelper) ───────────────────
            this.btnCerrar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnCerrar.FillColor = Color.Transparent;
            this.btnCerrar.IconColor = Color.Gray;
            this.btnCerrar.Location = new Point(590, 10);
            this.btnCerrar.Size = new Size(40, 40);

            // ── pnlContenido ───────────────────────────────────────────────
            this.pnlContenido.AutoScroll = false;
            this.pnlContenido.BackColor = Color.White;
            this.pnlContenido.Controls.AddRange(new Control[]
            {
                this.lblNombre, this.txtNombre,
                this.lblEmail, this.txtEmail,
                this.lblTelefono, this.txtTelefono,
                this.lblRol, this.cboRol,
                this.lblDNI, this.txtDNI,
                this.lblUsername, this.txtUsername,
                this.lblPass, this.txtPass,
                this.lblConfirmar, this.txtConfirmar,
                this.chkEstado, this.lblEstadoCaption, this.lblEstadoHint
            });
            this.pnlContenido.Dock = DockStyle.Fill;
            this.pnlContenido.Size = new Size(640, 480);

            // ── Posiciones de los inputs ────────────────────────────────────
            this.txtNombre.Location    = new Point(30, 40);
            this.txtEmail.Location     = new Point(30, 117);
            this.txtTelefono.Location  = new Point(330, 117);
            this.cboRol.Location       = new Point(30, 194);
            this.cboRol.ItemHeight     = 39;
            this.txtDNI.Location       = new Point(330, 194);
            this.txtUsername.Location  = new Point(30, 271);
            this.txtPass.Location      = new Point(30, 348);
            this.txtConfirmar.Location = new Point(330, 348);

            // ── chkEstado (toggle inline) ───────────────────────────────────
            this.chkEstado.Checked = true;
            this.chkEstado.CheckedState.FillColor = UiTheme.CheckboxAccent;
            this.chkEstado.CheckedState.InnerColor = Color.White;
            this.chkEstado.UncheckedState.FillColor = Color.FromArgb(209, 213, 219);
            this.chkEstado.Location = new Point(30, 405);
            this.chkEstado.Size = new Size(45, 24);

            this.lblEstadoCaption.AutoSize = true;
            this.lblEstadoCaption.Font = UiTheme.ChipFont();
            this.lblEstadoCaption.ForeColor = UiTheme.TextPrimary;
            this.lblEstadoCaption.Location = new Point(75, 407);
            this.lblEstadoCaption.Text = "Usuario activo";

            // ── pnlFooter ───────────────────────────────────────────────────
            this.pnlFooter.BackColor = UiTheme.GhostWhite;
            this.pnlFooter.Controls.Add(this.btnGuardar);
            this.pnlFooter.Controls.Add(this.btnCancelar);
            this.pnlFooter.Controls.Add(this.btnEliminar);
            this.pnlFooter.Dock = DockStyle.Bottom;
            this.pnlFooter.Size = new Size(640, 90);

            this.btnGuardar.Anchor   = AnchorStyles.Top | AnchorStyles.Right;
            this.btnGuardar.Location = new Point(431, 18);

            this.btnCancelar.Anchor   = AnchorStyles.Top | AnchorStyles.Right;
            this.btnCancelar.Location = new Point(289, 18);

            this.btnEliminar.Location = new Point(24, 18);
            this.btnEliminar.Visible  = false;

            // ── txtApellido (oculto — compat legacy) ────────────────────────
            this.txtApellido.Visible = false;
            this.txtApellido.Name    = "txtApellido";

            // ── frmCargaUsuario ─────────────────────────────────────────────
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = UiTheme.GhostWhite;
            this.ClientSize = new Size(640, 640);
            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlTop);
            this.FormBorderStyle = FormBorderStyle.None;
            this.Name = "frmCargaUsuario";
            this.StartPosition = FormStartPosition.CenterParent;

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
        private System.Windows.Forms.Label lblNombre;
        private Guna.UI2.WinForms.Guna2TextBox txtNombre;
        private System.Windows.Forms.Label lblEmail;
        private Guna.UI2.WinForms.Guna2TextBox txtEmail;
        private System.Windows.Forms.Label lblTelefono;
        private Guna.UI2.WinForms.Guna2TextBox txtTelefono;
        private System.Windows.Forms.Label lblRol;
        private Guna.UI2.WinForms.Guna2ComboBox cboRol;
        private System.Windows.Forms.Label lblUsername;
        private Guna.UI2.WinForms.Guna2TextBox txtUsername;
        private System.Windows.Forms.Label lblPass;
        private Guna.UI2.WinForms.Guna2TextBox txtPass;
        private System.Windows.Forms.Label lblConfirmar;
        private Guna.UI2.WinForms.Guna2TextBox txtConfirmar;
        private Guna.UI2.WinForms.Guna2ToggleSwitch chkEstado;
        private System.Windows.Forms.Label lblEstadoCaption;
        private System.Windows.Forms.Label lblEstadoHint;
        private System.Windows.Forms.Panel pnlFooter;
        private Guna.UI2.WinForms.Guna2Button btnGuardar;
        private Guna.UI2.WinForms.Guna2Button btnCancelar;
        private Guna.UI2.WinForms.Guna2Button btnEliminar;
        private Guna.UI2.WinForms.Guna2TextBox txtApellido;
        private System.Windows.Forms.Label lblDNI;
        private Guna.UI2.WinForms.Guna2TextBox txtDNI;
    }
}
