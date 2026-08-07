namespace CapaPresentacionUI
{
    partial class ResetPasswordForm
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
            lblToken = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtToken = new Guna.UI2.WinForms.Guna2TextBox();
            lblPass = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtPass = new Guna.UI2.WinForms.Guna2TextBox();
            lblConfirmar = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtConfirmar = new Guna.UI2.WinForms.Guna2TextBox();
            btnGuardar = new Guna.UI2.WinForms.Guna2Button();
            lblMensaje = new Guna.UI2.WinForms.Guna2HtmlLabel();
            guna2PanelCard.SuspendLayout();
            SuspendLayout();
            // 
            // guna2PanelCard
            // 
            guna2PanelCard.BackColor = Color.White;
            guna2PanelCard.Controls.Add(lblTitulo);
            guna2PanelCard.Controls.Add(lblToken);
            guna2PanelCard.Controls.Add(txtToken);
            guna2PanelCard.Controls.Add(lblPass);
            guna2PanelCard.Controls.Add(txtPass);
            guna2PanelCard.Controls.Add(lblConfirmar);
            guna2PanelCard.Controls.Add(txtConfirmar);
            guna2PanelCard.Controls.Add(btnGuardar);
            guna2PanelCard.Controls.Add(lblMensaje);
            guna2PanelCard.CustomizableEdges = customizableEdges9;
            guna2PanelCard.Dock = DockStyle.Fill;
            guna2PanelCard.FillColor = Color.White;
            guna2PanelCard.Location = new Point(0, 0);
            guna2PanelCard.Margin = new Padding(4);
            guna2PanelCard.Name = "guna2PanelCard";
            guna2PanelCard.ShadowDecoration.CustomizableEdges = customizableEdges10;
            guna2PanelCard.ShadowDecoration.Depth = 40;
            guna2PanelCard.ShadowDecoration.Enabled = true;
            guna2PanelCard.Size = new Size(552, 533);
            guna2PanelCard.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(64, 64, 64);
            lblTitulo.Location = new Point(62, 35);
            lblTitulo.Margin = new Padding(4);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(386, 50);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Restablecer Contraseña";
            lblTitulo.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // lblToken
            // 
            lblToken.BackColor = Color.Transparent;
            lblToken.Font = new Font("Segoe UI Semibold", 9.5F);
            lblToken.ForeColor = Color.FromArgb(64, 64, 64);
            lblToken.Location = new Point(62, 94);
            lblToken.Margin = new Padding(4);
            lblToken.Name = "lblToken";
            lblToken.Size = new Size(224, 27);
            lblToken.TabIndex = 2;
            lblToken.Text = "Código recibido por email";
            // 
            // txtToken
            // 
            txtToken.BorderColor = Color.FromArgb(224, 224, 224);
            txtToken.BorderRadius = 10;
            txtToken.BorderThickness = 2;
            txtToken.CustomizableEdges = customizableEdges1;
            txtToken.DefaultText = "";
            txtToken.FillColor = Color.FromArgb(249, 248, 243);
            txtToken.Font = new Font("Segoe UI", 10F);
            txtToken.Location = new Point(62, 129);
            txtToken.Margin = new Padding(5, 7, 5, 7);
            txtToken.Name = "txtToken";
            txtToken.PlaceholderText = "Ingrese el código de 6 dígitos";
            txtToken.SelectedText = "";
            txtToken.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtToken.Size = new Size(425, 58);
            txtToken.TabIndex = 3;
            // 
            // lblPass
            // 
            lblPass.BackColor = Color.Transparent;
            lblPass.Font = new Font("Segoe UI Semibold", 9.5F);
            lblPass.ForeColor = Color.FromArgb(64, 64, 64);
            lblPass.Location = new Point(62, 198);
            lblPass.Margin = new Padding(4);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(161, 27);
            lblPass.TabIndex = 4;
            lblPass.Text = "Nueva Contraseña";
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
            txtPass.Location = new Point(62, 233);
            txtPass.Margin = new Padding(5, 7, 5, 7);
            txtPass.Name = "txtPass";
            txtPass.PlaceholderText = "••••••••";
            txtPass.SelectedText = "";
            txtPass.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtPass.Size = new Size(425, 58);
            txtPass.TabIndex = 5;
            txtPass.UseSystemPasswordChar = true;
            // 
            // lblConfirmar
            // 
            lblConfirmar.BackColor = Color.Transparent;
            lblConfirmar.Font = new Font("Segoe UI Semibold", 9.5F);
            lblConfirmar.ForeColor = Color.FromArgb(64, 64, 64);
            lblConfirmar.Location = new Point(62, 303);
            lblConfirmar.Margin = new Padding(4);
            lblConfirmar.Name = "lblConfirmar";
            lblConfirmar.Size = new Size(192, 27);
            lblConfirmar.TabIndex = 6;
            lblConfirmar.Text = "Confirmar Contraseña";
            // 
            // txtConfirmar
            // 
            txtConfirmar.BorderColor = Color.FromArgb(224, 224, 224);
            txtConfirmar.BorderRadius = 10;
            txtConfirmar.BorderThickness = 2;
            txtConfirmar.CustomizableEdges = customizableEdges5;
            txtConfirmar.DefaultText = "";
            txtConfirmar.FillColor = Color.FromArgb(249, 248, 243);
            txtConfirmar.Font = new Font("Segoe UI", 10F);
            txtConfirmar.Location = new Point(62, 337);
            txtConfirmar.Margin = new Padding(5, 7, 5, 7);
            txtConfirmar.Name = "txtConfirmar";
            txtConfirmar.PlaceholderText = "••••••••";
            txtConfirmar.SelectedText = "";
            txtConfirmar.ShadowDecoration.CustomizableEdges = customizableEdges6;
            txtConfirmar.Size = new Size(425, 58);
            txtConfirmar.TabIndex = 7;
            txtConfirmar.UseSystemPasswordChar = true;
            // 
            // btnGuardar
            // 
            btnGuardar.BorderRadius = 12;
            btnGuardar.CustomizableEdges = customizableEdges7;
            btnGuardar.FillColor = Color.FromArgb(248, 248, 246);
            btnGuardar.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.FromArgb(64, 64, 64);
            btnGuardar.Location = new Point(62, 414);
            btnGuardar.Margin = new Padding(4);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.ShadowDecoration.CustomizableEdges = customizableEdges8;
            btnGuardar.Size = new Size(425, 69);
            btnGuardar.TabIndex = 8;
            btnGuardar.Text = "CAMBIAR CONTRASEÑA";
            // 
            // lblMensaje
            // 
            lblMensaje.BackColor = Color.FromArgb(255, 230, 230);
            lblMensaje.Font = new Font("Segoe UI", 9.5F);
            lblMensaje.ForeColor = Color.FromArgb(205, 97, 85);
            lblMensaje.Location = new Point(62, 736);
            lblMensaje.Margin = new Padding(4);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(3, 2);
            lblMensaje.TabIndex = 9;
            lblMensaje.Text = null;
            lblMensaje.TextAlignment = ContentAlignment.MiddleCenter;
            lblMensaje.Visible = false;
            // 
            // ResetPasswordForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 249, 246);
            ClientSize = new Size(552, 533);
            Controls.Add(guna2PanelCard);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4);
            Name = "ResetPasswordForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Restablecer Contraseña";
            Load += ResetPasswordForm_Load;
            guna2PanelCard.ResumeLayout(false);
            guna2PanelCard.PerformLayout();
            ResumeLayout(false);
        }

        // Controles
        private Guna.UI2.WinForms.Guna2Panel guna2PanelCard;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTitulo;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblToken;
        private Guna.UI2.WinForms.Guna2TextBox txtToken;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblPass;
        private Guna.UI2.WinForms.Guna2TextBox txtPass;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblConfirmar;
        private Guna.UI2.WinForms.Guna2TextBox txtConfirmar;
        private Guna.UI2.WinForms.Guna2Button btnGuardar;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblMensaje;
    }
}
