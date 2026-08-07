namespace CapaPresentacionUI
{
    partial class ForgotPasswordForm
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            guna2PanelCard = new Guna.UI2.WinForms.Guna2Panel();
            lblTitulo = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblInstruccion = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtEmail = new Guna.UI2.WinForms.Guna2TextBox();
            btnEnviar = new Guna.UI2.WinForms.Guna2Button();
            btnCancelar = new Guna.UI2.WinForms.Guna2Button();
            lblMensaje = new Guna.UI2.WinForms.Guna2HtmlLabel();
            guna2PanelCard.SuspendLayout();
            SuspendLayout();
            // 
            // guna2PanelCard
            // 
            guna2PanelCard.BackColor = Color.White;
            guna2PanelCard.Controls.Add(lblTitulo);
            guna2PanelCard.Controls.Add(lblInstruccion);
            guna2PanelCard.Controls.Add(txtEmail);
            guna2PanelCard.Controls.Add(btnEnviar);
            guna2PanelCard.Controls.Add(btnCancelar);
            guna2PanelCard.Controls.Add(lblMensaje);
            guna2PanelCard.CustomizableEdges = customizableEdges7;
            guna2PanelCard.Dock = DockStyle.Fill;
            guna2PanelCard.FillColor = Color.White;
            guna2PanelCard.Location = new Point(0, 0);
            guna2PanelCard.Margin = new Padding(4);
            guna2PanelCard.Name = "guna2PanelCard";
            guna2PanelCard.ShadowDecoration.CustomizableEdges = customizableEdges8;
            guna2PanelCard.ShadowDecoration.Depth = 40;
            guna2PanelCard.ShadowDecoration.Enabled = true;
            guna2PanelCard.Size = new Size(541, 419);
            guna2PanelCard.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(64, 64, 64);
            lblTitulo.Location = new Point(62, 39);
            lblTitulo.Margin = new Padding(4);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(353, 50);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Olvidé mi Contraseña";
            lblTitulo.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // lblInstruccion
            // 
            lblInstruccion.BackColor = Color.Transparent;
            lblInstruccion.Font = new Font("Segoe UI Semibold", 10F);
            lblInstruccion.ForeColor = Color.FromArgb(64, 64, 64);
            lblInstruccion.Location = new Point(62, 107);
            lblInstruccion.Margin = new Padding(4);
            lblInstruccion.Name = "lblInstruccion";
            lblInstruccion.Size = new Size(251, 30);
            lblInstruccion.TabIndex = 2;
            lblInstruccion.Text = "Ingrese su email registrado";
            // 
            // txtEmail
            // 
            txtEmail.BorderColor = Color.FromArgb(224, 224, 224);
            txtEmail.BorderRadius = 10;
            txtEmail.BorderThickness = 2;
            txtEmail.CustomizableEdges = customizableEdges1;
            txtEmail.DefaultText = "";
            txtEmail.FillColor = Color.FromArgb(249, 248, 243);
            txtEmail.Font = new Font("Segoe UI", 10F);
            txtEmail.Location = new Point(62, 149);
            txtEmail.Margin = new Padding(5, 7, 5, 7);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "ejemplo@gmail.com";
            txtEmail.SelectedText = "";
            txtEmail.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtEmail.Size = new Size(425, 58);
            txtEmail.TabIndex = 3;
            // 
            // btnEnviar
            // 
            btnEnviar.BorderRadius = 12;
            btnEnviar.CustomizableEdges = customizableEdges3;
            btnEnviar.FillColor = Color.FromArgb(248, 248, 246);
            btnEnviar.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            btnEnviar.ForeColor = Color.FromArgb(64, 64, 64);
            btnEnviar.Location = new Point(62, 232);
            btnEnviar.Margin = new Padding(4);
            btnEnviar.Name = "btnEnviar";
            btnEnviar.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnEnviar.Size = new Size(425, 69);
            btnEnviar.TabIndex = 4;
            btnEnviar.Text = "ENVIAR CÓDIGO";
            // 
            // btnCancelar
            // 
            btnCancelar.BorderRadius = 12;
            btnCancelar.CustomizableEdges = customizableEdges5;
            btnCancelar.FillColor = Color.FromArgb(178, 190, 195);
            btnCancelar.Font = new Font("Segoe UI Semibold", 10F);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(62, 316);
            btnCancelar.Margin = new Padding(4);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btnCancelar.Size = new Size(425, 53);
            btnCancelar.TabIndex = 5;
            btnCancelar.Text = "Cancelar";
            // 
            // lblMensaje
            // 
            lblMensaje.BackColor = Color.FromArgb(255, 230, 230);
            lblMensaje.Font = new Font("Segoe UI", 9.5F);
            lblMensaje.ForeColor = Color.FromArgb(205, 97, 85);
            lblMensaje.Location = new Point(62, 611);
            lblMensaje.Margin = new Padding(4);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(3, 2);
            lblMensaje.TabIndex = 6;
            lblMensaje.Text = null;
            lblMensaje.TextAlignment = ContentAlignment.MiddleCenter;
            lblMensaje.Visible = false;
            // 
            // ForgotPasswordForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(541, 419);
            Controls.Add(guna2PanelCard);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4);
            Name = "ForgotPasswordForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Recuperar Contraseña";
            Load += ForgotPasswordForm_Load;
            guna2PanelCard.ResumeLayout(false);
            guna2PanelCard.PerformLayout();
            ResumeLayout(false);
        }

        // Controles
        private Guna.UI2.WinForms.Guna2Panel guna2PanelCard;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTitulo;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblInstruccion;
        private Guna.UI2.WinForms.Guna2TextBox txtEmail;
        private Guna.UI2.WinForms.Guna2Button btnEnviar;
        private Guna.UI2.WinForms.Guna2Button btnCancelar;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblMensaje;
    }
}
