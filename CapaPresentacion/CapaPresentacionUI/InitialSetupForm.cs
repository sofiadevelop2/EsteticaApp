using CapaDeNegocio;
using CapaEntidad;
using CapaDeDatos;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CapaPresentacionUI
{
    public partial class InitialSetupForm : Form
    {
        private readonly UsuarioService _usuarioService;
        private readonly RoleRepository _roleRepo;
        private readonly AuthService _authService;

        public bool SetupCompleted { get; private set; }
        public User CreatedUser { get; private set; }

        public InitialSetupForm(UsuarioService usuarioService, RoleRepository roleRepo, AuthService authService)
        {
            _usuarioService = usuarioService;
            _roleRepo = roleRepo;
            _authService = authService;

            InitializeComponent(); // Ahora usa el diseñador moderno

            // Eventos seguros
            btnCrear.Click += BtnCrear_Click;
            btnCancelar.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
        }

        private void BtnCrear_Click(object sender, EventArgs e)
        {
            lblMensaje.Visible = false;

            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MostrarError("Complete todos los campos obligatorios.");
                return;
            }

            if (txtPassword.Text != txtConfirmar.Text)
            {
                MostrarError("Las contraseñas no coinciden.");
                return;
            }

            try
            {
                var nuevoUsuario = new User
                {
                    FirstName   = txtNombre.Text.Trim(),
                    LastName    = txtApellido.Text.Trim(),
                    Email       = txtEmail.Text.Trim(),
                    PhoneNumber = txtTelefono.Text.Trim(),
                    Username    = txtUsername.Text.Trim(),
                    DNI         = string.IsNullOrWhiteSpace(txtDNI.Text) ? null : txtDNI.Text.Trim(),
                    IsActive    = true,
                    RoleId      = 1
                };

                _usuarioService.RegistrarPrimerAdministrador(nuevoUsuario, txtPassword.Text.Trim());

                CreatedUser = nuevoUsuario;
                SetupCompleted = true;

                MessageBox.Show("¡Administrador creado exitosamente!\n\nAhora puede iniciar sesión.",
                    "Configuración Finalizada", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MostrarError("Error: " + ex.Message);
            }
        }

        private void MostrarError(string mensaje)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.Visible = true;
            txtNombre.Focus();
        }

        private void InitialSetupForm_Load(object sender, EventArgs e)
        {
            txtNombre.Focus();
        }

        private void lblTitulo_Click(object sender, EventArgs e)
        {

        }
    }
}