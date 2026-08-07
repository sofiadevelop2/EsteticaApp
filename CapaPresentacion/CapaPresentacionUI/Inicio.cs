using CapaEntidad;
using CapaEntidad.Config;
using CapaDeNegocio;
using CapaDeNegocio.Services;
using Guna.UI2.WinForms;
using System;
using System.Drawing;
using System.Windows.Forms;

using User = CapaEntidad.User;

namespace CapaPresentacionUI
{
    public partial class Inicio : Form
    {
        private readonly INavigationService _navigation;
        private readonly User _loggedUser;
        private readonly CashRegisterService _cashRegisterService;
        private readonly IAuditService _auditService;

        public static Inicio? Instance { get; private set; }

        private Panel pnlTopNav      = null!;
        private Panel pnlMainContent = null!;
        private Label lblUsuarioActual = null!;
        private Guna2Button btnCerrarSesion = null!;
        private Guna2ControlBox btnMinimizar = null!;

        public bool IsLoggingOut { get; private set; } = false;
        public INavigationService Navigation => _navigation;
        // Guard de re-entrada para evitar concurrencia de DbContext al refrescar el pill
        private bool _actualizandoEstadoCaja = false;

        public Inicio(Func<Panel, INavigationService> navigationFactory, User loggedUser, CashRegisterService cashRegisterService, IAuditService auditService)
        {
            Instance             = this;
            _loggedUser          = loggedUser;
            _cashRegisterService = cashRegisterService;
            _auditService        = auditService;

            ConfigurarLayout();

            _navigation = navigationFactory(pnlMainContent);
            _navigation.RegisterMainMenu(pnlTopNav, _loggedUser);

            FormClosing += Inicio_FormClosing;
            Load        += Inicio_Load;
        }

        private void ConfigurarLayout()
        {
            Text            = "AMELIA";
            Size            = new Size(1440, 900);
            WindowState     = FormWindowState.Maximized;
            StartPosition   = FormStartPosition.CenterScreen;
            BackColor       = UiTheme.GhostWhite;
            FormBorderStyle = FormBorderStyle.None;

            // ── Top Nav Bar ──────────────────────────────────────────
            pnlTopNav = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 58,
                BackColor = Color.White
            };
            pnlTopNav.Controls.Add(new Panel
            {
                Dock      = DockStyle.Bottom,
                Height    = 1,
                BackColor = UiTheme.AliceBlue
            });

            // Caja pill — anchored right
            btnCerrarSesion = new Guna2Button
            {
                Text      = "Cerrar sesion",
                Font      = new Font(UiTheme.FontFamily, 8.5F, FontStyle.Bold),
                ForeColor = Color.White,
                FillColor = UiTheme.BtnPrimaryBg,
                Cursor    = Cursors.Hand,
                Size      = new Size(118, 34),
                Anchor    = AnchorStyles.Top | AnchorStyles.Right,
                BorderRadius = 10
            };
            btnCerrarSesion.HoverState.FillColor = UiTheme.BlackButtonHover;
            btnCerrarSesion.Click += (_, _) => CerrarSesion();
            pnlTopNav.Controls.Add(btnCerrarSesion);

            lblUsuarioActual = new Label
            {
                Text      = FormatearUsuarioActual(),
                AutoSize  = false,
                Font      = new Font(UiTheme.FontFamily, 8.5F, FontStyle.Bold),
                ForeColor = UiTheme.TextPrimary,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleRight,
                Anchor    = AnchorStyles.Top | AnchorStyles.Right
            };
            pnlTopNav.Controls.Add(lblUsuarioActual);

            // Boton minimizar: el shell es borderless (sin controles nativos de ventana), asi que
            // agregamos uno para poder mandar el sistema a la barra de tareas sin cerrarlo.
            btnMinimizar = new Guna2ControlBox
            {
                ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MinimizeBox,
                FillColor      = Color.Transparent,
                IconColor      = UiTheme.TextPrimary,
                Size           = new Size(34, 30),
                Anchor         = AnchorStyles.Top | AnchorStyles.Right,
                Cursor         = Cursors.Hand
            };
            pnlTopNav.Controls.Add(btnMinimizar);

            pnlTopNav.Resize += (_, _) => AjustarControlesUsuario();
            AjustarControlesUsuario();

            // ── Main Content ─────────────────────────────────────────
            pnlMainContent = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = UiTheme.GhostWhite
            };

            Controls.Add(pnlMainContent);
            Controls.Add(pnlTopNav);
        }

        private string FormatearUsuarioActual()
        {
            string nombre = !string.IsNullOrWhiteSpace(_loggedUser.FullName)
                ? _loggedUser.FullName
                : _loggedUser.Username ?? "Usuario";
            string rol = _loggedUser.Role?.Name ?? "";
            return string.IsNullOrWhiteSpace(rol) ? nombre : $"{nombre} - {rol}";
        }

        private void AjustarControlesUsuario()
        {
            if (pnlTopNav.ClientSize.Width <= 0) return;

            btnCerrarSesion.Location = new Point(pnlTopNav.ClientSize.Width - btnCerrarSesion.Width - 24, 12);
            lblUsuarioActual.Size = new Size(250, 34);
            lblUsuarioActual.Location = new Point(btnCerrarSesion.Left - lblUsuarioActual.Width - 14, 12);
            btnMinimizar.Location = new Point(lblUsuarioActual.Left - btnMinimizar.Width - 10, 14);

            btnCerrarSesion.BringToFront();
            lblUsuarioActual.BringToFront();
            btnMinimizar.BringToFront();
        }

        public async void CerrarSesion()
        {
            var open = await _cashRegisterService.GetOpenSessionAsync(_loggedUser.UserId);

            if (open != null)
            {
                var cfg = ConfigManager.Load();

                if (!cfg.PermitirCerrarSesionSinCaja)
                {
                    // Toggle DESACTIVADO → bloquear. Ofrecer atajo a la pantalla de Caja.
                    var res = MessageBox.Show(
                        "Debés cerrar la caja antes de cerrar sesión.\n\n¿Ir ahora a la pantalla de Caja para cerrarla?",
                        "Caja abierta",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (res == DialogResult.Yes)
                    {
                        try { _navigation.NavigateTo<frmCaja>(); }
                        catch { /* si falla la navegación, el usuario ve el menú */ }
                    }
                    return;
                }

                // Toggle ACTIVADO → advertir, si confirma auditar y proceder.
                if (MessageBox.Show(
                        "Vas a cerrar sesión con la caja todavía abierta.\n¿Continuar?",
                        "Confirmar cierre de sesión",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;

                try
                {
                    string detalle = $"Usuario '{_loggedUser.Username}' cerró sesión con caja abierta (Sesión de caja ID: {open.SessionId})";
                    _auditService.RegistrarLog(_loggedUser.UserId, _loggedUser.Username ?? "Usuario", "Sesión", "CERRAR SESIÓN SIN CAJA", detalle);
                }
                catch { /* no bloquear el logout si falla la auditoría */ }
            }
            else if (MessageBox.Show("¿Cerrar sesión?", "AMELIA", MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                return;
            }

            SesionActual.Cerrar();
            IsLoggingOut = true;
            Close();
        }

        private async void Inicio_Load(object? sender, EventArgs e)
        {
            _navigation.NavigateTo<frmAgenda>();
            await ActualizarEstadoCajaAsync();
        }

        public async System.Threading.Tasks.Task ActualizarEstadoCajaAsync()
        {
            if (_actualizandoEstadoCaja) return;
            _actualizandoEstadoCaja = true;
            try
            {
                await _cashRegisterService.GetOpenSessionAsync(_loggedUser.UserId);
                AjustarControlesUsuario();
            }
            catch { }
            finally { _actualizandoEstadoCaja = false; }
        }

        private async void Inicio_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (IsLoggingOut) return;
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                var open = await _cashRegisterService.GetOpenSessionAsync(_loggedUser.UserId);
                if (open != null &&
                    MessageBox.Show("Tienes la caja ABIERTA. ¿Salir de todos modos?", "Atención",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                    return;

                IsLoggingOut = true;
                FormClosing -= Inicio_FormClosing;
                Close();
            }
        }
    }
}
