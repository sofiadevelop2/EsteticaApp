using System.Drawing;
using System.Windows.Forms;
using CapaPresentacionUI.Common;

namespace CapaPresentacionUI
{
    partial class frmNuevoBloqueo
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
            pnlTop         = new Panel();
            lblTitulo      = LabelFactory.Title("Bloqueo Horario", new Point(24, 22));
            pnlContenido   = new Panel();
            lblMotivo      = LabelFactory.FieldLabel("Motivo / Etiqueta (opcional)", new Point(30, 20));
            txtMotivo      = InputFactory.TextBox("Ej: Capacitación interna, descanso, etc.", new Size(580, 45));
            lblProfesional = LabelFactory.FieldLabel("Profesional",            new Point(30, 107));
            cboProfesional = InputFactory.ComboBox(new Size(580, 45));
            lblInicio      = LabelFactory.FieldLabel("Fecha y hora de inicio *", new Point(30,  194));
            dtpInicio      = ConfigurarDateTimePickerCustom(new Point(30,  214));
            lblFin         = LabelFactory.FieldLabel("Fecha y hora de fin *",    new Point(330, 194));
            dtpFin         = ConfigurarDateTimePickerCustom(new Point(330, 214));
            chkRepetir     = new CheckBox();
            pnlFooter      = new Panel();
            btnCancelar    = new Guna.UI2.WinForms.Guna2Button();
            btnGuardar     = new Guna.UI2.WinForms.Guna2Button();
            btnEliminar    = new Guna.UI2.WinForms.Guna2Button();

            pnlTop.SuspendLayout();
            pnlContenido.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();

            // ── pnlTop ──────────────────────────────────────────────
            pnlTop.BackColor = UiTheme.CardWhite;
            pnlTop.Dock      = DockStyle.Top;
            pnlTop.Size      = new Size(640, 70);
            pnlTop.Controls.Add(lblTitulo);

            // ── pnlContenido ─────────────────────────────────────────
            pnlContenido.AutoScroll = true;
            pnlContenido.BackColor  = Color.White;
            pnlContenido.Dock       = DockStyle.Fill;
            pnlContenido.Controls.Add(lblMotivo);
            pnlContenido.Controls.Add(txtMotivo);
            pnlContenido.Controls.Add(lblProfesional);
            pnlContenido.Controls.Add(cboProfesional);
            pnlContenido.Controls.Add(lblInicio);
            pnlContenido.Controls.Add(dtpInicio);
            pnlContenido.Controls.Add(lblFin);
            pnlContenido.Controls.Add(dtpFin);
            pnlContenido.Controls.Add(chkRepetir);

            // Posiciones de inputs
            txtMotivo.Location      = new Point(30, 40);
            cboProfesional.Location = new Point(30, 127);

            // Checkbox repetir
            chkRepetir.AutoSize  = true;
            chkRepetir.Font      = new Font(UiTheme.FontFamily, 9.5F);
            chkRepetir.ForeColor = UiTheme.TextSecondary;
            chkRepetir.Location  = new Point(30, 284);
            chkRepetir.Text      = "Repetir bloqueo";

            // ── pnlFooter (Ghost + Primary vía UiButtonStyles) ──────
            pnlFooter.BackColor = UiTheme.GhostWhite;
            pnlFooter.Dock      = DockStyle.Bottom;
            pnlFooter.Size      = new Size(640, 80);
            pnlFooter.Controls.Add(btnCancelar);
            pnlFooter.Controls.Add(btnGuardar);
            pnlFooter.Controls.Add(btnEliminar);

            btnCancelar.Anchor       = AnchorStyles.Top | AnchorStyles.Left;
            btnCancelar.BorderRadius = 12;
            btnCancelar.Cursor       = Cursors.Hand;
            btnCancelar.Font         = UiTheme.ButtonFont();
            btnCancelar.Location     = new Point(24, 18);
            btnCancelar.Size         = new Size(120, 44);
            btnCancelar.Text         = "Cancelar";
            UiButtonStyles.Apply(btnCancelar, UiButtonKind.Ghost);

            btnGuardar.Anchor               = AnchorStyles.Top | AnchorStyles.Right;
            btnGuardar.BorderRadius         = 12;
            btnGuardar.FillColor            = UiTheme.ButtonPrimary;
            btnGuardar.HoverState.FillColor = UiTheme.AccentPrimaryHover;
            btnGuardar.Font                 = UiTheme.ButtonFont();
            btnGuardar.ForeColor            = UiTheme.ButtonPrimaryText;
            btnGuardar.Location             = new Point(426, 18);
            btnGuardar.Size                 = new Size(190, 44);
            btnGuardar.Text                 = "Guardar bloqueo";

            btnEliminar.Anchor       = AnchorStyles.Top | AnchorStyles.Left;
            btnEliminar.BorderRadius = 12;
            btnEliminar.Cursor       = Cursors.Hand;
            btnEliminar.Font         = UiTheme.ButtonFont();
            btnEliminar.Location     = new Point(160, 18);
            btnEliminar.Size         = new Size(120, 44);
            btnEliminar.Text         = "Eliminar";
            btnEliminar.Visible      = false;
            UiButtonStyles.Apply(btnEliminar, UiButtonKind.Danger);

            // ── frmNuevoBloqueo ──────────────────────────────────────
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode       = AutoScaleMode.Font;
            ClientSize          = new Size(640, 520);
            Controls.Add(pnlContenido);
            Controls.Add(pnlFooter);
            Controls.Add(pnlTop);
            FormBorderStyle = FormBorderStyle.None;
            Name            = "frmNuevoBloqueo";
            StartPosition   = FormStartPosition.CenterParent;

            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlContenido.ResumeLayout(false);
            pnlContenido.PerformLayout();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        /// <summary>DateTimePicker con formato custom "dd/MM/yyyy   HH:mm" y spinner ShowUpDown (inicio/fin de bloqueo).</summary>
        private static Guna.UI2.WinForms.Guna2DateTimePicker ConfigurarDateTimePickerCustom(Point location)
        {
            return new Guna.UI2.WinForms.Guna2DateTimePicker
            {
                BorderRadius = 10,
                FillColor    = UiTheme.InputFill,
                Font         = new Font("Segoe UI", 10F),
                Format       = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy   HH:mm",
                Location     = location,
                ShowUpDown   = true,
                Size         = new Size(280, 45)
            };
        }

        #endregion

        private Panel                                pnlTop;
        private Label                                lblTitulo;
        private Panel                                pnlContenido;
        private Label                                lblMotivo;
        private Guna.UI2.WinForms.Guna2TextBox     txtMotivo;
        private Label                                lblProfesional;
        private Guna.UI2.WinForms.Guna2ComboBox    cboProfesional;
        private Label                                lblInicio;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpInicio;
        private Label                                lblFin;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpFin;
        private CheckBox                             chkRepetir;
        private Panel                                pnlFooter;
        private Guna.UI2.WinForms.Guna2Button      btnCancelar;
        private Guna.UI2.WinForms.Guna2Button      btnGuardar;
        private Guna.UI2.WinForms.Guna2Button      btnEliminar;
    }
}
