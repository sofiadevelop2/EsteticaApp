using System.Drawing;
using System.Windows.Forms;
using CapaPresentacionUI.Common;
using Guna.UI2.WinForms;

namespace CapaPresentacionUI
{
    partial class frmNuevaReserva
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
            pnlEstadoBtn    = new Panel();
            lblEstadoDot    = new Label();
            lblEstadoNombre = new Label();
            lblEstadoFlecha = new Label();
            pnlContenido   = new Panel();
            label4         = LabelFactory.FieldLabel("Fecha *",       new Point(30,  18));
            dtpFecha       = InputFactory.DateTimePicker(new Size(280, 45));
            label5         = LabelFactory.FieldLabel("Hora *",        new Point(330, 18));
            dtpHora        = InputFactory.DateTimePicker(new Size(280, 45));
            label1         = LabelFactory.FieldLabel("Cliente *",     new Point(30,  103));
            txtCliente     = InputFactory.TextBox("Buscar cliente...", new Size(435, 45));
            btnNuevoCliente = new Guna2Button();
            label3         = LabelFactory.FieldLabel("Profesional *", new Point(30,  188));
            cboProfesional = InputFactory.ComboBox(new Size(580, 45));
            label2         = LabelFactory.FieldLabel("Servicio *",    new Point(30,  273));
            cboServicio    = InputFactory.ComboBox(new Size(430, 45));
            txtPrecio      = InputFactory.TextBox("", new Size(130, 45));
            btnEliminar    = new Guna2Button();
            btnCobrar      = new Guna2Button();
            btnAgregarOtra = new Guna2Button();
            txtTelefono    = new Guna2TextBox();
            pnlFooter      = new Panel();
            btnCancelar    = new Guna2Button();
            btnGuardar     = new Guna2Button();

            pnlTop.SuspendLayout();
            pnlEstadoBtn.SuspendLayout();
            pnlContenido.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();

            // ── pnlTop ──────────────────────────────────────────────────
            pnlTop.BackColor = UiTheme.CardWhite;
            pnlTop.Dock      = DockStyle.Top;
            pnlTop.Size      = new Size(640, 82);
            pnlTop.Controls.Add(lblTitulo);
            pnlTop.Controls.Add(lblSubtitulo);
            pnlTop.Controls.Add(pnlEstadoBtn);

            // Título custom 16F (no 17F del Title estándar — header compacto)
            lblTitulo.AutoSize  = true;
            lblTitulo.Font      = new Font(UiTheme.FontFamily, 16F, FontStyle.Bold);
            lblTitulo.ForeColor = UiTheme.TextPrimary;
            lblTitulo.Location  = new Point(24, 14);
            lblTitulo.Text      = "Nueva Cita";

            lblSubtitulo.AutoSize  = true;
            lblSubtitulo.Font      = new Font(UiTheme.FontFamily, 9.5F, FontStyle.Italic);
            lblSubtitulo.ForeColor = UiTheme.AccentPrimary;
            lblSubtitulo.Location  = new Point(26, 50);
            lblSubtitulo.Text      = "";

            // pnlEstadoBtn — chip de estado en extremo derecho del header
            pnlEstadoBtn.Anchor      = AnchorStyles.Top | AnchorStyles.Right;
            pnlEstadoBtn.BackColor   = Color.FromArgb(240, 245, 255);
            pnlEstadoBtn.BorderStyle = BorderStyle.None;
            pnlEstadoBtn.Cursor      = Cursors.Hand;
            pnlEstadoBtn.Location    = new Point(456, 22);
            pnlEstadoBtn.Size        = new Size(168, 36);
            pnlEstadoBtn.Visible     = false;
            pnlEstadoBtn.Controls.Add(lblEstadoDot);
            pnlEstadoBtn.Controls.Add(lblEstadoNombre);
            pnlEstadoBtn.Controls.Add(lblEstadoFlecha);
            pnlEstadoBtn.Paint += PnlEstadoBtn_Paint;
            pnlEstadoBtn.Click += PnlEstadoBtn_Click;

            lblEstadoDot.AutoSize  = true;
            lblEstadoDot.Font      = new Font("Segoe UI", 11F);
            lblEstadoDot.ForeColor = Color.FromArgb(59, 130, 246);
            lblEstadoDot.Location  = new Point(12, 8);
            lblEstadoDot.Text      = "●";
            lblEstadoDot.Click    += PnlEstadoBtn_Click;

            lblEstadoNombre.AutoSize  = true;
            lblEstadoNombre.Font      = new Font(UiTheme.FontFamily, 9F, FontStyle.Bold);
            lblEstadoNombre.ForeColor = Color.FromArgb(30, 64, 175);
            lblEstadoNombre.Location  = new Point(30, 10);
            lblEstadoNombre.Text      = "Pendiente";
            lblEstadoNombre.Click    += PnlEstadoBtn_Click;

            lblEstadoFlecha.AutoSize  = true;
            lblEstadoFlecha.Font      = new Font("Segoe UI", 8F);
            lblEstadoFlecha.ForeColor = Color.FromArgb(107, 114, 128);
            lblEstadoFlecha.Location  = new Point(144, 12);
            lblEstadoFlecha.Text      = "∨";
            lblEstadoFlecha.Click    += PnlEstadoBtn_Click;

            // ── pnlContenido (campos del formulario) ─────────────────────
            pnlContenido.AutoScroll = true;
            pnlContenido.BackColor  = Color.White;
            pnlContenido.Dock       = DockStyle.Fill;
            pnlContenido.Controls.Add(label4);
            pnlContenido.Controls.Add(dtpFecha);
            pnlContenido.Controls.Add(label5);
            pnlContenido.Controls.Add(dtpHora);
            pnlContenido.Controls.Add(label1);
            pnlContenido.Controls.Add(txtCliente);
            pnlContenido.Controls.Add(btnNuevoCliente);
            pnlContenido.Controls.Add(label3);
            pnlContenido.Controls.Add(cboProfesional);
            pnlContenido.Controls.Add(label2);
            pnlContenido.Controls.Add(cboServicio);
            pnlContenido.Controls.Add(txtPrecio);
            pnlContenido.Controls.Add(btnEliminar);
            pnlContenido.Controls.Add(btnCobrar);
            pnlContenido.Controls.Add(btnAgregarOtra);
            pnlContenido.Controls.Add(txtTelefono);

            // Posiciones de inputs (las factories no las traen)
            dtpFecha.Location  = new Point(30,  38);
            dtpFecha.Format    = DateTimePickerFormat.Long;
            dtpHora.Location   = new Point(330, 38);
            dtpHora.Format     = DateTimePickerFormat.Time;
            dtpHora.ShowUpDown = true;
            txtCliente.Location = new Point(30, 123);
            cboProfesional.Location = new Point(30, 208);
            cboServicio.Location    = new Point(30, 293);
            txtPrecio.Location  = new Point(480, 293);
            txtPrecio.ReadOnly  = true;

            // Botón + Nuevo cliente — Neutral
            btnNuevoCliente.Location = new Point(474, 123);
            btnNuevoCliente.Size     = new Size(136, 45);
            btnNuevoCliente.Cursor   = Cursors.Hand;
            btnNuevoCliente.Text     = "+ Nuevo cliente";
            UiButtonStyles.Apply(btnNuevoCliente, UiButtonKind.Neutral);

            // Acciones secundarias (visibles solo en modo edición)
            btnEliminar.Location = new Point(30, 358);
            btnEliminar.Size     = new Size(120, 38);
            btnEliminar.Cursor   = Cursors.Hand;
            btnEliminar.Text     = "Eliminar";
            btnEliminar.Visible  = false;
            UiButtonStyles.Apply(btnEliminar, UiButtonKind.Danger);

            btnCobrar.Location = new Point(158, 358);
            btnCobrar.Size     = new Size(166, 38);
            btnCobrar.Cursor   = Cursors.Hand;
            btnCobrar.Text     = "Cobrar";
            btnCobrar.Visible  = false;
            UiButtonStyles.Apply(btnCobrar, UiButtonKind.Primary);

            btnAgregarOtra.Location = new Point(332, 358);
            btnAgregarOtra.Size     = new Size(196, 38);
            btnAgregarOtra.Cursor   = Cursors.Hand;
            btnAgregarOtra.Text     = "Agregar otra reserva";
            UiButtonStyles.Apply(btnAgregarOtra, UiButtonKind.Neutral);

            // txtTelefono — control fantasma (solo para código)
            txtTelefono.Location = new Point(-200, -200);
            txtTelefono.ReadOnly = true;
            txtTelefono.Size     = new Size(10, 10);
            txtTelefono.Visible  = false;

            // ── pnlFooter — Cancelar + Guardar ───────────────────────────
            pnlFooter.BackColor = UiTheme.GhostWhite;
            pnlFooter.Dock      = DockStyle.Bottom;
            pnlFooter.Size      = new Size(640, 74);
            pnlFooter.Controls.Add(btnCancelar);
            pnlFooter.Controls.Add(btnGuardar);

            btnCancelar.Anchor   = AnchorStyles.Top | AnchorStyles.Left;
            btnCancelar.Cursor   = Cursors.Hand;
            btnCancelar.Location = new Point(24, 16);
            btnCancelar.Size     = new Size(120, 44);
            btnCancelar.Text     = "Cancelar";
            UiButtonStyles.Apply(btnCancelar, UiButtonKind.Ghost);

            btnGuardar.Anchor   = AnchorStyles.Top | AnchorStyles.Right;
            btnGuardar.Cursor   = Cursors.Hand;
            btnGuardar.Location = new Point(426, 16);
            btnGuardar.Size     = new Size(190, 44);
            btnGuardar.Text     = "Guardar reserva";
            UiButtonStyles.Apply(btnGuardar, UiButtonKind.Primary);

            // ── frmNuevaReserva ──────────────────────────────────────────
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode       = AutoScaleMode.Font;
            ClientSize          = new Size(640, 568);
            Controls.Add(pnlContenido);
            Controls.Add(pnlFooter);
            Controls.Add(pnlTop);
            FormBorderStyle = FormBorderStyle.None;
            Name            = "frmNuevaReserva";
            StartPosition   = FormStartPosition.CenterParent;

            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlEstadoBtn.ResumeLayout(false);
            pnlEstadoBtn.PerformLayout();
            pnlContenido.ResumeLayout(false);
            pnlContenido.PerformLayout();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel            pnlTop;
        private Label            lblTitulo;
        private Label            lblSubtitulo;
        private Panel            pnlEstadoBtn;
        private Label            lblEstadoDot;
        private Label            lblEstadoNombre;
        private Label            lblEstadoFlecha;
        private Panel            pnlContenido;
        private Label            label4;
        private Guna2DateTimePicker dtpFecha;
        private Label            label5;
        private Guna2DateTimePicker dtpHora;
        private Label            label1;
        private Guna2TextBox     txtCliente;
        private Guna2Button      btnNuevoCliente;
        private Label            label3;
        private Guna2ComboBox    cboProfesional;
        private Label            label2;
        private Guna2ComboBox    cboServicio;
        private Guna2TextBox     txtPrecio;
        private Guna2Button      btnEliminar;
        private Guna2Button      btnCobrar;
        private Guna2Button      btnAgregarOtra;
        private Guna2TextBox     txtTelefono;
        private Panel            pnlFooter;
        private Guna2Button      btnCancelar;
        private Guna2Button      btnGuardar;
    }
}
