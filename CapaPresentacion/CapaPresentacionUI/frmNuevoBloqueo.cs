using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CapaDeNegocio;
using CapaDeNegocio.Services;
using CapaEntidad;

namespace CapaPresentacionUI
{
    public partial class frmNuevoBloqueo : Form
    {
        private readonly ProfessionalService _profService;
        private readonly ReservationService _reservaService;

        private Reservation? _bloqueo;
        private List<ProfesionalItem> _profesionalItems = [];

        public frmNuevoBloqueo(
            ProfessionalService profService,
            ProfessionalScheduleService scheduleService,
            ReservationService reservaService)
        {
            _profService    = profService;
            _reservaService = reservaService;

            InitializeComponent();
            ConfigurarEventos();
            CargarProfesionales();

            pnlTop.MouseDown += (_, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    NativeMethods.ReleaseCapture();
                    NativeMethods.SendMessage(Handle, 0x112, 0xF012, 0);
                }
            };
        }

        private static DateTime NextHalfHour(DateTime from)
        {
            var t = from.AddSeconds(-from.Second).AddMilliseconds(-from.Millisecond);
            int extra = 30 - (t.Minute % 30);
            return extra == 30 ? t : t.AddMinutes(extra);
        }

        private void ConfigurarEventos()
        {
            btnCancelar.Click += (s, e) => Close();
            btnGuardar.Click  += BtnGuardar_Click;
            btnEliminar.Click += BtnEliminar_Click;

            dtpInicio.ValueChanged += (s, e) =>
            {
                if (dtpFin.Value <= dtpInicio.Value || dtpFin.Value > dtpInicio.Value.AddHours(3))
                    dtpFin.Value = dtpInicio.Value.AddHours(1);
            };
        }

        private void CargarProfesionales()
        {
            _profesionalItems = [
                new ProfesionalItem(null),
                .._profService.ListarActivos().Select(p => new ProfesionalItem(p))
            ];

            cboProfesional.DataSource    = _profesionalItems;
            cboProfesional.DisplayMember = "Display";
            cboProfesional.ValueMember   = "Id";
        }

        public void CargarParaNuevo(int professionalId, DateTime fechaSugerida)
        {
            if (fechaSugerida.TimeOfDay == TimeSpan.Zero)
                fechaSugerida = NextHalfHour(DateTime.Now);

            _bloqueo = new Reservation
            {
                ProfessionalId = professionalId,
                Date           = fechaSugerida,
                IsBlock        = true
            };

            lblTitulo.Text  = "Bloqueo Horario";
            btnEliminar.Visible = false;
            dtpInicio.Value = fechaSugerida;
            dtpFin.Value    = fechaSugerida.AddHours(1);
            txtMotivo.Clear();

            if (professionalId > 0)
            {
                var item = _profesionalItems.FirstOrDefault(x => x.Id == professionalId);
                if (item != null) cboProfesional.SelectedItem = item;
            }
        }

        public void CargarParaEditar(Reservation bloqueo)
        {
            _bloqueo       = bloqueo;
            lblTitulo.Text = $"Editar Bloqueo #{bloqueo.ReservationId}";
            btnEliminar.Visible = true;

            dtpInicio.Value = bloqueo.Date;
            dtpFin.Value    = bloqueo.EndDate == default ? bloqueo.Date.AddHours(1) : bloqueo.EndDate;
            txtMotivo.Text  = bloqueo.BlockReason ?? "";

            if (bloqueo.ProfessionalId > 0)
            {
                var item = _profesionalItems.FirstOrDefault(x => x.Id == bloqueo.ProfessionalId);
                if (item != null) cboProfesional.SelectedItem = item;
            }
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (dtpFin.Value <= dtpInicio.Value)
            {
                MessageBox.Show("La fecha/hora de fin debe ser posterior al inicio.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var seleccionado = cboProfesional.SelectedItem as ProfesionalItem;
            bool todos = seleccionado?.Profesional == null;

            var profesionalesABloquear = todos
                ? _profService.ListarActivos()
                : [seleccionado!.Profesional!];

            if (profesionalesABloquear.Count == 0)
            {
                MessageBox.Show("No hay profesionales disponibles para bloquear.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string   motivo = txtMotivo.Text.Trim();
            DateTime inicio = dtpInicio.Value;
            DateTime fin    = dtpFin.Value;

            try
            {
                foreach (var prof in profesionalesABloquear)
                {
                    Reservation bloqueo;

                    if (!todos && _bloqueo != null && _bloqueo.ReservationId > 0)
                        bloqueo = _bloqueo;
                    else
                        bloqueo = new Reservation { IsBlock = true };

                    bloqueo.ProfessionalId = prof.ProfessionalId;
                    bloqueo.Date           = inicio;
                    bloqueo.EndDate        = fin;
                    bloqueo.BlockReason    = motivo;
                    bloqueo.IsBlock        = true;

                    _reservaService.GuardarReserva(bloqueo);
                }

                if (chkRepetir.Checked)
                {
                    MessageBox.Show(
                        "El bloqueo fue guardado.\n\nLa función de repetición automática estará disponible próximamente.",
                        "Bloqueo guardado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                if (ex.InnerException != null) msg += $"\n\nDetalle: {ex.InnerException.Message}";
                MessageBox.Show(msg, "Error al guardar bloqueo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (_bloqueo == null || _bloqueo.ReservationId == 0) return;
            if (MessageBox.Show("¿Desea eliminar este bloqueo?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                _reservaService.Eliminar(_bloqueo.ReservationId,
                    SesionActual.Usuario?.UserId, SesionActual.Usuario?.Username);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al eliminar bloqueo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private sealed class ProfesionalItem(Professional? profesional)
        {
            public Professional? Profesional => profesional;
            public int           Id          => profesional?.ProfessionalId ?? 0;
            public string        Display     => profesional?.FullName ?? "Todos los profesionales";
        }
    }
}
