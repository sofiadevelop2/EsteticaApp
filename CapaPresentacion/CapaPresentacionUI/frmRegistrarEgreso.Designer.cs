using System.Drawing;
using System.Windows.Forms;
using CapaPresentacionUI.Common;

namespace CapaPresentacionUI
{
    partial class frmRegistrarEgreso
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
            pnlTop        = new Panel();
            lblTitulo     = LabelFactory.Title("Registrar Egreso", new Point(24, 22));
            btnCerrarX    = new Guna.UI2.WinForms.Guna2ControlBox();
            pnlContenido  = new Panel();
            lblMonto      = LabelFactory.FieldLabel("Monto ($)", new Point(30, 22));
            txtMonto      = new Guna.UI2.WinForms.Guna2TextBox();
            lblMetodo     = LabelFactory.FieldLabel("Método de Pago", new Point(30, 118));
            cmbMetodoPago = InputFactory.ComboBox(new Size(460, 44));
            lblDetalle    = LabelFactory.FieldLabel("Detalle / Motivo", new Point(30, 206));
            txtDetalle    = InputFactory.TextBox("Descripción del gasto...", new Size(460, 110), multiline: true);
            pnlFooter     = new Panel();
            btnCancelar   = new Guna.UI2.WinForms.Guna2Button();
            btnGuardar    = new Guna.UI2.WinForms.Guna2Button();

            pnlTop.SuspendLayout();
            pnlContenido.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();

            // ── pnlTop ───────────────────────────────────────────────────────
            pnlTop.BackColor = UiTheme.CardWhite;
            pnlTop.Dock      = DockStyle.Top;
            pnlTop.Height    = 70;
            pnlTop.Controls.Add(btnCerrarX);
            pnlTop.Controls.Add(lblTitulo);
            pnlTop.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = UiTheme.BorderLight });

            btnCerrarX.Anchor    = AnchorStyles.Top | AnchorStyles.Right;
            btnCerrarX.FillColor = Color.Transparent;
            btnCerrarX.IconColor = Color.Gray;
            btnCerrarX.Location  = new Point(470, 15);
            btnCerrarX.Size      = new Size(40, 40);

            // ── pnlContenido (monto + método + detalle) ──────────────────────
            pnlContenido.BackColor = Color.White;
            pnlContenido.Dock      = DockStyle.Fill;
            pnlContenido.Controls.Add(lblMonto);
            pnlContenido.Controls.Add(txtMonto);
            pnlContenido.Controls.Add(lblMetodo);
            pnlContenido.Controls.Add(cmbMetodoPago);
            pnlContenido.Controls.Add(lblDetalle);
            pnlContenido.Controls.Add(txtDetalle);

            // Monto grande centrado — custom
            txtMonto.BorderRadius             = 10;
            txtMonto.BorderColor              = UiTheme.BorderLight;
            txtMonto.BorderThickness          = 1;
            txtMonto.FillColor                = UiTheme.InputFill;
            txtMonto.Font                     = new Font(UiTheme.FontFamily, 15F, FontStyle.Bold);
            txtMonto.ForeColor                = UiTheme.TextPrimary;
            txtMonto.FocusedState.BorderColor = UiTheme.FocusBorder;
            txtMonto.Location                 = new Point(30, 44);
            txtMonto.PlaceholderText          = "0,00";
            txtMonto.Size                     = new Size(460, 52);
            txtMonto.TextAlign                = HorizontalAlignment.Center;

            // ComboBox método de pago
            cmbMetodoPago.FillColor    = UiTheme.InputFill;
            cmbMetodoPago.BorderColor  = UiTheme.BorderLight;
            cmbMetodoPago.ItemHeight   = 30;
            cmbMetodoPago.Location     = new Point(30, 140);
            cmbMetodoPago.Items.AddRange(new object[] { "Efectivo", "Transferencia", "Tarjeta Débito", "Tarjeta Crédito" });
            cmbMetodoPago.SelectedIndex = 0;

            // Detalle multiline
            txtDetalle.Location = new Point(30, 228);

            // ── pnlFooter (Ghost + Danger vía UiButtonStyles) ────────────────
            pnlFooter.BackColor = UiTheme.GhostWhite;
            pnlFooter.Dock      = DockStyle.Bottom;
            pnlFooter.Height    = 90;
            pnlFooter.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 1, BackColor = UiTheme.BorderLight });
            pnlFooter.Controls.Add(btnGuardar);
            pnlFooter.Controls.Add(btnCancelar);

            btnCancelar.Anchor       = AnchorStyles.Top | AnchorStyles.Right;
            btnCancelar.BorderRadius = 12;
            btnCancelar.Cursor       = Cursors.Hand;
            btnCancelar.Font         = UiTheme.ButtonFont();
            btnCancelar.Location     = new Point(177, 23);
            btnCancelar.Size         = new Size(126, 44);
            btnCancelar.Text         = "Cancelar";
            UiButtonStyles.Apply(btnCancelar, UiButtonKind.Ghost);

            btnGuardar.Anchor                   = AnchorStyles.Top | AnchorStyles.Right;
            btnGuardar.BorderRadius             = 12;
            btnGuardar.Cursor                   = Cursors.Hand;
            btnGuardar.Font                     = UiTheme.ButtonFont();
            btnGuardar.Location                 = new Point(311, 23);
            btnGuardar.ShadowDecoration.Enabled = true;
            btnGuardar.ShadowDecoration.Depth   = 4;
            btnGuardar.Size                     = new Size(185, 44);
            btnGuardar.Text                     = "Registrar Egreso";
            UiButtonStyles.Apply(btnGuardar, UiButtonKind.Danger);

            // ── Form ─────────────────────────────────────────────────────────
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode       = AutoScaleMode.Font;
            ClientSize          = new Size(520, 520);
            Controls.Add(pnlContenido);
            Controls.Add(pnlFooter);
            Controls.Add(pnlTop);
            FormBorderStyle = FormBorderStyle.None;
            Name            = "frmRegistrarEgreso";
            StartPosition   = FormStartPosition.CenterParent;

            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlContenido.ResumeLayout(false);
            pnlContenido.PerformLayout();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel                              pnlTop;
        private Label                              lblTitulo;
        private Guna.UI2.WinForms.Guna2ControlBox btnCerrarX;
        private Panel                              pnlContenido;
        private Label                              lblMonto;
        private Guna.UI2.WinForms.Guna2TextBox    txtMonto;
        private Label                              lblMetodo;
        private Guna.UI2.WinForms.Guna2ComboBox   cmbMetodoPago;
        private Label                              lblDetalle;
        private Guna.UI2.WinForms.Guna2TextBox    txtDetalle;
        private Panel                              pnlFooter;
        private Guna.UI2.WinForms.Guna2Button     btnCancelar;
        private Guna.UI2.WinForms.Guna2Button     btnGuardar;
    }
}
