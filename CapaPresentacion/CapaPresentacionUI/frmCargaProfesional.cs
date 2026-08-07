using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CapaDeNegocio;
using CapaEntidad;
using CapaPresentacionUI.Common;
using Guna.UI2.WinForms;

namespace CapaPresentacionUI
{
    public partial class frmCargaProfesional : Form
    {
        private readonly ProfessionalService _profService;
        private readonly ServicioService _servicioService;
        private readonly UsuarioService _usuarioService;
        private Professional? _profSeleccionado;
        private readonly List<int> _especialidadesSeleccionadas = new();

        public frmCargaProfesional(ProfessionalService profService, ServicioService servicioService, UsuarioService usuarioService)
        {
            InitializeComponent();
            ModalHelper.HideCloseBoxes(this);
            _profService = profService ?? throw new ArgumentNullException(nameof(profService));
            _servicioService = servicioService ?? throw new ArgumentNullException(nameof(servicioService));
            _usuarioService = usuarioService ?? throw new ArgumentNullException(nameof(usuarioService));
            BackColor = Color.FromArgb(255, 253, 249);

            txtNombre.KeyPress += SoloLetras_KeyPress;
            btnCancelar.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
        }

        private void frmCargaProfesional_Load(object sender, EventArgs e)
        {
            CargarEspecialidades();

            if (_profSeleccionado != null)
            {
                lblTitulo.Text = "Editando Profesional";
                btnGuardar.Text = "Guardar cambios";
                btnEliminar.Visible = true;

                txtNombre.Text = $"{_profSeleccionado.FirstName} {_profSeleccionado.LastName}".Trim();
                txtEmail.Text = _profSeleccionado.Email ?? "";
                txtTelefono.Text = _profSeleccionado.PhoneNumber ?? "";
                txtMatricula.Text = _profSeleccionado.Matricula ?? "";
                txtDNI.Text = _profSeleccionado.DNI ?? "";
                chkEstado.Checked = _profSeleccionado.IsActive;
            }
            else
            {
                lblTitulo.Text = "Nuevo Profesional";
                btnGuardar.Text = "Crear profesional";
                btnEliminar.Visible = false;
                chkEstado.Checked = true;
            }

            CargarComboUsuarios();
        }

        private void CargarComboUsuarios()
        {
            var usuarios = _usuarioService.ObtenerPorRol(RolIds.StaffProfesional);
            cboUsuario.Items.Clear();
            cboUsuario.Items.Add(new ComboItem { Id = null, Nombre = "(Sin vincular)" });

            foreach (var u in usuarios)
                cboUsuario.Items.Add(new ComboItem { Id = u.UserId, Nombre = u.Username });

            cboUsuario.DisplayMember = "Nombre";

            if (_profSeleccionado?.UserId != null)
            {
                var item = cboUsuario.Items.Cast<ComboItem>()
                                     .FirstOrDefault(i => i.Id == _profSeleccionado.UserId);
                cboUsuario.SelectedItem = item ?? cboUsuario.Items[0];
            }
            else
            {
                cboUsuario.SelectedIndex = 0;
            }
        }

        private class ComboItem
        {
            public int? Id { get; set; }
            public string Nombre { get; set; } = "";
            public override string ToString() => Nombre;
        }

        public void CargarDatos(Professional p) => _profSeleccionado = p;

        private void CargarEspecialidades()
        {
            flpEspecialidades.Controls.Clear();
            _especialidadesSeleccionadas.Clear();

            var categorias = _servicioService.ListarCategorias().Where(c => c.IsForServices).ToList();
            var idsActuales = new HashSet<int>();

            if (_profSeleccionado?.Services != null)
            {
                foreach (var servicio in _profSeleccionado.Services)
                {
                    idsActuales.Add(servicio.CategoryId);
                }
            }

            foreach (var categoria in categorias)
            {
                var btn = ButtonFactory.ChipNeutral(categoria.Name);
                btn.BorderRadius = 16;
                btn.Font = new Font("Segoe UI", 9F);
                btn.Tag = categoria.CategoryId;
                btn.Checked = idsActuales.Contains(categoria.CategoryId);
                btn.AutoSize = true;

                if (btn.Checked)
                {
                    _especialidadesSeleccionadas.Add(categoria.CategoryId);
                }

                btn.Click += (s, e) =>
                {
                    int id = (int)btn.Tag;
                    if (btn.Checked)
                    {
                        if (!_especialidadesSeleccionadas.Contains(id))
                        {
                            _especialidadesSeleccionadas.Add(id);
                        }
                    }
                    else
                    {
                        _especialidadesSeleccionadas.Remove(id);
                    }
                };

                flpEspecialidades.Controls.Add(btn);
            }

            // Ajustar alto del contenedor para acomodar chips con wrap
            int chipsH = flpEspecialidades.GetPreferredSize(new Size(flpEspecialidades.Width, 0)).Height;
            flpEspecialidades.Height = chipsH;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombreCompleto = txtNombre.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombreCompleto))
            {
                Warn("El nombre completo es obligatorio.", txtNombre);
                return;
            }

            var partes = nombreCompleto.Split(new[] { ' ' }, 2, StringSplitOptions.RemoveEmptyEntries);
            if (partes.Length < 2)
            {
                Warn("Ingrese nombre y apellido separados por un espacio.", txtNombre);
                return;
            }

            if (!Validaciones.EsNombreValido(partes[0]))
            {
                Warn(Validaciones.MensajeNombreInvalido("El nombre"), txtNombre);
                return;
            }

            if (!Validaciones.EsNombreValido(partes[1]))
            {
                Warn(Validaciones.MensajeNombreInvalido("El apellido"), txtNombre);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDNI.Text))
            {
                Warn("El DNI es obligatorio.", txtDNI);
                return;
            }

            if (!Validaciones.EsDNIArgentinaValido(txtDNI.Text))
            {
                Warn(Validaciones.MensajeDNIInvalido(), txtDNI);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMatricula.Text))
            {
                Warn("La matricula es obligatoria.", txtMatricula);
                return;
            }

            if (!Validaciones.EsMatriculaValida(txtMatricula.Text))
            {
                Warn(Validaciones.MensajeMatriculaInvalida(), txtMatricula);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                Warn("El telefono es obligatorio.", txtTelefono);
                return;
            }

            if (!Validaciones.EsTelefonoValido(txtTelefono.Text))
            {
                Warn(Validaciones.MensajeTelefonoInvalido(), txtTelefono);
                return;
            }

            if (!string.IsNullOrWhiteSpace(txtEmail.Text) && !Validaciones.EsEmailValido(txtEmail.Text))
            {
                Warn(Validaciones.MensajeEmailInvalido(), txtEmail);
                return;
            }

            if (_especialidadesSeleccionadas.Count == 0)
            {
                Warn("Debe seleccionar al menos una especialidad.", flpEspecialidades);
                return;
            }

            try
            {
                var servicios = _servicioService.BuscarServicios("", false);
                var serviceIds = servicios
                    .Where(s => _especialidadesSeleccionadas.Contains(s.CategoryId))
                    .Select(s => s.ServiceId)
                    .ToList();

                var profesional = _profSeleccionado ?? new Professional();
                profesional.FirstName = partes[0];
                profesional.LastName = partes[1];
                profesional.Email = txtEmail.Text.Trim();
                profesional.PhoneNumber = txtTelefono.Text.Trim();
                profesional.DNI = txtDNI.Text.Trim();
                profesional.Matricula = txtMatricula.Text.Trim().ToUpperInvariant();
                profesional.IsActive = chkEstado.Checked;

                if (cboUsuario.SelectedItem is ComboItem usuarioSeleccionado)
                    profesional.UserId = usuarioSeleccionado.Id;

                _profService.Guardar(profesional, serviceIds);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "No se pudo guardar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_profSeleccionado == null) return;

            string nombre = $"{_profSeleccionado.FirstName} {_profSeleccionado.LastName}";

            var resp = MessageBox.Show(
                $"Que desea hacer con el profesional '{nombre}'?\n\n" +
                "[Si]       -> Desactivar\n" +
                "[No]       -> Eliminar permanentemente\n" +
                "[Cancelar] -> Volver sin cambios",
                "Eliminar profesional",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (resp == DialogResult.Cancel) return;

            try
            {
                if (resp == DialogResult.Yes)
                {
                    _profService.CambiarEstado(_profSeleccionado.ProfessionalId);
                    MessageBox.Show(
                        $"'{nombre}' fue desactivado. Puede reactivarlo desde la lista.",
                        "Profesional desactivado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var confirmar = MessageBox.Show(
                        $"Esta acción eliminará a '{nombre}' de forma permanente y no se puede deshacer.\n\n¿Continuar?",
                        "Eliminación permanente",
                        MessageBoxButtons.OKCancel,
                        MessageBoxIcon.Warning);

                    if (confirmar != DialogResult.OK) return;

                    _profService.EliminarDefinitivo(_profSeleccionado.ProfessionalId);
                    MessageBox.Show($"'{nombre}' fue eliminado permanentemente.",
                        "Eliminado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Operacion bloqueada", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private static void Warn(string msg, Control foco)
        {
            MessageBox.Show(msg, "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            foco?.Focus();
        }

        private static void SoloLetras_KeyPress(object sender, KeyPressEventArgs e)
        {
            bool esControl = char.IsControl(e.KeyChar);
            bool esLetra = char.IsLetter(e.KeyChar);
            bool esPermitido = e.KeyChar == ' ' || e.KeyChar == '\'' || e.KeyChar == '-';
            if (!esControl && !esLetra && !esPermitido)
            {
                e.Handled = true;
            }
        }
    }
}
