using System.Drawing;
using System.Windows.Forms;
using CapaPresentacionUI.Common;

namespace CapaPresentacionUI
{
    partial class frmAbrirCaja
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
            lblTitulo        = LabelFactory.Title("Abrir Caja", new Point(24, 22));
            btnCerrarX       = new Guna.UI2.WinForms.Guna2ControlBox();
            pnlContenido     = new Panel();
            lblMontoCaption  = LabelFactory.FieldLabel("Saldo de Apertura ($)", new Point(30, 22));
            txtMontoApertura = new Guna.UI2.WinForms.Guna2TextBox();
            pnlFooter        = new Panel();
            btnCancelar      = new Guna.UI2.WinForms.Guna2Button();
            btnAbrir         = new Guna.UI2.WinForms.Guna2Button();

            pnlTop.SuspendLayout();
            pnlContenido.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();

            // ── pnlTop (header con separador inferior) ───────────────────────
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

            // ── pnlContenido (input grande del monto) ────────────────────────
            pnlContenido.BackColor = Color.White;
            pnlContenido.Dock      = DockStyle.Fill;
            pnlContenido.Controls.Add(lblMontoCaption);
            pnlContenido.Controls.Add(txtMontoApertura);

            // Monto: input grande centrado (Font 15F Bold, 460x52) — custom
            txtMontoApertura.BorderRadius             = 10;
            txtMontoApertura.BorderColor              = UiTheme.BorderLight;
            txtMontoApertura.BorderThickness          = 1;
            txtMontoApertura.FillColor                = UiTheme.InputFill;
            txtMontoApertura.Font                     = new Font(UiTheme.FontFamily, 15F, FontStyle.Bold);
            txtMontoApertura.ForeColor                = UiTheme.TextPrimary;
            txtMontoApertura.FocusedState.BorderColor = UiTheme.FocusBorder;
            txtMontoApertura.Location                 = new Point(30, 44);
            txtMontoApertura.PlaceholderText          = "0";
            txtMontoApertura.Size                     = new Size(460, 52);
            txtMontoApertura.TextAlign                = HorizontalAlignment.Center;

            // ── pnlFooter (botones — Ghost + Success vía UiButtonStyles) ─────
            pnlFooter.BackColor = UiTheme.GhostWhite;
            pnlFooter.Dock      = DockStyle.Bottom;
            pnlFooter.Height    = 90;
            pnlFooter.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 1, BackColor = UiTheme.BorderLight });
            pnlFooter.Controls.Add(btnAbrir);
            pnlFooter.Controls.Add(btnCancelar);

            btnCancelar.Anchor       = AnchorStyles.Top | AnchorStyles.Right;
            btnCancelar.BorderRadius = 12;
            btnCancelar.Cursor       = Cursors.Hand;
            btnCancelar.Font         = UiTheme.ButtonFont();
            btnCancelar.Location     = new Point(177, 23);
            btnCancelar.Size         = new Size(126, 44);
            btnCancelar.Text         = "Cancelar";
            UiButtonStyles.Apply(btnCancelar, UiButtonKind.Neutral);

            btnAbrir.Anchor                   = AnchorStyles.Top | AnchorStyles.Right;
            btnAbrir.BorderRadius             = 12;
            btnAbrir.Cursor                   = Cursors.Hand;
            btnAbrir.Font                     = UiTheme.ButtonFont();
            btnAbrir.Location                 = new Point(311, 23);
            btnAbrir.ShadowDecoration.Enabled = true;
            btnAbrir.ShadowDecoration.Depth   = 4;
            btnAbrir.Size                     = new Size(185, 44);
            btnAbrir.Text                     = "Abrir Caja";
            UiButtonStyles.Apply(btnAbrir, UiButtonKind.Success);

            // ── Form ─────────────────────────────────────────────────────────
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode       = AutoScaleMode.Font;
            ClientSize          = new Size(520, 280);
            Controls.Add(pnlContenido);
            Controls.Add(pnlFooter);
            Controls.Add(pnlTop);
            FormBorderStyle = FormBorderStyle.None;
            Name            = "frmAbrirCaja";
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
        private Label                              lblMontoCaption;
        private Guna.UI2.WinForms.Guna2TextBox    txtMontoApertura;
        private Panel                              pnlFooter;
        private Guna.UI2.WinForms.Guna2Button     btnCancelar;
        private Guna.UI2.WinForms.Guna2Button     btnAbrir;
    }
}
