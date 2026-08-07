using CapaDeNegocio;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CapaPresentacionUI
{
    public partial class ForgotPasswordForm : Form
    {
        private readonly RecuperacionService _recuperacionService;
        private readonly IServiceProvider _serviceProvider;

        public ForgotPasswordForm(RecuperacionService recuperacionService, IServiceProvider serviceProvider)
        {
            _recuperacionService = recuperacionService;
            _serviceProvider = serviceProvider;

            InitializeComponent();

            // Eventos seguros
            btnEnviar.Click += BtnEnviar_Click;
            btnCancelar.Click += (s, e) => Close();
        }

        private async void BtnEnviar_Click(object sender, EventArgs e)
        {
            lblMensaje.Visible = false;
            btnEnviar.Enabled = false;

            if (string.IsNullOrWhiteSpace(txtEmail.Text) || !txtEmail.Text.Contains("@"))
            {
                MostrarError("Ingrese un email válido.");
                btnEnviar.Enabled = true;
                return;
            }

            lblMensaje.Text = "Enviando código...";
            lblMensaje.ForeColor = Color.FromArgb(64, 64, 64);
            lblMensaje.Visible = true;

            try
            {
                bool enviado = await _recuperacionService.EnviarTokenRecuperacionAsync(txtEmail.Text.Trim());

                if (enviado)
                {
                    MessageBox.Show("Código enviado correctamente a su correo.\n\nRevise su bandeja de entrada (y spam).",
                        "Código Enviado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    Hide();
                    var resetForm = _serviceProvider.GetRequiredService<ResetPasswordForm>();
                    resetForm.ShowDialog();
                    Close();
                }
                else
                {
                    MostrarError("No se encontró ningún usuario con ese email.");
                }
            }
            catch (Exception ex)
            {
                MostrarError("Error: " + ex.Message);
            }
            finally
            {
                btnEnviar.Enabled = true;
            }
        }

        private void MostrarError(string mensaje)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.ForeColor = Color.FromArgb(205, 97, 85);
            lblMensaje.Visible = true;
            txtEmail.Focus();
        }

        private void ForgotPasswordForm_Load(object sender, EventArgs e)
        {
            txtEmail.Focus();
        }
    }
}