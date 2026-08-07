namespace CapaPresentacionUI
{
    partial class frmLogin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            guna2PanelCard = new Guna.UI2.WinForms.Guna2Panel();
            lblTitulo = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblUsuario = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtUsuario = new Guna.UI2.WinForms.Guna2TextBox();
            lblPassword = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtPass = new Guna.UI2.WinForms.Guna2TextBox();
            btnLogin = new Guna.UI2.WinForms.Guna2Button();
            btnCancelar = new Guna.UI2.WinForms.Guna2Button();
            lnkOlvidePass = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblError = new Guna.UI2.WinForms.Guna2HtmlLabel();
            guna2PanelCard.SuspendLayout();
            SuspendLayout();
            // 
            // guna2PanelCard
            // 
            guna2PanelCard.BackColor = Color.Transparent;
            guna2PanelCard.BorderColor = Color.White;
            guna2PanelCard.BorderThickness = 4;
            guna2PanelCard.Controls.Add(lblTitulo);
            guna2PanelCard.Controls.Add(lblUsuario);
            guna2PanelCard.Controls.Add(txtUsuario);
            guna2PanelCard.Controls.Add(lblPassword);
            guna2PanelCard.Controls.Add(txtPass);
            guna2PanelCard.Controls.Add(btnLogin);
            guna2PanelCard.Controls.Add(btnCancelar);
            guna2PanelCard.Controls.Add(lnkOlvidePass);
            guna2PanelCard.Controls.Add(lblError);
            guna2PanelCard.CustomizableEdges = customizableEdges9;
            guna2PanelCard.Dock = DockStyle.Fill;
            guna2PanelCard.FillColor = Color.White;
            guna2PanelCard.Location = new Point(0, 0);
            guna2PanelCard.Margin = new Padding(4);
            guna2PanelCard.Name = "guna2PanelCard";
            guna2PanelCard.ShadowDecoration.BorderRadius = 10;
            guna2PanelCard.ShadowDecoration.Color = Color.Transparent;
            guna2PanelCard.ShadowDecoration.CustomizableEdges = customizableEdges10;
            guna2PanelCard.ShadowDecoration.Depth = 40;
            guna2PanelCard.ShadowDecoration.Enabled = true;
            guna2PanelCard.Size = new Size(485, 537);
            guna2PanelCard.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(64, 64, 64);
            lblTitulo.Location = new Point(140, 37);
            lblTitulo.Margin = new Padding(4);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(219, 50);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Iniciar Sesión";
            lblTitulo.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // lblUsuario
            // 
            lblUsuario.BackColor = Color.Transparent;
            lblUsuario.Font = new Font("Segoe UI Semibold", 9.5F);
            lblUsuario.ForeColor = Color.FromArgb(64, 64, 64);
            lblUsuario.Location = new Point(62, 110);
            lblUsuario.Margin = new Padding(4);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(68, 27);
            lblUsuario.TabIndex = 2;
            lblUsuario.Text = "Usuario";
            // 
            // txtUsuario
            // 
            txtUsuario.BorderColor = Color.FromArgb(224, 224, 224);
            txtUsuario.BorderRadius = 10;
            txtUsuario.BorderThickness = 2;
            txtUsuario.CustomizableEdges = customizableEdges1;
            txtUsuario.DefaultText = "";
            txtUsuario.FillColor = Color.FromArgb(249, 248, 243);
            txtUsuario.Font = new Font("Segoe UI", 10F);
            txtUsuario.Location = new Point(62, 145);
            txtUsuario.Margin = new Padding(5, 7, 5, 7);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.PlaceholderText = "Ingrese su usuario";
            txtUsuario.SelectedText = "";
            txtUsuario.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtUsuario.Size = new Size(375, 58);
            txtUsuario.TabIndex = 3;
            // 
            // lblPassword
            // 
            lblPassword.BackColor = Color.Transparent;
            lblPassword.Font = new Font("Segoe UI Semibold", 9.5F);
            lblPassword.ForeColor = Color.FromArgb(64, 64, 64);
            lblPassword.Location = new Point(62, 215);
            lblPassword.Margin = new Padding(4);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(100, 27);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Contraseña";
            // 
            // txtPass
            // 
            txtPass.BorderColor = Color.FromArgb(224, 224, 224);
            txtPass.BorderRadius = 10;
            txtPass.BorderThickness = 2;
            txtPass.CustomizableEdges = customizableEdges3;
            txtPass.DefaultText = "";
            txtPass.FillColor = Color.FromArgb(249, 248, 243);
            txtPass.Font = new Font("Segoe UI", 10F);
            txtPass.Location = new Point(62, 249);
            txtPass.Margin = new Padding(5, 7, 5, 7);
            txtPass.Name = "txtPass";
            txtPass.PasswordChar = '*';
            txtPass.PlaceholderText = "••••••••";
            txtPass.SelectedText = "";
            txtPass.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtPass.Size = new Size(375, 58);
            txtPass.TabIndex = 5;
            txtPass.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            btnLogin.Animated = true;
            btnLogin.BorderRadius = 12;
            btnLogin.CustomizableEdges = customizableEdges5;
            btnLogin.FillColor = Color.FromArgb(248, 248, 246);
            btnLogin.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            btnLogin.ForeColor = Color.FromArgb(64, 64, 64);
            btnLogin.Location = new Point(62, 360);
            btnLogin.Margin = new Padding(4);
            btnLogin.Name = "btnLogin";
            btnLogin.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btnLogin.Size = new Size(375, 67);
            btnLogin.TabIndex = 7;
            btnLogin.Text = "INICIAR SESIÓN";
            // 
            // btnCancelar
            // 
            btnCancelar.BorderRadius = 12;
            btnCancelar.CustomizableEdges = customizableEdges7;
            btnCancelar.FillColor = Color.FromArgb(178, 190, 195);
            btnCancelar.Font = new Font("Segoe UI Semibold", 9.5F);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(62, 435);
            btnCancelar.Margin = new Padding(4);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.ShadowDecoration.CustomizableEdges = customizableEdges8;
            btnCancelar.Size = new Size(375, 49);
            btnCancelar.TabIndex = 8;
            btnCancelar.Text = "Cancelar";
            // 
            // lnkOlvidePass
            // 
            lnkOlvidePass.BackColor = Color.Transparent;
            lnkOlvidePass.Cursor = Cursors.Hand;
            lnkOlvidePass.Font = new Font("Segoe UI", 9F, FontStyle.Underline);
            lnkOlvidePass.ForeColor = Color.FromArgb(81, 107, 132);
            lnkOlvidePass.Location = new Point(62, 318);
            lnkOlvidePass.Margin = new Padding(4);
            lnkOlvidePass.Name = "lnkOlvidePass";
            lnkOlvidePass.Size = new Size(170, 27);
            lnkOlvidePass.TabIndex = 9;
            lnkOlvidePass.Text = "Olvidé mi contraseña";
            lnkOlvidePass.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // lblError
            // 
            lblError.BackColor = Color.FromArgb(255, 230, 230);
            lblError.Font = new Font("Segoe UI", 9F);
            lblError.ForeColor = Color.FromArgb(205, 97, 85);
            lblError.Location = new Point(55, 515);
            lblError.Margin = new Padding(4);
            lblError.Name = "lblError";
            lblError.Size = new Size(3, 2);
            lblError.TabIndex = 10;
            lblError.Text = null;
            lblError.TextAlignment = ContentAlignment.MiddleCenter;
            lblError.Visible = false;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 249, 246);
            ClientSize = new Size(485, 537);
            Controls.Add(guna2PanelCard);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4);
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login - Sistema Spa";
            Load += frmLogin_Load;
            guna2PanelCard.ResumeLayout(false);
            guna2PanelCard.PerformLayout();
            ResumeLayout(false);
        }

        // Controles
        private Guna.UI2.WinForms.Guna2Panel guna2PanelCard;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTitulo;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblUsuario;
        private Guna.UI2.WinForms.Guna2TextBox txtUsuario;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblPassword;
        private Guna.UI2.WinForms.Guna2TextBox txtPass;
        private Guna.UI2.WinForms.Guna2Button btnLogin;
        private Guna.UI2.WinForms.Guna2Button btnCancelar;
        private Guna.UI2.WinForms.Guna2HtmlLabel lnkOlvidePass;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblError;
    }
}
