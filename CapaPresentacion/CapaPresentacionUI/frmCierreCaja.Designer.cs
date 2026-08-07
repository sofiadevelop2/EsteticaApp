using System.Drawing;
using System.Windows.Forms;
using CapaPresentacionUI.Common;

namespace CapaPresentacionUI
{
    partial class frmCierreCaja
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
            pnlTop           = new Panel();
            lblTitulo        = LabelFactory.Title("Arqueo de Caja", new Point(24, 14));
            lblSubtitulo     = new Label();
            btnCerrarX       = new Guna.UI2.WinForms.Guna2ControlBox();
            pnlContenido     = new Panel();
            pnlResumen       = new Panel();
            pnlCards         = new Panel();
            cardEsperado     = new Guna.UI2.WinForms.Guna2Panel();
            lblCapEsperado   = new Label();
            lblValEsperado   = new Label();
            cardDiferencia   = new Guna.UI2.WinForms.Guna2Panel();
            lblCapDiferencia = LabelFactory.FieldLabel("Diferencia", new Point(16, 14));
            lblValDiferencia = new Label();
            lblCapReal       = LabelFactory.FieldLabel("Saldo Real Contado ($)", new Point(30, 250));
            txtMontoReal     = new Guna.UI2.WinForms.Guna2TextBox();
            pnlFooter        = new Panel();
            btnCancelar      = new Guna.UI2.WinForms.Guna2Button();
            btnCerrarCaja    = new Guna.UI2.WinForms.Guna2Button();

            pnlTop.SuspendLayout();
            pnlContenido.SuspendLayout();
            pnlCards.SuspendLayout();
            cardEsperado.SuspendLayout();
            cardDiferencia.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();

            // ── pnlTop (título + subtítulo + X) ─────────────────────────────
            pnlTop.BackColor = UiTheme.CardWhite;
            pnlTop.Dock      = DockStyle.Top;
            pnlTop.Height    = 76;
            pnlTop.Controls.Add(btnCerrarX);
            pnlTop.Controls.Add(lblSubtitulo);
            pnlTop.Controls.Add(lblTitulo);
            pnlTop.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = UiTheme.BorderLight });

            lblSubtitulo.Text      = "Confirmá el saldo físico contado para cerrar la sesión.";
            lblSubtitulo.Font      = new Font(UiTheme.FontFamily, 9F);
            lblSubtitulo.ForeColor = UiTheme.TextSecondary;
            lblSubtitulo.AutoSize  = true;
            lblSubtitulo.Location  = new Point(25, 46);

            btnCerrarX.Anchor    = AnchorStyles.Top | AnchorStyles.Right;
            btnCerrarX.FillColor = Color.Transparent;
            btnCerrarX.IconColor = Color.Gray;
            btnCerrarX.Location  = new Point(470, 18);
            btnCerrarX.Size      = new Size(40, 40);

            // ── pnlContenido (resumen + cards + input monto real) ────────────
            pnlContenido.BackColor = Color.White;
            pnlContenido.Dock      = DockStyle.Fill;
            pnlContenido.Controls.Add(pnlResumen);
            pnlContenido.Controls.Add(pnlCards);
            pnlContenido.Controls.Add(lblCapReal);
            pnlContenido.Controls.Add(txtMontoReal);

            // pnlResumen: filas agregadas en runtime por ActualizarDesglose()
            pnlResumen.BackColor = Color.Transparent;
            pnlResumen.Location  = new Point(30, 16);
            pnlResumen.Size      = new Size(460, 110);

            // pnlCards: dos tarjetas lado a lado (Esperado verde, Diferencia gris)
            pnlCards.BackColor = Color.Transparent;
            pnlCards.Location  = new Point(30, 138);
            pnlCards.Size      = new Size(460, 96);
            pnlCards.Controls.Add(cardEsperado);
            pnlCards.Controls.Add(cardDiferencia);

            // Card Esperado (verde — saldo según movimientos)
            cardEsperado.BorderRadius = 12;
            cardEsperado.FillColor    = Color.FromArgb(240, 253, 244);
            cardEsperado.Location     = new Point(0, 0);
            cardEsperado.Size         = new Size(220, 92);
            cardEsperado.Controls.Add(lblCapEsperado);
            cardEsperado.Controls.Add(lblValEsperado);

            lblCapEsperado.AutoSize  = true;
            lblCapEsperado.Font      = UiTheme.LabelFont();
            lblCapEsperado.ForeColor = Color.FromArgb(21, 128, 61);
            lblCapEsperado.Location  = new Point(16, 14);
            lblCapEsperado.Text      = "Saldo Esperado";

            lblValEsperado.Font      = new Font(UiTheme.FontFamily, 16F, FontStyle.Bold);
            lblValEsperado.ForeColor = Color.FromArgb(21, 128, 61);
            lblValEsperado.Location  = new Point(16, 44);
            lblValEsperado.Size      = new Size(188, 32);
            lblValEsperado.Text      = "$ 0";

            // Card Diferencia (gris — color cambia en runtime según signo)
            cardDiferencia.BorderRadius = 12;
            cardDiferencia.FillColor    = Color.FromArgb(248, 250, 252);
            cardDiferencia.Location     = new Point(232, 0);
            cardDiferencia.Size         = new Size(228, 92);
            cardDiferencia.Controls.Add(lblCapDiferencia);
            cardDiferencia.Controls.Add(lblValDiferencia);

            lblValDiferencia.Font      = new Font(UiTheme.FontFamily, 16F, FontStyle.Bold);
            lblValDiferencia.ForeColor = Color.Gray;
            lblValDiferencia.Location  = new Point(16, 44);
            lblValDiferencia.Size      = new Size(196, 32);
            lblValDiferencia.Text      = "—";

            // Input monto real (grande centrado)
            txtMontoReal.BorderRadius             = 10;
            txtMontoReal.BorderColor              = UiTheme.BorderLight;
            txtMontoReal.BorderThickness          = 1;
            txtMontoReal.FillColor                = UiTheme.InputFill;
            txtMontoReal.Font                     = new Font(UiTheme.FontFamily, 15F, FontStyle.Bold);
            txtMontoReal.ForeColor                = UiTheme.TextPrimary;
            txtMontoReal.FocusedState.BorderColor = UiTheme.FocusBorder;
            txtMontoReal.Location                 = new Point(30, 272);
            txtMontoReal.PlaceholderText          = "Ingrese el monto contado...";
            txtMontoReal.Size                     = new Size(460, 54);
            txtMontoReal.TextAlign                = HorizontalAlignment.Center;

            // ── pnlFooter (Ghost + DangerOutline vía UiButtonStyles) ─────────
            pnlFooter.BackColor = UiTheme.GhostWhite;
            pnlFooter.Dock      = DockStyle.Bottom;
            pnlFooter.Height    = 90;
            pnlFooter.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 1, BackColor = UiTheme.BorderLight });
            pnlFooter.Controls.Add(btnCerrarCaja);
            pnlFooter.Controls.Add(btnCancelar);

            btnCancelar.Anchor       = AnchorStyles.Top | AnchorStyles.Right;
            btnCancelar.BorderRadius = 12;
            btnCancelar.Cursor       = Cursors.Hand;
            btnCancelar.Font         = UiTheme.ButtonFont();
            btnCancelar.Location     = new Point(177, 23);
            btnCancelar.Size         = new Size(126, 44);
            btnCancelar.Text         = "Cancelar";
            UiButtonStyles.Apply(btnCancelar, UiButtonKind.Neutral);

            btnCerrarCaja.Anchor                   = AnchorStyles.Top | AnchorStyles.Right;
            btnCerrarCaja.BorderRadius             = 12;
            btnCerrarCaja.Cursor                   = Cursors.Hand;
            btnCerrarCaja.Font                     = UiTheme.ButtonFont();
            btnCerrarCaja.Location                 = new Point(311, 23);
            btnCerrarCaja.ShadowDecoration.Enabled = true;
            btnCerrarCaja.ShadowDecoration.Depth   = 4;
            btnCerrarCaja.Size                     = new Size(185, 44);
            btnCerrarCaja.Text                     = "Cerrar Caja";
            UiButtonStyles.Apply(btnCerrarCaja, UiButtonKind.DangerOutline);

            // ── Form ─────────────────────────────────────────────────────────
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode       = AutoScaleMode.Font;
            ClientSize          = new Size(520, 510);
            Controls.Add(pnlContenido);
            Controls.Add(pnlFooter);
            Controls.Add(pnlTop);
            Font            = new Font(UiTheme.FontFamily, 9.5F);
            FormBorderStyle = FormBorderStyle.None;
            Name            = "frmCierreCaja";
            StartPosition   = FormStartPosition.CenterParent;

            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlContenido.ResumeLayout(false);
            pnlContenido.PerformLayout();
            pnlCards.ResumeLayout(false);
            cardEsperado.ResumeLayout(false);
            cardEsperado.PerformLayout();
            cardDiferencia.ResumeLayout(false);
            cardDiferencia.PerformLayout();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel                              pnlTop;
        private Label                              lblTitulo;
        private Label                              lblSubtitulo;
        private Guna.UI2.WinForms.Guna2ControlBox btnCerrarX;
        private Panel                              pnlContenido;
        private Panel                              pnlResumen;
        private Panel                              pnlCards;
        private Guna.UI2.WinForms.Guna2Panel      cardEsperado;
        private Label                              lblCapEsperado;
        private Label                              lblValEsperado;
        private Guna.UI2.WinForms.Guna2Panel      cardDiferencia;
        private Label                              lblCapDiferencia;
        private Label                              lblValDiferencia;
        private Label                              lblCapReal;
        private Guna.UI2.WinForms.Guna2TextBox    txtMontoReal;
        private Panel                              pnlFooter;
        private Guna.UI2.WinForms.Guna2Button     btnCancelar;
        private Guna.UI2.WinForms.Guna2Button     btnCerrarCaja;
    }
}
