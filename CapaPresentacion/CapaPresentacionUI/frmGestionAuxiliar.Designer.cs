namespace CapaPresentacionUI
{
    partial class frmGestionAuxiliar
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            var ghostWhite = System.Drawing.Color.FromArgb(255, 253, 249);
            var strawberry = System.Drawing.Color.FromArgb(138, 158, 183);
            var aliceBlue  = System.Drawing.Color.FromArgb(228, 225, 218);
            var darkText   = System.Drawing.Color.FromArgb(38, 49, 63);
            var grayText   = System.Drawing.Color.FromArgb(184, 185, 194);
            var white      = System.Drawing.Color.White;

            this.pnlSidebar        = new System.Windows.Forms.Panel();
            this.pnlSidebarTop     = new System.Windows.Forms.Panel();
            this.lblSidebarTitle   = new System.Windows.Forms.Label();
            this.lblSidebarSub     = new System.Windows.Forms.Label();
            this.pnlNavArea        = new System.Windows.Forms.Panel();
                        this.btnNavFinanzas    = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavHorarios    = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavNegocio     = new Guna.UI2.WinForms.Guna2Button();
            this.pnlMainArea       = new System.Windows.Forms.Panel();
            this.pnlContent        = new System.Windows.Forms.Panel();
            this.pnlBottomBar      = new System.Windows.Forms.Panel();
            this.btnGuardar        = new Guna.UI2.WinForms.Guna2Button();

            this.pnlSidebar.SuspendLayout();
            this.pnlSidebarTop.SuspendLayout();
            this.pnlNavArea.SuspendLayout();
            this.pnlMainArea.SuspendLayout();
            this.pnlBottomBar.SuspendLayout();
            this.SuspendLayout();

            // pnlSidebar
            this.pnlSidebar.BackColor = white;
            this.pnlSidebar.Dock      = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Width     = 260;
            this.pnlSidebar.Controls.Add(this.pnlNavArea);
            this.pnlSidebar.Controls.Add(this.pnlSidebarTop);
            this.pnlSidebar.Controls.Add(new System.Windows.Forms.Panel
            {
                Dock = System.Windows.Forms.DockStyle.Right, Width = 1,
                BackColor = aliceBlue
            });

            // pnlSidebarTop
            this.pnlSidebarTop.BackColor = white;
            this.pnlSidebarTop.Dock      = System.Windows.Forms.DockStyle.Top;
            this.pnlSidebarTop.Height    = 80;
            this.pnlSidebarTop.Padding   = new System.Windows.Forms.Padding(24, 20, 0, 0);
            this.pnlSidebarTop.Controls.Add(this.lblSidebarSub);
            this.pnlSidebarTop.Controls.Add(this.lblSidebarTitle);
            this.pnlSidebarTop.Controls.Add(new System.Windows.Forms.Panel
            {
                Dock = System.Windows.Forms.DockStyle.Bottom, Height = 1,
                BackColor = aliceBlue
            });

            // lblSidebarTitle
            this.lblSidebarTitle.AutoSize  = true;
            this.lblSidebarTitle.Font      = new System.Drawing.Font(UiTheme.FontFamily, 13F, System.Drawing.FontStyle.Bold);
            this.lblSidebarTitle.ForeColor = darkText;
            this.lblSidebarTitle.Location  = new System.Drawing.Point(24, 18);
            this.lblSidebarTitle.Text      = "Configuración";

            // lblSidebarSub
            this.lblSidebarSub.AutoSize  = true;
            this.lblSidebarSub.Font      = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSidebarSub.ForeColor = grayText;
            this.lblSidebarSub.Location  = new System.Drawing.Point(24, 46);
            this.lblSidebarSub.Text      = "Ajustes del sistema";

            // pnlNavArea
            this.pnlNavArea.BackColor = white;
            this.pnlNavArea.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.pnlNavArea.Padding   = new System.Windows.Forms.Padding(16, 16, 16, 0);
            this.pnlNavArea.Controls.Add(this.btnNavFinanzas);
            this.pnlNavArea.Controls.Add(this.btnNavHorarios);
            this.pnlNavArea.Controls.Add(this.btnNavNegocio);

            // btnNavNegocio
            this.btnNavNegocio.Anchor                    = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.btnNavNegocio.BorderRadius              = 10;
            this.btnNavNegocio.ButtonMode                = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnNavNegocio.Checked                   = true;
            this.btnNavNegocio.CheckedState.FillColor    = System.Drawing.Color.FromArgb(232, 237, 248);
            this.btnNavNegocio.CheckedState.ForeColor    = strawberry;
            this.btnNavNegocio.FillColor                 = System.Drawing.Color.Transparent;
            this.btnNavNegocio.Font                      = new System.Drawing.Font(UiTheme.FontFamily, 9.5F);
            this.btnNavNegocio.ForeColor                 = grayText;
            this.btnNavNegocio.Location                  = new System.Drawing.Point(16, 16);
            this.btnNavNegocio.Size                      = new System.Drawing.Size(212, 46);
            this.btnNavNegocio.TextAlign                 = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavNegocio.Text                      = "   Negocio";
            this.btnNavNegocio.Cursor                    = System.Windows.Forms.Cursors.Hand;

            // btnNavHorarios
            this.btnNavHorarios.Anchor                    = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.btnNavHorarios.BorderRadius              = 10;
            this.btnNavHorarios.ButtonMode                = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnNavHorarios.CheckedState.FillColor    = System.Drawing.Color.FromArgb(232, 237, 248);
            this.btnNavHorarios.CheckedState.ForeColor    = strawberry;
            this.btnNavHorarios.FillColor                 = System.Drawing.Color.Transparent;
            this.btnNavHorarios.Font                      = new System.Drawing.Font(UiTheme.FontFamily, 9.5F);
            this.btnNavHorarios.ForeColor                 = grayText;
            this.btnNavHorarios.Location                  = new System.Drawing.Point(16, 70);
            this.btnNavHorarios.Size                      = new System.Drawing.Size(212, 46);
            this.btnNavHorarios.TextAlign                 = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavHorarios.Text                      = "   Horarios";
            this.btnNavHorarios.Cursor                    = System.Windows.Forms.Cursors.Hand;

            
            // btnNavFinanzas
            this.btnNavFinanzas.Anchor                    = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.btnNavFinanzas.BorderRadius              = 10;
            this.btnNavFinanzas.ButtonMode                = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnNavFinanzas.CheckedState.FillColor    = System.Drawing.Color.FromArgb(232, 237, 248);
            this.btnNavFinanzas.CheckedState.ForeColor    = strawberry;
            this.btnNavFinanzas.FillColor                 = System.Drawing.Color.Transparent;
            this.btnNavFinanzas.Font                      = new System.Drawing.Font(UiTheme.FontFamily, 9.5F);
            this.btnNavFinanzas.ForeColor                 = grayText;
            this.btnNavFinanzas.Location                  = new System.Drawing.Point(16, 142);
            this.btnNavFinanzas.Size                      = new System.Drawing.Size(212, 46);
            this.btnNavFinanzas.TextAlign                 = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavFinanzas.Text                      = "   Finanzas";
            this.btnNavFinanzas.Cursor                    = System.Windows.Forms.Cursors.Hand;

            // pnlMainArea
            this.pnlMainArea.BackColor = ghostWhite;
            this.pnlMainArea.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainArea.Controls.Add(this.pnlContent);
            this.pnlMainArea.Controls.Add(this.pnlBottomBar);

            // pnlContent
            this.pnlContent.AutoScroll = true;
            this.pnlContent.BackColor  = ghostWhite;
            this.pnlContent.Dock       = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Padding    = new System.Windows.Forms.Padding(40, 30, 40, 20);

            // pnlBottomBar
            this.pnlBottomBar.BackColor = white;
            this.pnlBottomBar.Dock      = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottomBar.Height    = 65;
            this.pnlBottomBar.Controls.Add(this.btnGuardar);
            this.pnlBottomBar.Controls.Add(new System.Windows.Forms.Panel
            {
                Dock = System.Windows.Forms.DockStyle.Top, Height = 1,
                BackColor = aliceBlue
            });

            // btnGuardar
            this.btnGuardar.Anchor       = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnGuardar.BorderRadius = 12;
            this.btnGuardar.FillColor    = strawberry;
            this.btnGuardar.Font         = new System.Drawing.Font(UiTheme.FontFamily, 10F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.ForeColor    = white;
            this.btnGuardar.Location     = new System.Drawing.Point(700, 12);
            this.btnGuardar.Size         = new System.Drawing.Size(190, 42);
            this.btnGuardar.Text         = "Guardar Cambios";
            this.btnGuardar.Cursor       = System.Windows.Forms.Cursors.Hand;

            // frmGestionAuxiliar
            this.BackColor       = ghostWhite;
            this.ClientSize      = new System.Drawing.Size(1200, 800);
            this.Controls.Add(this.pnlMainArea);
            this.Controls.Add(this.pnlSidebar);
            this.Font            = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name            = "frmGestionAuxiliar";
            this.Text            = "Configuración";

            this.pnlBottomBar.ResumeLayout(false);
            this.pnlMainArea.ResumeLayout(false);
            this.pnlNavArea.ResumeLayout(false);
            this.pnlSidebarTop.ResumeLayout(false);
            this.pnlSidebarTop.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlSidebarTop;
        private System.Windows.Forms.Label lblSidebarTitle;
        private System.Windows.Forms.Label lblSidebarSub;
        private System.Windows.Forms.Panel pnlNavArea;
        private Guna.UI2.WinForms.Guna2Button btnNavNegocio;
        private Guna.UI2.WinForms.Guna2Button btnNavHorarios;
        private Guna.UI2.WinForms.Guna2Button btnNavFinanzas;
                private System.Windows.Forms.Panel pnlMainArea;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlBottomBar;
        private Guna.UI2.WinForms.Guna2Button btnGuardar;
    }
}
