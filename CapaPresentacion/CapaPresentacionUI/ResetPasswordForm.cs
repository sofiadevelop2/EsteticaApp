using CapaDeNegocio;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CapaPresentacionUI
{
    public partial class ResetPasswordForm : Form
    {
        private readonly RecuperacionService _recuperacionService;

        public ResetPasswordForm(RecuperacionService recuperacionService)
        {
            _recuperacionService = recuperacionService;
            InitializeComponent();

            // Eventos seguros
            btnGuardar.Click += BtnGuardar_Click;
        }

        private async void BtnGuardar_Click(object sender, EventArgs e)
        {
            lblMensaje.Visible = false;

            if (string.IsNullOrWhiteSpace(txtToken.Text) ||
                string.IsNullOrWhiteSpace(txtPass.Text) ||
                string.IsNullOrWhiteSpace(txtConfirmar.Text))
            {
                MostrarError("Complete todos los campos.");
                return;
            }

            if (txtPass.Text != txtConfirmar.Text)
            {
                MostrarError("Las contraseñas no coinciden.");
                return;
            }

            lblMensaje.Text = "Validando código...";
            lblMensaje.Visible = true;
            lblMensaje.ForeColor = Color.FromArgb(64, 64, 64);

            try
            {
                bool exito = await _recuperacionService.RestablecerContrasenaAsync(
                    txtToken.Text.Trim(),
                    txtPass.Text.Trim());

                if (exito)
                {
                    MessageBox.Show("¡Contraseña actualizada correctamente!\n\nYa puede iniciar sesión con su nueva clave.",
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MostrarError("El código es inválido o ya expiró.");
                }
            }
            catch (Exception ex)
            {
                MostrarError("Error: " + ex.Message);
            }
        }

        private void MostrarError(string mensaje)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.ForeColor = Color.FromArgb(205, 97, 85);
            lblMensaje.Visible = true;
            txtToken.Focus();
        }

        private void ResetPasswordForm_Load(object sender, EventArgs e)
        {
            txtToken.Focus();
        }
    }
}