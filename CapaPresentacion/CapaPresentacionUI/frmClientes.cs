using CapaDeNegocio;
using CapaDeNegocio.Services;
using CapaEntidad;
using CapaEntidad.Enums;
using CapaPresentacionUI.Base;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace CapaPresentacionUI
{
    public partial class frmClientes : SecureForm
    {
        private readonly ClienteService _clienteService;
        private readonly ReservationService _reservaService;
        private readonly VentaService _ventaService;
        private readonly CapaDeNegocio.Services.ConsentimientoService _consentimientoService;

        private List<ClienteViewModel> _cacheTotal = new();
        private ClienteViewModel? _seleccionado = null;
        private bool _sincronizandoSeleccion = false;
        private readonly Action _onClientesCambiados;

        public frmClientes(ClienteService cs, ReservationService rs, VentaService vs,
            PermissionService permissionService,
            CapaDeNegocio.Services.ConsentimientoService consentimientoService)
            : base(permissionService)
        {
            InitializeComponent();
            _clienteService = cs ?? throw new ArgumentNullException(nameof(cs));
            _reservaService = rs;
            _ventaService = vs;
            _consentimientoService = consentimientoService ?? throw new ArgumentNullException(nameof(consentimientoService));

            _onClientesCambiados = () =>
            {
                if (InvokeRequired) Invoke(CargarDatos);
                else CargarDatos();
            };
            _clienteService.OnClientesChanged += _onClientesCambiados;

            ConfigurarUI();
            this.Load += (s, e) => { this.Dock = DockStyle.Fill; CargarDatos(); };
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _clienteService.OnClientesChanged -= _onClientesCambiados;
            base.OnFormClosed(e);
        }

        private void ConfigurarUI()
        {
            ConfigurarColumnas();
            ConfigurarFiltros();
            ConfigurarEventos();
            ConfigurarPaleta();

            btnHistorial.Enabled = false;
            AjustarBotonesTop();
            AjustarFiltros();
            pnlTop.SizeChanged     += (s, e) => AjustarBotonesTop();
            pnlFiltros.SizeChanged += (s, e) => AjustarFiltros();
            this.Shown             += (s, e) => { AjustarBotonesTop(); AjustarFiltros(); };
        }

        private void AjustarFiltros()
        {
            pnlEstadoToggle.Location = new Point(
                pnlFiltros.Width - pnlEstadoToggle.Width - 32,
                pnlEstadoToggle.Location.Y);
        }

        private void AjustarBotonesTop()
        {
            int right = pnlTop.Width - pnlTop.Padding.Right;
            int btnY  = (pnlTop.Height - btnNuevo.Height) / 2;
            btnNuevo.Location      = new Point(right - btnNuevo.Width, btnY);
            btnHistorial.Location  = new Point(btnNuevo.Left - 8 - btnHistorial.Width, btnY);
        }

        private void ConfigurarColumnas()
        {
            dgvClientes.Columns.Clear();
            dgvClientes.AutoGenerateColumns = false;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DataGridViewStyler.ApplyModernStyle(dgvClientes);

            var colNombre = new DataGridViewTextBoxColumn { Name = "Cliente", DataPropertyName = "NombreCompleto", HeaderText = "CLIENTE", FillWeight = 150 };
            var colContacto = new DataGridViewTextBoxColumn { Name = "Contacto", DataPropertyName = "Telefono", HeaderText = "CONTACTO", FillWeight = 100 };
            var colEmail = new DataGridViewTextBoxColumn { Name = "Email", DataPropertyName = "Email", HeaderText = "CORREO", FillWeight = 150 };
            var colDNI = new DataGridViewTextBoxColumn { Name = "DNI", DataPropertyName = "DNIFormateado", HeaderText = "DNI", FillWeight = 90 };
            var colFecha = new DataGridViewTextBoxColumn { Name = "Alta", DataPropertyName = "FechaAlta", HeaderText = "FECHA ALTA", FillWeight = 100 };
            var colVisitas = new DataGridViewTextBoxColumn { Name = "Visitas", DataPropertyName = "TotalVisitas", HeaderText = "VISITAS", FillWeight = 60 };
            var colUltima = new DataGridViewTextBoxColumn { Name = "Ultima", DataPropertyName = "UltimaVisita", HeaderText = "ÚLTIMA VISITA", FillWeight = 100 };
            var colSaldo = new DataGridViewTextBoxColumn { Name = "Saldo", DataPropertyName = "Saldo", HeaderText = "SALDO FALTANTE", FillWeight = 100 };
            var colEstado = new DataGridViewTextBoxColumn { Name = "Estado", DataPropertyName = "IsActive", HeaderText = "ESTADO", FillWeight = 75 };

            dgvClientes.Columns.AddRange(colNombre, colContacto, colEmail, colDNI, colFecha, colVisitas, colUltima, colSaldo, colEstado);

            dgvClientes.CellFormatting += DgvClientes_CellFormatting;
            dgvClientes.SelectionChanged += (s, e) => MostrarDetalleSeleccionado();
        }

        private void ConfigurarEventos()
        {
            btnNuevo.Click += (s, e) => AbrirModal(null);
            btnHistorial.Click += (s, e) => { if (_seleccionado != null) AbrirHistorial(_seleccionado.Source); };

            var timer = new System.Windows.Forms.Timer { Interval = 300 };
            timer.Tick += (s, e) => { timer.Stop(); AplicarFiltros(); };
            txtBuscar.TextChanged += (s, e) => { timer.Stop(); timer.Start(); };

            btnActivos.Click += (s, e) => AplicarFiltros();
            btnInactivos.Click += (s, e) => AplicarFiltros();
            btnConDeuda.Click += (s, e) => AplicarFiltros();
            btnConAlergias.Click += (s, e) => AplicarFiltros();
            cboConsentimientos.SelectedIndexChanged += (s, e) => AplicarFiltros();

            dgvClientes.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    MostrarDetalleSeleccionado();
            };

            dgvClientes.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && dgvClientes.Rows[e.RowIndex].DataBoundItem is ClienteViewModel vm)
                    AbrirModal(vm.Source);
            };
        }

        private void ConfigurarFiltros()
        {
            cboConsentimientos.Items.Clear();
            cboConsentimientos.Items.AddRange(new object[]
            {
                "Todos los consentimientos",
                "Consentimiento al dia",
                "Consentimiento pendiente"
            });
            cboConsentimientos.SelectedIndex = 0;
        }

        private void ConfigurarPaleta()
        {
            // Backgrounds (Dock no los maneja en panels anidados con BackColor distinto)
            BackColor              = UiTheme.GhostWhite;
            pnlPrincipal.BackColor = UiTheme.GhostWhite;
            pnlTop.BackColor       = UiTheme.GhostWhite;
            pnlFiltros.BackColor   = UiTheme.GhostWhite;
            pnlContenido.BackColor = UiTheme.GhostWhite;

            // Anchor None para reposicionar desde AjustarBotonesTop
            btnNuevo.Anchor     = AnchorStyles.None;
            btnHistorial.Anchor = AnchorStyles.None;
            // Estilos y colores: definidos en Designer vía factories — no sobreescribir.
        }

        private void CargarDatos()
        {
            try
            {
                var activos   = _clienteService.BuscarClientes("", false);
                var inactivos = _clienteService.BuscarClientes("", true);
                var todos     = activos.Concat(inactivos).ToList();

                // Batch-load stats
                var ids = todos.Select(c => c.ClientId).ToList();

                // Saldo unificado: misma lógica que frmHistorialCliente (vía ClienteService)
                var deudasPorCliente = _clienteService.ObtenerDeudaDetalladaBatch(ids);
                var saldoPorCliente = ids.ToDictionary(
                    id => id,
                    id => deudasPorCliente.TryGetValue(id, out var d) ? d.Total : 0m);

                // Visitas y última visita siguen viniendo del resumen de reservas
                var reservasResumen = _reservaService?.ObtenerResumenParaClientes(ids) ?? new();

                var visitasPorCliente = reservasResumen
                    .GroupBy(r => r.ClientId)
                    .ToDictionary(g => g.Key, g => g.Count());

                var ultimaPorCliente = reservasResumen
                    .GroupBy(r => r.ClientId)
                    .ToDictionary(g => g.Key, g => g.Max(r => r.Date) as DateTime?);

                _cacheTotal = todos.Select(c =>
                {
                    saldoPorCliente.TryGetValue(c.ClientId, out decimal saldo);
                    visitasPorCliente.TryGetValue(c.ClientId, out int visitas);
                    ultimaPorCliente.TryGetValue(c.ClientId, out DateTime? ultima);

                    return new ClienteViewModel
                    {
                        Source              = c,
                        NombreCompleto      = $"{c.FirstName} {c.LastName}",
                        Telefono            = c.PhoneNumber ?? "-",
                        Email               = c.Email ?? "-",
                        DNIFormateado       = FormatearDNI(c.DNI),
                        FechaAlta           = c.CreatedAt?.ToString("dd/MM/yyyy") ?? "-",
                        TotalVisitas        = visitas,
                        UltimaVisita        = ultima?.ToString("dd/MM/yyyy") ?? "-",
                        Saldo               = saldo,
                        IsActive            = c.IsActive,
                        TieneAlergias       = !string.IsNullOrEmpty(c.Allergies),
                        ConsentimientoAlDia = c.InformedConsentSigned
                    };
                }).OrderByDescending(x => x.Source.CreatedAt ?? DateTime.MinValue).ToList();

                AplicarFiltros();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private static string FormatearDNI(string? dni)
        {
            if (string.IsNullOrWhiteSpace(dni)) return "—";
            if (dni.Length == 8) return $"{dni[..2]}.{dni[2..5]}.{dni[5..]}";
            if (dni.Length == 7) return $"{dni[..1]}.{dni[1..4]}.{dni[4..]}";
            return dni;
        }

        private void AplicarFiltros()
        {
            var filtrados = _cacheTotal.AsEnumerable();

            // Texto
            string q = txtBuscar.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(q))
                filtrados = filtrados.Where(x => x.NombreCompleto.ToLower().Contains(q) || x.Telefono.Contains(q) || x.Email.ToLower().Contains(q) || x.DNIFormateado.Contains(q));

            // Estado (solo Activos / Inactivos)
            if (btnInactivos.Checked) filtrados = filtrados.Where(x => !x.IsActive);
            else filtrados = filtrados.Where(x => x.IsActive);

            // Chips
            if (btnConDeuda.Checked) filtrados = filtrados.Where(x => x.Saldo > 0);
            if (btnConAlergias.Checked) filtrados = filtrados.Where(x => x.TieneAlergias);

            string consentimiento = cboConsentimientos.SelectedItem?.ToString() ?? "Todos los consentimientos";
            if (consentimiento == "Consentimiento al dia")
                filtrados = filtrados.Where(x => x.ConsentimientoAlDia);
            else if (consentimiento == "Consentimiento pendiente")
                filtrados = filtrados.Where(x => !x.ConsentimientoAlDia);

            dgvClientes.DataSource = filtrados.ToList();
            LimpiarSeleccion();
        }

        private void MostrarDetalleSeleccionado()
        {
            if (_sincronizandoSeleccion) return;

            if (dgvClientes.CurrentRow?.DataBoundItem is not ClienteViewModel vm)
            {
                OcultarSeleccion();
                return;
            }

            _seleccionado = vm;
            btnHistorial.Enabled = true;
            btnHistorial.ForeColor = UiTheme.TextSecondary;
            btnHistorial.BorderColor = UiTheme.BorderLight;
        }

        private void LimpiarSeleccion()
        {
            _sincronizandoSeleccion = true;
            try
            {
                OcultarSeleccion();
                dgvClientes.ClearSelection();
            }
            finally
            {
                _sincronizandoSeleccion = false;
            }
        }

        private void OcultarSeleccion()
        {
            _seleccionado = null;
            btnHistorial.Enabled = false;
            btnHistorial.ForeColor = UiTheme.TextInactive;
            btnHistorial.BorderColor = UiTheme.BorderLight;
        }

        private void AbrirHistorial(Client c)
        {
            using var frm = new frmHistorialCliente(_clienteService, _reservaService, _ventaService, _consentimientoService);
            frm.CargarDatos(c.ClientId);
            frm.StartPosition = FormStartPosition.CenterParent;
            ModalHelper.ShowDimmed(this, frm);
            CargarDatos();
        }

        private void DgvClientes_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvClientes.Rows[e.RowIndex].DataBoundItem is not ClienteViewModel vm) return;
            var col = dgvClientes.Columns[e.ColumnIndex].Name;

            if (col == "Saldo" && vm.Saldo > 0) {
                e.Value = $"$ {vm.Saldo:N0}";
                e.CellStyle!.ForeColor = Color.FromArgb(239, 68, 68);
                e.CellStyle.Font = new Font(dgvClientes.Font ?? DefaultFont, FontStyle.Bold);
            }

            if (col == "Estado")
            {
                e.Value = vm.IsActive ? "Activo" : "Inactivo";
                e.CellStyle!.Font = new Font(dgvClientes.Font ?? DefaultFont, FontStyle.Bold);
                e.CellStyle.ForeColor = vm.IsActive ? UiTheme.StatusActiveFore : Color.FromArgb(183, 28, 28);
                e.FormattingApplied = true;
            }
        }

        private void AbrirModal(Client c)
        {
            using var frm = new frmCargaCliente(_clienteService, _permissionService);
            if (c != null) frm.CargarDatos(c);
            if (ModalHelper.ShowDimmed(this, frm) == DialogResult.OK) CargarDatos();
        }

        public class ClienteViewModel
        {
            public Client Source { get; set; } = null!;
            public string NombreCompleto { get; set; } = "";
            public string Telefono { get; set; } = "";
            public string Email { get; set; } = "";
            public string DNIFormateado { get; set; } = "";
            public string FechaAlta { get; set; } = "";
            public int TotalVisitas { get; set; }
            public string UltimaVisita { get; set; } = "";
            public decimal Saldo { get; set; }
            public bool IsActive { get; set; }
            public bool TieneAlergias { get; set; }
            public bool ConsentimientoAlDia { get; set; }
        }

        protected override Module GetCurrentModule() => Module.Clientes;
    }
}
