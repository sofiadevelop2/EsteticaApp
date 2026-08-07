using CapaDeNegocio;
using CapaDeNegocio.Services;
using CapaEntidad;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CapaPresentacionUI
{
    public partial class frmProfesionales : Form
    {
        private readonly ProfessionalService _profService;
        private readonly ServicioService _servicioService;
        private readonly ProfessionalScheduleService _scheduleService;
        private readonly UsuarioService _usuarioService;
        private int _filtroEstado = 1; // 1=Activos, 2=Inactivos
        private Professional? _seleccionado;
        private readonly Action _onProfesionalesCambiados;

        public frmProfesionales(ProfessionalService profService, ServicioService servicioService, UsuarioService usuarioService, ProfessionalScheduleService scheduleService)
        {
            InitializeComponent();
            _profService = profService ?? throw new ArgumentNullException(nameof(profService));
            _servicioService = servicioService ?? throw new ArgumentNullException(nameof(servicioService));
            _usuarioService = usuarioService ?? throw new ArgumentNullException(nameof(usuarioService));
            _scheduleService = scheduleService ?? throw new ArgumentNullException(nameof(scheduleService));

            _onProfesionalesCambiados = () =>
            {
                if (InvokeRequired) Invoke(CargarDatos);
                else CargarDatos();
            };
            _profService.OnProfesionalesChanged += _onProfesionalesCambiados;

            ConfigurarUI();
            Load += (s, e) => { Dock = DockStyle.Fill; CargarDatos(); };
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _profService.OnProfesionalesChanged -= _onProfesionalesCambiados;
            base.OnFormClosed(e);
        }

        private void ConfigurarUI()
        {
            AplicarTema();
            ConfigurarColumnas();
            ConfigurarEventos();
            ActualizarAcciones();
            AjustarBotonesTop();
            AjustarFiltros();
            pnlTop.SizeChanged     += (s, e) => AjustarBotonesTop();
            pnlFiltros.SizeChanged += (s, e) => AjustarFiltros();
            this.Shown             += (s, e) => { AjustarBotonesTop(); AjustarFiltros(); };
        }

        private void AjustarFiltros()
        {
            pnlEstado.Location = new Point(
                pnlFiltros.Width - pnlEstado.Width - 32,
                pnlEstado.Location.Y);
        }

        private void AjustarBotonesTop()
        {
            int right = pnlTop.Width - pnlTop.Padding.Right;
            int btnY = (pnlTop.Height - btnNuevo.Height) / 2;
            btnNuevo.Location = new Point(right - btnNuevo.Width, btnY);
            btnVerHorario.Location = new Point(btnNuevo.Left - 8 - btnVerHorario.Width, btnY);
        }

        private void AplicarTema()
        {
            BackColor = UiTheme.PageBackground;
            pnlPrincipal.BackColor = UiTheme.PageBackground;
            pnlTop.BackColor = UiTheme.PageBackground;
            pnlFiltros.BackColor = UiTheme.PageBackground;
            pnlContenido.BackColor = UiTheme.PageBackground;

            txtBuscar.FocusedState.BorderColor = UiTheme.FocusBorder;

            btnNuevo.Anchor = AnchorStyles.None;
            btnNuevo.FillColor = UiTheme.ButtonPrimary;
            btnNuevo.HoverState.FillColor = UiTheme.AccentPrimaryHover;
            btnNuevo.ForeColor = UiTheme.ButtonPrimaryText;
            btnNuevo.Size = new Size(178, 44);

            btnVerHorario.Anchor = AnchorStyles.None;
            btnVerHorario.FillColor = UiTheme.CardWhite;
            btnVerHorario.BorderColor = UiTheme.BorderLight;
            btnVerHorario.ForeColor = UiTheme.TextSecondary;
            btnVerHorario.Size = new Size(158, 40);
        }

        private void ConfigurarColumnas()
        {
            dgvProfesionales.Columns.Clear();
            dgvProfesionales.AutoGenerateColumns = false;
            DataGridViewStyler.ApplyModernStyle(dgvProfesionales);

            dgvProfesionales.Columns.Add(new DataGridViewTextBoxColumn { Name = "Nombre", HeaderText = "PROFESIONAL", DataPropertyName = "FullName", FillWeight = 160 });
            dgvProfesionales.Columns.Add(new DataGridViewTextBoxColumn { Name = "Telefono", HeaderText = "CONTACTO", DataPropertyName = "PhoneNumber", FillWeight = 120 });
            dgvProfesionales.Columns.Add(new DataGridViewTextBoxColumn { Name = "Email", HeaderText = "CORREO", DataPropertyName = "Email", FillWeight = 170 });
            dgvProfesionales.Columns.Add(new DataGridViewTextBoxColumn { Name = "DNI", HeaderText = "DNI", DataPropertyName = "DNI", FillWeight = 90 });
            dgvProfesionales.Columns.Add(new DataGridViewTextBoxColumn { Name = "Matricula", HeaderText = "MATRÍCULA", DataPropertyName = "Matricula", FillWeight = 80 });
            dgvProfesionales.Columns.Add(new DataGridViewTextBoxColumn { Name = "Especialidades", HeaderText = "ESPECIALIDADES", DataPropertyName = "EspecialidadesStr", FillWeight = 180 });
            dgvProfesionales.Columns.Add(new DataGridViewTextBoxColumn { Name = "Estado", HeaderText = "ESTADO", DataPropertyName = "IsActive", FillWeight = 90 });

            dgvProfesionales.CellFormatting += DgvProfesionales_CellFormatting;
            dgvProfesionales.SelectionChanged += (s, e) => SincronizarSeleccion();
            dgvProfesionales.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && dgvProfesionales.Rows[e.RowIndex].DataBoundItem is ProfesionalViewModel vm)
                    AbrirModal(vm.Source);
            };
        }

        private void ConfigurarEventos()
        {
            btnNuevo.Click += (s, e) => AbrirModal(null!);
            btnVerHorario.Click += (s, e) => AbrirHorarioSeleccionado();
            btnActivos.Click += (s, e) => { _filtroEstado = 1; CargarDatos(); };
            btnInactivos.Click += (s, e) => { _filtroEstado = 2; CargarDatos(); };

            var timer = new System.Windows.Forms.Timer { Interval = 350 };
            timer.Tick += (s, e) => { timer.Stop(); CargarDatos(); };
            txtBuscar.TextChanged += (s, e) => { timer.Stop(); timer.Start(); };
        }

        private void CargarDatos()
        {
            try
            {
                var lista = _profService.Buscar(txtBuscar.Text.Trim(), true);

                if (_filtroEstado == 1) lista = lista.Where(p => p.IsActive).ToList();
                else if (_filtroEstado == 2) lista = lista.Where(p => !p.IsActive).ToList();

                var vms = lista.OrderBy(p => p.FirstName)
                               .Select(p => new ProfesionalViewModel
                               {
                                   Source = p,
                                   FullName = p.FullName,
                                   PhoneNumber = p.PhoneNumber ?? "-",
                                   Email = p.Email ?? "-",
                                   DNI = p.DNI ?? "-",
                                   Matricula = p.Matricula ?? "-",
                                   EspecialidadesStr = p.Services != null && p.Services.Count > 0
                                                         ? string.Join(", ", p.Services.Select(s => s.Name).Distinct().Take(4))
                                                         : "-",
                                   IsActive = p.IsActive
                               }).ToList();

                dgvProfesionales.DataSource = null;
                dgvProfesionales.DataSource = vms;
                dgvProfesionales.ClearSelection();
                _seleccionado = null;
                ActualizarAcciones();
            }
            catch (Exception ex) { MessageBox.Show("Error al cargar: " + ex.Message); }
        }

        private void SincronizarSeleccion()
        {
            _seleccionado = dgvProfesionales.CurrentRow?.DataBoundItem is ProfesionalViewModel vm ? vm.Source : null;
            ActualizarAcciones();
        }

        private void ActualizarAcciones()
        {
            btnVerHorario.Enabled = _seleccionado != null;
            btnVerHorario.ForeColor = _seleccionado != null ? UiTheme.TextSecondary : UiTheme.TextInactive;
        }

        private void AbrirHorarioSeleccionado()
        {
            if (_seleccionado == null)
            {
                MessageBox.Show("Seleccione un profesional para ver o editar su horario.",
                    "Seleccionar profesional", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var frm = new frmHorarioProfesional(_scheduleService, _seleccionado);
            ModalHelper.ShowDimmed(this, frm);
        }

        private void DgvProfesionales_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvProfesionales.Rows[e.RowIndex].DataBoundItem is not ProfesionalViewModel vm) return;

            if (dgvProfesionales.Columns[e.ColumnIndex].Name == "Estado")
            {
                e.Value = vm.IsActive ? "Activo" : "Inactivo";
                e.CellStyle!.ForeColor = vm.IsActive ? UiTheme.StatusActiveFore : UiTheme.MistySteelText;
                e.CellStyle.Font = new Font(dgvProfesionales.Font ?? DefaultFont, FontStyle.Bold);
                e.FormattingApplied = true;
            }

            if (!vm.IsActive)
            {
                e.CellStyle!.BackColor = UiTheme.RowInactiveBackground;
                e.CellStyle.ForeColor = UiTheme.MistySteelText;
            }
        }

        private void AbrirModal(Professional? p)
        {
            using var frm = new frmCargaProfesional(_profService, _servicioService, _usuarioService);
            if (p != null) frm.CargarDatos(p);
            if (ModalHelper.ShowDimmed(this, frm) == DialogResult.OK) CargarDatos();
        }

        public class ProfesionalViewModel
        {
            public Professional? Source { get; set; }
            public string FullName { get; set; } = "";
            public string PhoneNumber { get; set; } = "";
            public string Email { get; set; } = "";
            public string DNI { get; set; } = "";
            public string Matricula { get; set; } = "";
            public string EspecialidadesStr { get; set; } = "";
            public bool IsActive { get; set; }
        }
    }
}
