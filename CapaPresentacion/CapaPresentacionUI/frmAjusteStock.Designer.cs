using System.Drawing;
using System.Windows.Forms;
using CapaPresentacionUI.Common;

namespace CapaPresentacionUI
{
    partial class frmAjusteStock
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
            this.pnlPrincipal   = new Panel();
            this.pnlTop         = new Panel();
            this.lblTitulo      = new Label();
            this.lblProducto    = new Label();
            this.btnCerrar      = new Guna.UI2.WinForms.Guna2ControlBox();
            this.pnlStockActual = new Guna.UI2.WinForms.Guna2Panel();
            this.label1         = new Label();
            this.lblStockActual = new Label();
            this.label2         = new Label();
            this.numAjuste      = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.pnlNuevoStock  = new Guna.UI2.WinForms.Guna2Panel();
            this.label3         = new Label();
            this.lblNuevoStock  = new Label();
            this.pnlFooter      = new Panel();
            this.btnConfirmar   = ButtonFactory.Primary("✓ Confirmar", new Size(160, 45));
            this.btnCancelar    = new Label();

            this.pnlPrincipal.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.pnlStockActual.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAjuste)).BeginInit();
            this.pnlNuevoStock.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();

            // ── pnlPrincipal ─────────────────────────────────────────
            this.pnlPrincipal.BackColor = Color.White;
            this.pnlPrincipal.BorderStyle = BorderStyle.FixedSingle;
            this.pnlPrincipal.Controls.Add(this.pnlFooter);
            this.pnlPrincipal.Controls.Add(this.pnlNuevoStock);
            this.pnlPrincipal.Controls.Add(this.numAjuste);
            this.pnlPrincipal.Controls.Add(this.label2);
            this.pnlPrincipal.Controls.Add(this.pnlStockActual);
            this.pnlPrincipal.Controls.Add(this.pnlTop);
            this.pnlPrincipal.Dock = DockStyle.Fill;

            // ── pnlTop (título + nombre producto + X) ───────────────
            this.pnlTop.Controls.Add(this.lblTitulo);
            this.pnlTop.Controls.Add(this.lblProducto);
            this.pnlTop.Controls.Add(this.btnCerrar);
            this.pnlTop.Dock = DockStyle.Top;
            this.pnlTop.Size = new Size(418, 70);

            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new Font(UiTheme.FontFamily, 12F, FontStyle.Bold);
            this.lblTitulo.ForeColor = UiTheme.TextPrimary;
            this.lblTitulo.Location = new Point(20, 15);
            this.lblTitulo.Text = "Ajustar Stock";

            this.lblProducto.AutoSize = true;
            this.lblProducto.Font = UiTheme.ChipFont();
            this.lblProducto.ForeColor = Color.Gray;
            this.lblProducto.Location = new Point(20, 40);
            this.lblProducto.Text = "Nombre del Producto";

            this.btnCerrar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnCerrar.FillColor = Color.Transparent;
            this.btnCerrar.IconColor = Color.Gray;
            this.btnCerrar.Location = new Point(375, 10);
            this.btnCerrar.Size = new Size(35, 35);

            // ── pnlStockActual (tarjeta amarilla) ────────────────────
            this.pnlStockActual.BorderRadius = 15;
            this.pnlStockActual.Controls.Add(this.label1);
            this.pnlStockActual.Controls.Add(this.lblStockActual);
            this.pnlStockActual.FillColor = Color.FromArgb(255, 252, 245);
            this.pnlStockActual.Location = new Point(25, 85);
            this.pnlStockActual.Size = new Size(370, 90);

            this.label1.Dock = DockStyle.Top;
            this.label1.Font = new Font(UiTheme.FontFamily, 8F, FontStyle.Bold);
            this.label1.ForeColor = Color.FromArgb(160, 160, 160);
            this.label1.Size = new Size(370, 30);
            this.label1.Text = "STOCK ACTUAL";
            this.label1.TextAlign = ContentAlignment.BottomCenter;

            this.lblStockActual.Dock = DockStyle.Fill;
            this.lblStockActual.Font = new Font(UiTheme.FontFamily, 24F, FontStyle.Bold);
            this.lblStockActual.ForeColor = UiTheme.TextPrimary;
            this.lblStockActual.Size = new Size(370, 90);
            this.lblStockActual.Text = "18";
            this.lblStockActual.TextAlign = ContentAlignment.MiddleCenter;

            // ── label2 (texto explicativo del ajuste) ───────────────
            this.label2.AutoSize = true;
            this.label2.Font = UiTheme.LabelFont();
            this.label2.ForeColor = Color.FromArgb(100, 100, 100);
            this.label2.Location = new Point(25, 200);
            this.label2.Text = "Ajuste (positivo = entrada, negativo = salida)";

            // ── numAjuste (NumericUpDown grande) ─────────────────────
            this.numAjuste.BackColor = Color.Transparent;
            this.numAjuste.BorderRadius = 10;
            this.numAjuste.BorderThickness = 0;
            this.numAjuste.FillColor = Color.FromArgb(255, 252, 248);
            this.numAjuste.Font = new Font(UiTheme.FontFamily, 18F);
            this.numAjuste.Location = new Point(25, 225);
            this.numAjuste.Minimum = new decimal(new int[] { 9999, 0, 0, -2147483648 });
            this.numAjuste.Size = new Size(370, 55);
            this.numAjuste.TabIndex = 3;
            this.numAjuste.UpDownButtonFillColor = Color.Transparent;

            // ── pnlNuevoStock (tarjeta rosa) ─────────────────────────
            this.pnlNuevoStock.BorderRadius = 15;
            this.pnlNuevoStock.Controls.Add(this.label3);
            this.pnlNuevoStock.Controls.Add(this.lblNuevoStock);
            this.pnlNuevoStock.FillColor = Color.FromArgb(255, 240, 245);
            this.pnlNuevoStock.Location = new Point(25, 305);
            this.pnlNuevoStock.Size = new Size(370, 90);

            this.label3.Dock = DockStyle.Top;
            this.label3.Font = new Font(UiTheme.FontFamily, 8F, FontStyle.Bold);
            this.label3.ForeColor = Color.FromArgb(200, 160, 170);
            this.label3.Size = new Size(370, 30);
            this.label3.Text = "NUEVO STOCK";
            this.label3.TextAlign = ContentAlignment.BottomCenter;

            this.lblNuevoStock.Dock = DockStyle.Fill;
            this.lblNuevoStock.Font = new Font(UiTheme.FontFamily, 24F, FontStyle.Bold);
            this.lblNuevoStock.ForeColor = UiTheme.TextPrimary;
            this.lblNuevoStock.Size = new Size(370, 90);
            this.lblNuevoStock.Text = "18";
            this.lblNuevoStock.TextAlign = ContentAlignment.MiddleCenter;

            // ── pnlFooter ────────────────────────────────────────────
            this.pnlFooter.BackColor = Color.FromArgb(252, 251, 248);
            this.pnlFooter.Controls.Add(this.btnConfirmar);
            this.pnlFooter.Controls.Add(this.btnCancelar);
            this.pnlFooter.Dock = DockStyle.Bottom;
            this.pnlFooter.Size = new Size(418, 80);

            this.btnConfirmar.Location = new Point(235, 18);
            this.btnConfirmar.TabIndex = 0;

            // btnCancelar es un Label (texto plano clickeable, sin fondo)
            this.btnCancelar.AutoSize = true;
            this.btnCancelar.Cursor = Cursors.Hand;
            this.btnCancelar.Font = UiTheme.BodyFont();
            this.btnCancelar.ForeColor = Color.Gray;
            this.btnCancelar.Location = new Point(140, 30);
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.TabIndex = 1;

            // ── frmAjusteStock ──────────────────────────────────────
            this.ClientSize = new Size(420, 500);
            this.Controls.Add(this.pnlPrincipal);
            this.FormBorderStyle = FormBorderStyle.None;
            this.Name = "frmAjusteStock";
            this.StartPosition = FormStartPosition.CenterParent;

            this.pnlPrincipal.ResumeLayout(false);
            this.pnlPrincipal.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlStockActual.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numAjuste)).EndInit();
            this.pnlNuevoStock.ResumeLayout(false);
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlPrincipal;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblProducto;
        private Guna.UI2.WinForms.Guna2ControlBox btnCerrar;
        private Guna.UI2.WinForms.Guna2Panel pnlStockActual;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblStockActual;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2NumericUpDown numAjuste;
        private Guna.UI2.WinForms.Guna2Panel pnlNuevoStock;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblNuevoStock;
        private System.Windows.Forms.Panel pnlFooter;
        private Guna.UI2.WinForms.Guna2Button btnConfirmar;
        private System.Windows.Forms.Label btnCancelar;
    }
}
