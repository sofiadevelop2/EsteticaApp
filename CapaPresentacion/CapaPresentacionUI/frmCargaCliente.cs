using CapaDeNegocio;
using CapaDeNegocio.Services;
using CapaEntidad;
using CapaEntidad.Enums;
using CapaPresentacionUI.Base;
using Guna.UI2.WinForms;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CapaPresentacionUI
{
    public partial class frmCargaCliente : SecureForm
    {
        private readonly ClienteService _clienteService;
        private Client? _clienteSeleccionado = null;
        public Client? ClienteCreado { get; private set; }
        public frmCargaCliente(ClienteService cs, PermissionService permissionService)
            : base(permissionService)
        {
            InitializeComponent();
            ModalHelper.HideCloseBoxes(this);
            btnCerrar.Visible = false;
            _clienteService = cs ?? throw new ArgumentNullException(nameof(cs));
            ConfigurarEventos();
        }

        private void ConfigurarEventos()
        {
            btnGuardar.Click += BtnGuardar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            btnCancelar.Click += (s, e) => this.Close();
            txtNombre.KeyPress += SoloLetras_KeyPress;

            chkActivo.CheckedChanged += (s, e) =>
            {
                labelEstado.Text = chkActivo.Checked ? "Cliente activo" : "Cliente inactivo";
            };
        }

        public void CargarDatos(Client c)
        {
            _clienteSeleccionado = c;
            lblTitulo.Text = "Editar Cliente";
            btnGuardar.Text = "Guardar cambios";
            btnEliminar.Visible = true;

            txtNombre.Text = $"{c.FirstName} {c.LastName}".Trim();
            txtContacto.Text = c.PhoneNumber ?? "";
            txtCorreo.Text = c.Email ?? "";
            txtDNI.Text = c.DNI ?? "";
            txtLimite.Text = c.CreditLimit.HasValue ? c.CreditLimit.Value.ToString("F0") : "";
            chkConsentimiento.Checked = c.InformedConsentSigned;
            chkActivo.Checked = c.IsActive;
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            string nombreCompleto = txtNombre.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombreCompleto))
            { Warn("El nombre completo es obligatorio.", txtNombre); return; }

            var partes = nombreCompleto.Split(new[] { ' ' }, 2, StringSplitOptions.RemoveEmptyEntries);
            if (partes.Length < 2)
            { Warn("Ingrese nombre Y apellido separados por un espacio (ej: María González).", txtNombre); return; }

            if (!Validaciones.EsNombreValido(partes[0]))
            { Warn(Validaciones.MensajeNombreInvalido("El nombre"), txtNombre); return; }
            if (!Validaciones.EsNombreValido(partes[1]))
            { Warn(Validaciones.MensajeNombreInvalido("El apellido"), txtNombre); return; }

            if (string.IsNullOrWhiteSpace(txtContacto.Text))
            { Warn("El teléfono es obligatorio.", txtContacto); return; }
            if (!Validaciones.EsTelefonoValido(txtContacto.Text))
            { Warn(Validaciones.MensajeTelefonoInvalido(), txtContacto); return; }

            if (!string.IsNullOrWhiteSpace(txtCorreo.Text) && !Validaciones.EsEmailValido(txtCorreo.Text))
            { Warn(Validaciones.MensajeEmailInvalido(), txtCorreo); return; }

            string dniRaw = txtDNI.Text.Trim();
            if (!string.IsNullOrWhiteSpace(dniRaw) && !Validaciones.EsDNIArgentinaValido(dniRaw))
            { Warn("El DNI debe contener entre 7 y 8 dígitos (ej: 12.345.678).", txtDNI); return; }

            // Límite de compras — opcional. Vacío = sin límite.
            decimal? limite = null;
            string limiteRaw = txtLimite.Text.Trim();
            if (!string.IsNullOrWhiteSpace(limiteRaw))
            {
                if (!decimal.TryParse(limiteRaw, out decimal parsed) || parsed < 0)
                { Warn("El límite de compras debe ser un número mayor o igual a 0. Dejalo vacío para sin límite.", txtLimite); return; }
                limite = parsed;
            }

            try
            {
                var c = _clienteSeleccionado ?? new Client { CreatedAt = DateTime.Now };
                c.FirstName = partes[0];
                c.LastName = partes[1];
                c.PhoneNumber = txtContacto.Text.Trim();
                c.Email = txtCorreo.Text.Trim();
                c.DNI = Validaciones.NormalizarDNI(dniRaw);   // obligatorio: el service valida presencia
                c.CreditLimit = limite;
                c.InformedConsentSigned = chkConsentimiento.Checked;
                c.IsActive = chkActivo.Checked;

                _clienteService.GuardarCliente(c, SesionActual.Usuario.UserId, SesionActual.Usuario.Username);
                ClienteCreado = c;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "No se pudo guardar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (_clienteSeleccionado == null) return;
            string nombre = $"{_clienteSeleccionado.FirstName} {_clienteSeleccionado.LastName}";

            var resp = MessageBox.Show(
                $"¿Qué desea hacer con el cliente '{nombre}'?\n\n" +
                "[Sí]       → Desactivar  (recomendado — conserva el historial)\n" +
                "[No]       → Eliminar permanentemente\n" +
                "[Cancelar] → Volver sin cambios",
                "Eliminar cliente", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (resp == DialogResult.Cancel) return;

            try
            {
                if (resp == DialogResult.Yes)
                {
                    _clienteService.CambiarEstado(_clienteSeleccionado.ClientId,
                        SesionActual.Usuario.UserId, SesionActual.Usuario.Username);
                    MessageBox.Show(
                        $"'{nombre}' fue desactivado.\nPuede reactivarlo desde la lista cuando sea necesario.",
                        "Cliente desactivado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var confirmar = MessageBox.Show(
                        $"¿Confirma la eliminación PERMANENTE de '{nombre}'?\n\nEsta acción no se puede deshacer.",
                        "Confirmar eliminación definitiva", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (confirmar != DialogResult.Yes) return;

                    _clienteService.EliminarDefinitivo(_clienteSeleccionado.ClientId,
                        SesionActual.Usuario.UserId, SesionActual.Usuario.Username);
                    MessageBox.Show($"'{nombre}' fue eliminado permanentemente.",
                        "Eliminado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Operación bloqueada", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private static void Warn(string msg, Control foco)
        {
            MessageBox.Show(msg, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            foco?.Focus();
        }

        private static void SoloLetras_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) &&
                e.KeyChar != ' ' && e.KeyChar != '\'' && e.KeyChar != '-')
                e.Handled = true;
        }

        protected override Module GetCurrentModule() => Module.Clientes;

        protected override void ConfigureUIByPermissions()
        {
            base.ConfigureUIByPermissions();
            if (_currentUser.RoleId == RolIds.Recepcionista)
            {
                btnEliminar.Visible = false;
            }
        }
    }
}
