using System.Drawing;
using System.Windows.Forms;
using CapaPresentacionUI.Common;

namespace CapaPresentacionUI
{
    partial class frmCargaProfesional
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
            pnlTop            = new Panel();
            lblTitulo         = LabelFactory.Title("Nuevo Profesional", new Point(24, 22));
            btnCerrar         = new Guna.UI2.WinForms.Guna2ControlBox();
            pnlContenido      = new Panel();
            label1            = LabelFactory.FieldLabel("Nombre completo *", new Point(30,  20));
            txtNombre         = InputFactory.TextBox("Ej: María García",     new Size(580, 45));
            label3            = LabelFactory.FieldLabel("Email",             new Point(30,  105));
            txtEmail          = InputFactory.TextBox("correo@ejemplo.com",   new Size(580, 45));
            label4            = LabelFactory.FieldLabel("Telefono",          new Point(30,  190));
            txtTelefono       = InputFactory.TextBox("Ej: 11-5555-0101",     new Size(280, 45));
            label5            = LabelFactory.FieldLabel("DNI",               new Point(330, 190));
            txtDNI             = InputFactory.TextBox("Ej: 32.123.456",       new Size(280, 45));
            label6            = LabelFactory.FieldLabel("Matricula",         new Point(30,  275));
            txtMatricula      = InputFactory.TextBox("Ej: MP 12345",         new Size(280, 45));
            labelUsuario      = LabelFactory.FieldLabel("Usuario del sistema (opcional)", new Point(30, 360));
            cboUsuario        = new Guna.UI2.WinForms.Guna2ComboBox();
            label7            = LabelFactory.FieldLabel("Especialidades",    new Point(30,  445));
            flpEspecialidades = new FlowLayoutPanel();
            chkEstado         = new Guna.UI2.WinForms.Guna2ToggleSwitch();
            lblEstado         = new Label();
            lblEstadoHint     = new Label();
            pnlFooter         = new Panel();
            btnEliminar       = ButtonFactory.Danger("Eliminar", new Size(118, 44));
            btnGuardar        = new Guna.UI2.WinForms.Guna2Button();
            btnCancelar       = new Guna.UI2.WinForms.Guna2Button();

            pnlTop.SuspendLayout();
            pnlContenido.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();

            // ── pnlTop ──────────────────────────────────────────────
            pnlTop.BackColor = UiTheme.CardWhite;
            pnlTop.Dock      = DockStyle.Top;
            pnlTop.Size      = new Size(640, 70);
            pnlTop.Controls.Add(lblTitulo);
            pnlTop.Controls.Add(btnCerrar);

            btnCerrar.Anchor    = AnchorStyles.Top | AnchorStyles.Right;
            btnCerrar.FillColor = Color.Transparent;
            btnCerrar.IconColor = Color.Gray;
            btnCerrar.Location  = new Point(590, 10);
            btnCerrar.Size      = new Size(40, 40);

            // ── pnlContenido ────────────────────────────────────────
            pnlContenido.AutoScroll = true;
            pnlContenido.BackColor  = Color.White;
            pnlContenido.Dock       = DockStyle.Fill;
            pnlContenido.Controls.Add(label1);
            pnlContenido.Controls.Add(txtNombre);
            pnlContenido.Controls.Add(label3);
            pnlContenido.Controls.Add(txtEmail);
            pnlContenido.Controls.Add(label4);
            pnlContenido.Controls.Add(txtTelefono);
            pnlContenido.Controls.Add(label5);
            pnlContenido.Controls.Add(txtDNI);
            pnlContenido.Controls.Add(label6);
            pnlContenido.Controls.Add(txtMatricula);
            pnlContenido.Controls.Add(labelUsuario);
            pnlContenido.Controls.Add(cboUsuario);
            pnlContenido.Controls.Add(label7);
            pnlContenido.Controls.Add(flpEspecialidades);
            pnlContenido.Controls.Add(chkEstado);
            pnlContenido.Controls.Add(lblEstado);
            pnlContenido.Controls.Add(lblEstadoHint);

            // Posiciones de los inputs (las factories no las traen)
            txtNombre.Location    = new Point(30,  40);
            txtEmail.Location     = new Point(30,  125);
            txtTelefono.Location  = new Point(30,  210);
            txtDNI.Location       = new Point(330, 210);
            txtMatricula.Location = new Point(30,  295);

            // Usuario combo
            cboUsuario.Location        = new Point(30, 380);
            cboUsuario.Size            = new Size(280, 45);
            cboUsuario.BorderRadius    = 8;
            cboUsuario.BorderColor     = UiTheme.BorderLight;
            cboUsuario.BorderThickness = 1;
            cboUsuario.FillColor       = Color.White;
            cboUsuario.FocusedState.BorderColor = UiTheme.FocusBorder;
            cboUsuario.Font            = new Font(UiTheme.FontFamily, 9.5F);
            cboUsuario.ForeColor       = UiTheme.TextPrimary;
            cboUsuario.DropDownStyle   = ComboBoxStyle.DropDownList;

            // Especialidades flow
            flpEspecialidades.Location = new Point(30, 465);
            flpEspecialidades.Size     = new Size(580, 50);
            flpEspecialidades.WrapContents = true;

            // Toggle estado + labels
            chkEstado.Checked = true;
            chkEstado.CheckedState.FillColor   = UiTheme.CheckboxAccent;
            chkEstado.CheckedState.InnerColor  = Color.White;
            chkEstado.UncheckedState.FillColor = Color.FromArgb(224, 224, 224);
            chkEstado.Location = new Point(350, 392);
            chkEstado.Size     = new Size(35, 20);

            lblEstado.AutoSize = true;
            lblEstado.Font     = new Font("Segoe UI", 9F);
            lblEstado.Location = new Point(395, 393);
            lblEstado.Text     = "Profesional activo";

            lblEstadoHint.AutoSize  = true;
            lblEstadoHint.Font      = new Font("Segoe UI", 8.5F);
            lblEstadoHint.ForeColor = Color.FromArgb(170, 153, 145);
            lblEstadoHint.Location  = new Point(350, 417);
            lblEstadoHint.Text      = "Controla si el profesional aparece disponible.";

            // ── pnlFooter ───────────────────────────────────────────
            pnlFooter.BackColor = UiTheme.GhostWhite;
            pnlFooter.Dock      = DockStyle.Bottom;
            pnlFooter.Size      = new Size(640, 90);
            pnlFooter.Controls.Add(btnEliminar);
            pnlFooter.Controls.Add(btnGuardar);
            pnlFooter.Controls.Add(btnCancelar);

            // btnEliminar (Danger outline, igual al resto de modales)
            btnEliminar.Location        = new Point(24, 18);
            btnEliminar.Visible         = false;
            btnEliminar.Click          += btnEliminar_Click;

            // btnGuardar (Primary)
            btnGuardar.Anchor               = AnchorStyles.Top | AnchorStyles.Right;
            btnGuardar.BorderRadius         = 12;
            btnGuardar.FillColor            = UiTheme.ButtonPrimary;
            btnGuardar.HoverState.FillColor = UiTheme.AccentPrimaryHover;
            btnGuardar.Font                 = UiTheme.ButtonFont();
            btnGuardar.ForeColor            = UiTheme.ButtonPrimaryText;
            btnGuardar.Location             = new Point(431, 18);
            btnGuardar.Size                 = new Size(185, 44);
            btnGuardar.Text                 = "Crear profesional";
            btnGuardar.Click               += btnGuardar_Click;

            // btnCancelar (Ghost outline)
            btnCancelar.Anchor          = AnchorStyles.Top | AnchorStyles.Right;
            btnCancelar.BorderColor     = UiTheme.ButtonOutlineBorder;
            btnCancelar.BorderRadius    = 12;
            btnCancelar.BorderThickness = 1;
            btnCancelar.Cursor          = Cursors.Hand;
            btnCancelar.FillColor       = UiTheme.ButtonOutlineFill;
            btnCancelar.Font            = UiTheme.ButtonFont();
            btnCancelar.ForeColor       = UiTheme.ButtonSecondaryFg;
            btnCancelar.Location        = new Point(289, 18);
            btnCancelar.Size            = new Size(126, 44);
            btnCancelar.Text            = "Cancelar";

            // ── frmCargaProfesional ─────────────────────────────────
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode       = AutoScaleMode.Font;
            ClientSize          = new Size(640, 675);
            Controls.Add(pnlContenido);
            Controls.Add(pnlFooter);
            Controls.Add(pnlTop);
            FormBorderStyle = FormBorderStyle.None;
            Name            = "frmCargaProfesional";
            StartPosition   = FormStartPosition.CenterParent;
            Load           += frmCargaProfesional_Load;

            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlContenido.ResumeLayout(false);
            pnlContenido.PerformLayout();
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel                                pnlTop;
        private Label                                lblTitulo;
        private Guna.UI2.WinForms.Guna2ControlBox  btnCerrar;
        private Panel                                pnlContenido;
        private Label                                label1;
        private Guna.UI2.WinForms.Guna2TextBox     txtNombre;
        private Label                                label3;
        private Guna.UI2.WinForms.Guna2TextBox     txtEmail;
        private Label                                label4;
        private Guna.UI2.WinForms.Guna2TextBox     txtTelefono;
        private Label                                label5;
        private Guna.UI2.WinForms.Guna2TextBox     txtDNI;
        private Label                                label6;
        private Guna.UI2.WinForms.Guna2TextBox     txtMatricula;
        private Label                                labelUsuario;
        private Guna.UI2.WinForms.Guna2ComboBox    cboUsuario;
        private Label                                label7;
        private FlowLayoutPanel                      flpEspecialidades;
        private Guna.UI2.WinForms.Guna2ToggleSwitch chkEstado;
        private Label                                lblEstado;
        private Label                                lblEstadoHint;
        private Panel                                pnlFooter;
        private Guna.UI2.WinForms.Guna2Button      btnEliminar;
        private Guna.UI2.WinForms.Guna2Button      btnGuardar;
        private Guna.UI2.WinForms.Guna2Button      btnCancelar;
    }
}
