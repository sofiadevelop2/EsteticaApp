using System;
using System.Drawing;
using System.Windows.Forms;
using CapaDeNegocio;
using CapaEntidad;

namespace CapaPresentacionUI
{
    public partial class frmCargaUsuario : Form
    {
        private readonly UsuarioService _usuarioService;
        private User? _editando = null;

        public frmCargaUsuario(UsuarioService usuarioService)
        {
            InitializeComponent();
            ModalHelper.HideCloseBoxes(this);
            this.Load += frmCargaUsuario_Load;
            btnCancelar.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            btnGuardar.Click += btnGuardar_Click;
            btnEliminar.Click += btnEliminar_Click;
            _usuarioService = usuarioService ?? throw new ArgumentNullException(nameof(usuarioService));
            btnEliminar.Visible = false;
        }

        private void frmCargaUsuario_Load(object? sender, EventArgs e)
        {
            CargarRoles();
            if (_editando != null)
            {
                lblTitulo.Text = "Editando Usuario";
                btnGuardar.Text = "Guardar Cambios";
                txtNombre.Text = $"{_editando.FirstName} {_editando.LastName}".Trim();
                txtUsername.Text = _editando.Username;
                txtEmail.Text = _editando.Email;
                txtTelefono.Text = _editando.PhoneNumber ?? "";
                txtDNI.Text = _editando.DNI ?? "";
                cboRol.SelectedValue = _editando.RoleId;
                chkEstado.Checked = _editando.IsActive;
                btnEliminar.Visible = true;

                // Botón resetear contraseña: solo admin editando otro usuario
                bool esAdmin = SesionActual.Usuario.RoleId == RolIds.AdministradorGeneral;
                bool esOtroUsuario = _editando.UserId != SesionActual.Usuario.UserId;
                if (esAdmin && esOtroUsuario)
                    AgregarBotonResetPassword();
            }
        }

        private void AgregarBotonResetPassword()
        {
            var btn = new Button
            {
                Text     = "Resetear contraseña",
                Width    = 160,
                Height   = btnEliminar.Height,
                Location = new Point(btnEliminar.Right + 8, btnEliminar.Top),
                ForeColor = Color.FromArgb(180, 83, 9),
                FlatStyle = FlatStyle.Flat,
                Cursor    = Cursors.Hand
            };
            btn.FlatAppearance.BorderColor = Color.FromArgb(180, 83, 9);
            btn.Click += (s, e) =>
            {
                string nueva = Microsoft.VisualBasic.Interaction.InputBox(
                    "Nueva contraseña (mínimo 6 caracteres):",
                    "Resetear contraseña", "");

                if (string.IsNullOrWhiteSpace(nueva)) return;

                try
                {
                    _usuarioService.ResetearPasswordAdmin(
                        _editando!.UserId,
                        nueva,
                        SesionActual.Usuario.RoleId,
                        SesionActual.Usuario.UserId,
                        SesionActual.Usuario.Username);

                    MessageBox.Show("Contraseña reseteada correctamente.", "Listo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            btnEliminar.Parent?.Controls.Add(btn);
        }

        public void CargarDatos(User u) => _editando = u;

        private void CargarRoles()
        {
            try
            {
                var roles = _usuarioService.ListarRoles();
                cboRol.DataSource = roles;
                cboRol.DisplayMember = "Name";
                cboRol.ValueMember = "RoleId";
                cboRol.SelectedIndex = -1;
            }
            catch { }
        }



        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            var partes = txtNombre.Text.Trim().Split(new char[] { ' ' }, 2, StringSplitOptions.RemoveEmptyEntries);
            if (partes.Length < 2) { Warn("Ingresá nombre Y apellido separados por un espacio (ej: Luciana Paredes).", txtNombre); return; }
            if (!CapaDeNegocio.Validaciones.EsNombreValido(partes[0]))
            { Warn(CapaDeNegocio.Validaciones.MensajeNombreInvalido("El nombre"), txtNombre); return; }
            if (!CapaDeNegocio.Validaciones.EsNombreValido(partes[1]))
            { Warn(CapaDeNegocio.Validaciones.MensajeNombreInvalido("El apellido"), txtNombre); return; }

            if (_editando == null && string.IsNullOrWhiteSpace(txtDNI.Text))
            { Warn("El DNI es obligatorio para nuevos usuarios.", txtDNI); return; }

            if (!string.IsNullOrWhiteSpace(txtDNI.Text) && !CapaDeNegocio.Validaciones.EsDNIArgentinaValido(txtDNI.Text))
            { Warn(CapaDeNegocio.Validaciones.MensajeDNIInvalido(), txtDNI); return; }

            if (string.IsNullOrWhiteSpace(txtUsername.Text)) { Warn("El usuario es obligatorio.", txtUsername); return; }
            if (string.IsNullOrWhiteSpace(txtEmail.Text)) { Warn("El email es obligatorio.", txtEmail); return; }
            if (!CapaDeNegocio.Validaciones.EsEmailValido(txtEmail.Text))
            { Warn(CapaDeNegocio.Validaciones.MensajeEmailInvalido(), txtEmail); return; }

            if (!string.IsNullOrWhiteSpace(txtTelefono.Text) && !CapaDeNegocio.Validaciones.EsTelefonoValido(txtTelefono.Text))
            { Warn(CapaDeNegocio.Validaciones.MensajeTelefonoInvalido(), txtTelefono); return; }

            if (cboRol.SelectedValue == null) { Warn("Seleccioná un rol.", cboRol); return; }
            if (_editando == null && string.IsNullOrWhiteSpace(txtPass.Text))
            { Warn("La contraseña es obligatoria para nuevos usuarios.", txtPass); return; }
            if (!string.IsNullOrWhiteSpace(txtPass.Text) && txtPass.Text != txtConfirmar.Text)
            { Warn("Las contraseñas no coinciden.", txtConfirmar); return; }

            try
            {
                var u = _editando ?? new User();
                u.FirstName = partes[0];
                u.LastName = partes[1];
                u.Username = txtUsername.Text.Trim();
                u.Email = txtEmail.Text.Trim();
                u.PhoneNumber = txtTelefono.Text.Trim();
                u.DNI = string.IsNullOrWhiteSpace(txtDNI.Text) ? null : txtDNI.Text.Trim();
                u.RoleId = (int)cboRol.SelectedValue;
                u.IsActive = chkEstado.Checked;

                _usuarioService.GuardarUsuario(u, txtPass.Text, txtConfirmar.Text,
                    SesionActual.Usuario.UserId, SesionActual.Usuario.Username);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object? sender, EventArgs e)
        {
            if (_editando == null) return;

            string nombre = $"{_editando.FirstName} {_editando.LastName}".Trim();
            var resp = MessageBox.Show(
                $"¿Qué desea hacer con el usuario '{nombre}'?\n\n" +
                "[Sí]       → Desactivar  (recomendado — conserva el historial)\n" +
                "[No]       → Eliminar permanentemente\n" +
                "[Cancelar] → Volver sin cambios",
                "Eliminar usuario", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (resp == DialogResult.Cancel) return;

            try
            {
                if (resp == DialogResult.Yes)
                {
                    _usuarioService.CambiarEstado(_editando.UserId, SesionActual.Usuario.UserId, SesionActual.Usuario.Username);
                    MessageBox.Show($"'{nombre}' fue desactivado.", "Desactivado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var confirmar = MessageBox.Show(
                        $"¿Confirma la eliminación PERMANENTE de '{nombre}'?\n\nEsta acción no se puede deshacer.",
                        "Confirmar eliminación definitiva", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (confirmar != DialogResult.Yes) return;

                    _usuarioService.EliminarDefinitivo(_editando.UserId, SesionActual.Usuario.UserId, SesionActual.Usuario.Username);
                    MessageBox.Show($"'{nombre}' fue eliminado permanentemente.", "Eliminado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Operación bloqueada", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private static void Warn(string msg, System.Windows.Forms.Control focus)
        {
            MessageBox.Show(msg, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            focus.Focus();
        }
    }
}