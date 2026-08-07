using CapaDeNegocio;
using CapaEntidad;
using CapaEntidad.Config;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace CapaPresentacionUI
{
    public partial class frmLogin : Form
    {
        private readonly UsuarioService _userService;
        private readonly IServiceProvider _serviceProvider;
        private PictureBox? _picLogoLocal;

        public User UsuarioAutenticado { get; private set; }

        public frmLogin(UsuarioService userService, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _userService = userService;
            _serviceProvider = serviceProvider;
            ConfigurarLogoLocal();

            // Vinculación segura (por si el designer falla)
            btnLogin.Click += BtnLogin_Click;
            btnCancelar.Click += BtnCancelar_Click;
            lnkOlvidePass.Click += LnkOlvidePass_Click;
            txtPass.KeyDown += txtPass_KeyDown;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;

            if (string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtPass.Text))
            {
                MostrarError("Ingrese usuario y contraseña.");
                return;
            }

            try
            {
                var user = _userService.Autenticar(txtUsuario.Text.Trim(), txtPass.Text.Trim());

                UsuarioAutenticado = user;

                try
                {
                    var auditService = _serviceProvider.GetRequiredService<AuditService>();
                    auditService.RegistrarLog(user.UserId, user.Username, "Sesión", "INICIO SESIÓN",
                        $"Usuario '{user.Username}' inició sesión desde el sistema");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error al registrar auditoría de login: {ex.Message}");
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ReglaNegocioException ex)
            {
                MostrarError(ex.Message);
            }
            catch (Exception ex)
            {
                MostrarError("Error inesperado: " + ex.Message);
            }
        }

        private void MostrarError(string mensaje)
        {
            lblError.Text = mensaje;
            lblError.Visible = true;
            txtUsuario.Focus();
        }

        private void LnkOlvidePass_Click(object sender, EventArgs e)
        {
            Hide();
            var frm = _serviceProvider.GetRequiredService<ForgotPasswordForm>();
            frm.ShowDialog();
            Show();
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void txtPass_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BtnLogin_Click(sender, e);
                e.SuppressKeyPress = true;
            }
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            CargarLogoLocal();
            txtUsuario.Focus();
        }

        private void ConfigurarLogoLocal()
        {
            Height = 640;
            guna2PanelCard.Height = 640;

            foreach (Control control in new Control[]
            {
                lblTitulo, lblUsuario, txtUsuario, lblPassword, txtPass,
                lnkOlvidePass, btnLogin, btnCancelar, lblError
            })
            {
                control.Top += 90;
            }

            _picLogoLocal = new PictureBox
            {
                BackColor = Color.White,
                Location = new Point(142, 28),
                Size = new Size(200, 96),
                SizeMode = PictureBoxSizeMode.Zoom,
                Visible = false
            };
            guna2PanelCard.Controls.Add(_picLogoLocal);
            _picLogoLocal.BringToFront();
        }

        private void CargarLogoLocal()
        {
            // Invalidamos cache así el logo/nombre del negocio se actualiza si se editó
            // recién desde Configuración (mismo patrón que TicketService y ConsentimientoService).
            ConfigManager.InvalidarCache();
            var cfg = ConfigManager.Load();

            // Nombre del negocio en el título — si no está configurado, dejamos
            // "Iniciar Sesión" como fallback (comportamiento anterior).
            if (!string.IsNullOrWhiteSpace(cfg.NombreNegocio))
                lblTitulo.Text = cfg.NombreNegocio;

            if (_picLogoLocal == null) return;

            try
            {
                if (string.IsNullOrWhiteSpace(cfg.LogoLocalPath) || !File.Exists(cfg.LogoLocalPath))
                {
                    _picLogoLocal.Visible = false;
                    return;
                }

                var anterior = _picLogoLocal.Image;
                _picLogoLocal.Image = null;
                anterior?.Dispose();

                using var original = Image.FromFile(cfg.LogoLocalPath);
                _picLogoLocal.Image = new Bitmap(original);
                _picLogoLocal.Visible = true;
            }
            catch
            {
                _picLogoLocal.Visible = false;
            }
        }
    }
}
