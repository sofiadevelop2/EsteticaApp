using System.Drawing;
using System.Windows.Forms;
using CapaPresentacionUI.Common;

namespace CapaPresentacionUI
{
    partial class frmDetalleVenta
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
            pnlMain         = new Guna.UI2.WinForms.Guna2Panel();
            btnCerrarX      = new Guna.UI2.WinForms.Guna2ControlBox();
            lblTitulo       = new Label();
            lblFechaCliente = LabelFactory.FieldLabel("", new Point(28, 58));
            lblMetodo       = LabelFactory.FieldLabel("", new Point(28, 76));
            lblProfesional  = LabelFactory.FieldLabel("", new Point(28, 94));
            pnlItemsOuter   = new Panel();
            pnlItems        = new Panel();
            btnCerrar       = new Guna.UI2.WinForms.Guna2Button();

            pnlMain.SuspendLayout();
            pnlItemsOuter.SuspendLayout();
            SuspendLayout();

            // pnlMain
            pnlMain.BorderRadius = 18;
            pnlMain.FillColor    = Color.White;
            pnlMain.Dock         = DockStyle.Fill;
            pnlMain.Controls.Add(btnCerrarX);
            pnlMain.Controls.Add(lblTitulo);
            pnlMain.Controls.Add(lblFechaCliente);
            pnlMain.Controls.Add(lblMetodo);
            pnlMain.Controls.Add(lblProfesional);
            pnlMain.Controls.Add(pnlItemsOuter);
            pnlMain.Controls.Add(btnCerrar);

            // btnCerrarX
            btnCerrarX.Anchor   = AnchorStyles.Top | AnchorStyles.Right;
            btnCerrarX.Location = new Point(584, 12);
            btnCerrarX.Size     = new Size(30, 30);

            // Título custom 16F (modal compacto — no usa LabelFactory.Title que es 17F)
            lblTitulo.AutoSize  = true;
            lblTitulo.Font      = new Font(UiTheme.FontFamily, 16F, FontStyle.Bold);
            lblTitulo.ForeColor = UiTheme.TextPrimary;
            lblTitulo.Location  = new Point(28, 22);
            lblTitulo.Text      = "Venta #...";

            // Sobrescritura de Font para coincidir con los originales (Segoe UI 9F regular, no LabelFont 9F Bold)
            lblFechaCliente.Font = new Font("Segoe UI", 9F);
            lblMetodo.Font       = new Font("Segoe UI", 9F);
            lblProfesional.Font  = new Font("Segoe UI", 9F);

            // pnlItemsOuter (scrollable container)
            pnlItemsOuter.BackColor   = UiTheme.GhostWhite;
            pnlItemsOuter.BorderStyle = BorderStyle.None;
            pnlItemsOuter.Location    = new Point(28, 132);
            pnlItemsOuter.Size        = new Size(584, 340);
            pnlItemsOuter.AutoScroll  = true;
            pnlItemsOuter.Padding     = new Padding(10);
            pnlItemsOuter.Controls.Add(pnlItems);

            // pnlItems (inner, grows dynamically)
            pnlItems.Location  = new Point(10, 10);
            pnlItems.Size      = new Size(560, 260);
            pnlItems.BackColor = UiTheme.GhostWhite;

            // btnCerrar
            btnCerrar.Anchor               = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCerrar.Location             = new Point(482, 492);
            btnCerrar.Size                 = new Size(130, 44);
            btnCerrar.Text                 = "Salir";
            btnCerrar.Cursor               = Cursors.Hand;
            UiButtonStyles.Apply(btnCerrar, UiButtonKind.Primary);

            // frmDetalleVenta
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode       = AutoScaleMode.Font;
            BackColor           = Color.White;
            ClientSize          = new Size(640, 560);
            MinimumSize         = new Size(640, 560);
            Controls.Add(pnlMain);
            Font                = new Font("Segoe UI", 9.5F);
            FormBorderStyle     = FormBorderStyle.None;
            StartPosition       = FormStartPosition.CenterParent;
            Name                = "frmDetalleVenta";
            Text                = "Detalle de Venta";

            pnlMain.ResumeLayout(false);
            pnlMain.PerformLayout();
            pnlItemsOuter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel      pnlMain;
        private Guna.UI2.WinForms.Guna2ControlBox btnCerrarX;
        private Label                              lblTitulo;
        private Label                              lblFechaCliente;
        private Label                              lblMetodo;
        private Label                              lblProfesional;
        private Panel                              pnlItemsOuter;
        private Panel                              pnlItems;
        private Guna.UI2.WinForms.Guna2Button     btnCerrar;
    }
}
