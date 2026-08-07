using CapaPresentacionUI.Common;

namespace CapaPresentacionUI
{
    partial class frmRegistrarPago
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
            pnlMain          = new Guna.UI2.WinForms.Guna2Panel();
            btnCerrarX       = new Guna.UI2.WinForms.Guna2ControlBox();
            lblTitulo        = new Label();
            lblSaldo         = new Label();
            lblMontoLabel    = LabelFactory.FieldLabel("MONTO A ABONAR ($)", new Point(30, 96));
            txtMonto         = new Guna.UI2.WinForms.Guna2TextBox();
            lblMetodoLabel   = LabelFactory.FieldLabel("MÉTODO DE PAGO", new Point(30, 180));
            btnEfectivo      = new Guna.UI2.WinForms.Guna2Button();
            btnDebito        = new Guna.UI2.WinForms.Guna2Button();
            btnCredito       = new Guna.UI2.WinForms.Guna2Button();
            btnTransferencia = new Guna.UI2.WinForms.Guna2Button();
            btnCancelar      = new Guna.UI2.WinForms.Guna2Button();
            btnRegistrar     = ButtonFactory.Primary("Registrar Pago", new Size(170, 46));

            pnlMain.SuspendLayout();
            SuspendLayout();

            // ── pnlMain (card único, sin header/footer separados) ────────────
            pnlMain.BorderRadius = 18;
            pnlMain.FillColor    = Color.White;
            pnlMain.Dock         = DockStyle.Fill;
            pnlMain.Controls.AddRange(new Control[]
            {
                btnCerrarX, lblTitulo, lblSaldo,
                lblMontoLabel, txtMonto,
                lblMetodoLabel, btnEfectivo, btnDebito, btnCredito, btnTransferencia,
                btnCancelar, btnRegistrar
            });

            // ── Header (título 16F + saldo pendiente rojo + X) ───────────────
            btnCerrarX.Anchor   = AnchorStyles.Top | AnchorStyles.Right;
            btnCerrarX.Location = new Point(354, 12);
            btnCerrarX.Size     = new Size(30, 30);

            // Título custom 16F (no 17F del Title estándar — modal compacto)
            lblTitulo.AutoSize  = true;
            lblTitulo.Font      = new Font(UiTheme.FontFamily, 16F, FontStyle.Bold);
            lblTitulo.ForeColor = UiTheme.TextPrimary;
            lblTitulo.Location  = new Point(30, 24);
            lblTitulo.Text      = "Registrar Pago";

            // Saldo pendiente — color rojo (alerta)
            lblSaldo.AutoSize  = true;
            lblSaldo.Font      = new Font(UiTheme.FontFamily, 9.5F);
            lblSaldo.ForeColor = Color.FromArgb(220, 38, 38);
            lblSaldo.Location  = new Point(30, 58);
            lblSaldo.Text      = "Saldo pendiente: $0";

            // ── Monto a abonar (input grande) ────────────────────────────────
            txtMonto.BorderRadius             = 10;
            txtMonto.BorderColor              = UiTheme.AliceBlue;
            txtMonto.BorderThickness          = 1;
            txtMonto.FillColor                = Color.White;
            txtMonto.FocusedState.BorderColor = UiTheme.Strawberry;
            txtMonto.Font                     = new Font(UiTheme.FontFamily, 14F, FontStyle.Bold);
            txtMonto.ForeColor                = UiTheme.TextPrimary;
            txtMonto.Location                 = new Point(30, 118);
            txtMonto.Size                     = new Size(330, 48);
            txtMonto.PlaceholderText          = "0";

            // ── Botones de método de pago (grid 2×2) ─────────────────────────
            ConfigurarBotonMetodo(btnEfectivo,      "Efectivo",       new Point(30, 202),  new Size(152, 44));
            ConfigurarBotonMetodo(btnDebito,        "Tarjeta Débito", new Point(190, 202), new Size(170, 44));
            ConfigurarBotonMetodo(btnCredito,       "Crédito",        new Point(30, 254),  new Size(152, 44));
            ConfigurarBotonMetodo(btnTransferencia, "Transferencia",  new Point(190, 254), new Size(170, 44));

            // ── Footer (Cancelar outline + Registrar primary) ────────────────
            btnCancelar.BorderRadius = 10;
            btnCancelar.FillColor    = Color.FromArgb(243, 244, 246);
            btnCancelar.Font         = UiTheme.ButtonFont();
            btnCancelar.ForeColor    = UiTheme.TextSecondary;
            btnCancelar.Location     = new Point(30, 318);
            btnCancelar.Size         = new Size(150, 46);
            btnCancelar.Text         = "Cancelar";
            btnCancelar.Cursor       = Cursors.Hand;

            btnRegistrar.BorderRadius = 10;
            btnRegistrar.Location     = new Point(190, 318);

            // ── Form ─────────────────────────────────────────────────────────
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode       = AutoScaleMode.Font;
            BackColor           = Color.White;
            ClientSize          = new Size(390, 382);
            Controls.Add(pnlMain);
            Font                = UiTheme.BodyFont();
            FormBorderStyle     = FormBorderStyle.None;
            StartPosition       = FormStartPosition.CenterParent;
            Name                = "frmRegistrarPago";
            Text                = "Registrar Pago";

            pnlMain.ResumeLayout(false);
            pnlMain.PerformLayout();
            ResumeLayout(false);
        }

        /// <summary>Botón de método de pago (gris claro con icono — se resalta al seleccionar desde .cs).</summary>
        private static void ConfigurarBotonMetodo(Guna.UI2.WinForms.Guna2Button btn, string text, Point location, Size size)
        {
            btn.BorderRadius = 10;
            btn.FillColor    = Color.FromArgb(246, 247, 249);
            btn.Font         = new Font(UiTheme.FontFamily, 9F, FontStyle.Bold);
            btn.ForeColor    = UiTheme.TextSecondary;
            btn.Location     = location;
            btn.Size         = size;
            btn.Text         = text;
            btn.Cursor       = Cursors.Hand;
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel       pnlMain;
        private Guna.UI2.WinForms.Guna2ControlBox  btnCerrarX;
        private System.Windows.Forms.Label         lblTitulo;
        private System.Windows.Forms.Label         lblSaldo;
        private System.Windows.Forms.Label         lblMontoLabel;
        private Guna.UI2.WinForms.Guna2TextBox     txtMonto;
        private System.Windows.Forms.Label         lblMetodoLabel;
        private Guna.UI2.WinForms.Guna2Button      btnEfectivo;
        private Guna.UI2.WinForms.Guna2Button      btnDebito;
        private Guna.UI2.WinForms.Guna2Button      btnCredito;
        private Guna.UI2.WinForms.Guna2Button      btnTransferencia;
        private Guna.UI2.WinForms.Guna2Button      btnCancelar;
        private Guna.UI2.WinForms.Guna2Button      btnRegistrar;
    }
}
