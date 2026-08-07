using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using CapaDeNegocio;
using CapaDeNegocio.Services;
using CapaEntidad;
using CapaEntidad.Config;
using CapaEntidad.Enums;
using CapaPresentacionUI.Base;
using Guna.UI2.WinForms;
using Microsoft.Extensions.DependencyInjection;

namespace CapaPresentacionUI
{
    public partial class frmNuevaReserva : SecureForm
    {
        private readonly ReservationService          _reservaService;
        private readonly ClienteService              _clienteService;
        private readonly ProfessionalService         _profService;
        private readonly ServicioService             _servService;
        private readonly ProfessionalScheduleService _scheduleService;
        private readonly IServiceProvider            _serviceProvider;

        private Reservation? _reserva;
        public  Reservation? ReservaParaCobrar { get; private set; }
        public  bool         AbrirOtraReserva  { get; private set; }

        private bool _hayCambios  = false;
        private bool _cargando    = false;
        private bool _profesionalCambiando = false;
        private string _estadoActual = ReservationStatus.Pendiente;

        // Autocompletar cliente
        private readonly ListBox _listBoxClientes     = new();
        private bool             _seleccionandoCliente = false;

        // Paleta de estado
        private static readonly Dictionary<string, (Color dot, Color bg, Color fg)> EstadoPaleta = new()
        {
            [ReservationStatus.Pendiente]  = (UiTheme.BadgePendingDot,    UiTheme.BadgePendingBg,    UiTheme.BadgePendingText),
            [ReservationStatus.Confirmado] = (UiTheme.BadgeConfirmedDot,  UiTheme.BadgeConfirmedBg,  UiTheme.BadgeConfirmedText),
            [ReservationStatus.EnCurso]    = (UiTheme.BadgeInProgressDot, UiTheme.BadgeInProgressBg, UiTheme.BadgeInProgressText),
            [ReservationStatus.Completado] = (UiTheme.BadgeActiveDot,     UiTheme.BadgeActiveBg,     UiTheme.BadgeActiveText),
            [ReservationStatus.Cancelado]  = (UiTheme.BadgeCanceledDot,   UiTheme.BadgeCanceledBg,   UiTheme.BadgeCanceledText),
        };

        public frmNuevaReserva(
            ReservationService rs,
            ClienteService cs,
            ProfessionalService ps,
            ServicioService ss,
            ProfessionalScheduleService scs,
            IServiceProvider sp,
            PermissionService permissionService)
            : base(permissionService)
        {
            _reservaService  = rs;
            _clienteService  = cs;
            _profService     = ps;
            _servService     = ss;
            _scheduleService = scs;
            _serviceProvider = sp;

            InitializeComponent();
            ConfigurarEventos();
            ConfigurarAutocompletarCliente();

            pnlTop.MouseDown += (_, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    NativeMethods.ReleaseCapture();
                    NativeMethods.SendMessage(Handle, 0x112, 0xF012, 0);
                }
            };
        }

        // ── Autocompletar cliente ────────────────────────────────────

        private void ConfigurarAutocompletarCliente()
        {
            _listBoxClientes.Visible     = false;
            _listBoxClientes.BorderStyle = BorderStyle.FixedSingle;
            _listBoxClientes.Font        = txtCliente.Font;
            _listBoxClientes.BackColor   = Color.White;
            _listBoxClientes.Cursor      = Cursors.Hand;
            _listBoxClientes.ItemHeight  = 26;
            _listBoxClientes.MouseDown  += ListBoxClientes_MouseDown;
            _listBoxClientes.KeyDown    += (s, e) => { if (e.KeyCode == Keys.Enter) SeleccionarClienteDeLista(); };

            // Add to the form (not pnlContenido) so the dropdown is never clipped by the panel
            this.Controls.Add(_listBoxClientes);
            _listBoxClientes.BringToFront();
        }

        // ── Eventos ──────────────────────────────────────────────────

        private void ConfigurarEventos()
        {
            btnCancelar.Click     += (s, e) => Close();
            btnGuardar.Click      += BtnGuardar_Click;
            btnNuevoCliente.Click += BtnNuevoCliente_Click;
            btnAgregarOtra.Click  += LblAgregarOtra_Click;
            btnEliminar.Click     += BtnEliminar_Click;
            btnCobrar.Click       += LblCobrar_Click;

            cboServicio.SelectedIndexChanged    += (s, e) => { ActualizarInfoServicio(); ActualizarSubtitulo(); MarcarCambio(); };
            cboProfesional.SelectedIndexChanged += (s, e) =>
            {
                if (_cargando || _profesionalCambiando) return;
                _profesionalCambiando = true;
                try
                {
                    FiltrarProfesionalesDisponibles();
                    CargarServiciosCombo();
                    MarcarCambio();
                }
                finally { _profesionalCambiando = false; }
            };
            dtpFecha.ValueChanged += (s, e) => { FiltrarProfesionalesDisponibles(); MarcarCambio(); };
            dtpHora.ValueChanged  += (s, e) => { FiltrarProfesionalesDisponibles(); MarcarCambio(); };
            txtCliente.TextChanged += TxtCliente_TextChanged;

            txtCliente.Leave += (s, e) =>
            {
                BeginInvoke(new Action(() =>
                {
                    if (!_seleccionandoCliente && !_listBoxClientes.Focused)
                        OcultarListaClientes();
                }));
            };

            this.FormClosing += FrmNuevaReserva_FormClosing;
        }

        private void MarcarCambio()
        {
            if (!_cargando) _hayCambios = true;
        }

        private void FrmNuevaReserva_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (!_hayCambios) return;
            if (DialogResult == DialogResult.OK || DialogResult == DialogResult.Yes) return;

            var r = MessageBox.Show(
                "¡Tenés cambios sin guardar!\n\nSi cerrás ahora, los cambios no se guardarán.",
                "Cambios sin guardar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (r == DialogResult.No) e.Cancel = true;
        }

        // ── Estado en cabecera ────────────────────────────────────────

        private void PnlEstadoBtn_Paint(object? sender, PaintEventArgs e)
        {
            var g    = e.Graphics;
            var rect = new Rectangle(0, 0, pnlEstadoBtn.Width - 1, pnlEstadoBtn.Height - 1);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            EstadoPaleta.TryGetValue(_estadoActual, out var pal);
            using var brushBg = new SolidBrush(pal.bg == default ? Color.FromArgb(239, 246, 255) : pal.bg);
            using var penBorder = new Pen(pal.dot == default ? Color.FromArgb(200, 210, 230) : Color.FromArgb(
                Math.Min(255, pal.dot.R + 60),
                Math.Min(255, pal.dot.G + 60),
                Math.Min(255, pal.dot.B + 60)), 1);

            using var path = RoundedRect(rect, 10);
            g.FillPath(brushBg, path);
            g.DrawPath(penBorder, path);
        }

        private void PnlEstadoBtn_Click(object? sender, EventArgs e)
        {
            if (_estadoActual == ReservationStatus.Completado) return;

            var menu = new ContextMenuStrip { ShowImageMargin = false };
            menu.Font = new Font("Segoe UI", 9.5F);

            // Solo los 3 estados que el sistema distingue de verdad. Confirmado/EnCurso eran
            // decorativos (mismo comportamiento que Pendiente: ocupan slot, cuentan como activos)
            // y se sacan del menu. Siguen existiendo en ReservationStatus y en el CHECK de BD, asi
            // que una reserva legacy con esos valores se muestra igual (EstadoPaleta los mapea).
            var estados = new[] { ReservationStatus.Pendiente, ReservationStatus.Completado, ReservationStatus.Cancelado };
            foreach (var est in estados)
            {
                EstadoPaleta.TryGetValue(est, out var pal);
                var item = new ToolStripMenuItem($"  {est}")
                {
                    ForeColor = pal.fg == default ? Color.Black : pal.fg,
                    Checked   = est == _estadoActual,
                    Tag       = est
                };
                item.Click += EstadoMenuItem_Click;
                menu.Items.Add(item);
            }

            menu.Show(pnlEstadoBtn, new Point(0, pnlEstadoBtn.Height));
        }

        private void EstadoMenuItem_Click(object? sender, EventArgs e)
        {
            var nuevoEstado = (sender as ToolStripMenuItem)?.Tag?.ToString() ?? "";
            if (nuevoEstado == _estadoActual || _reserva == null) return;

            if (nuevoEstado == ReservationStatus.Cancelado)
            {
                var conf = MessageBox.Show(
                    "¿Confirmás que querés cancelar este turno?",
                    "Cancelar turno", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (conf != DialogResult.Yes) return;
            }

            try
            {
                _reserva.Status = nuevoEstado;
                _reservaService.GuardarReserva(_reserva);

                var audit = _serviceProvider.GetService<IAuditService>();
                audit?.RegistrarLog(
                    SesionActual.Usuario?.UserId ?? 0,
                    SesionActual.Usuario?.Username ?? "",
                    "MODIFICAR_TURNO",
                    $"Turno #{_reserva.ReservationId} cambió a estado: {nuevoEstado}",
                    "Agenda");

                _hayCambios = false;
                ActualizarEstadoBtn(nuevoEstado);
                RenderizarFooterCobro(nuevoEstado);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cambiar estado: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarEstadoBtn(string estado)
        {
            _estadoActual = estado;
            EstadoPaleta.TryGetValue(estado, out var pal);

            lblEstadoDot.ForeColor    = pal.dot    == default ? Color.Gray                    : pal.dot;
            lblEstadoNombre.ForeColor = pal.fg     == default ? Color.FromArgb(30, 64, 175)   : pal.fg;
            pnlEstadoBtn.BackColor    = pal.bg     == default ? Color.FromArgb(239, 246, 255)  : pal.bg;
            lblEstadoNombre.Text      = estado;

            // Reposicionar flecha según ancho del texto
            int txtW = TextRenderer.MeasureText(estado, lblEstadoNombre.Font).Width;
            lblEstadoFlecha.Location = new Point(lblEstadoNombre.Left + txtW + 4, lblEstadoFlecha.Top);
            int panelW = lblEstadoFlecha.Right + 14;
            pnlEstadoBtn.Width = panelW;
            pnlEstadoBtn.Left  = pnlTop.Width - panelW - 16;

            pnlEstadoBtn.Invalidate();
        }

        private static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, radius * 2, radius * 2, 180, 90);
            path.AddArc(r.Right - radius * 2, r.Y, radius * 2, radius * 2, 270, 90);
            path.AddArc(r.Right - radius * 2, r.Bottom - radius * 2, radius * 2, radius * 2, 0, 90);
            path.AddArc(r.X, r.Bottom - radius * 2, radius * 2, radius * 2, 90, 90);
            path.CloseFigure();
            return path;
        }

        // ── Carga ────────────────────────────────────────────────────

        private static DateTime NextHalfHour(DateTime from)
        {
            var t = from.AddSeconds(-from.Second).AddMilliseconds(-from.Millisecond);
            int extra = 30 - (t.Minute % 30);
            return extra == 30 ? t : t.AddMinutes(extra);
        }

        public void CargarParaNueva(int professionalId, DateTime fechaHoraSugerida)
        {
            if (fechaHoraSugerida.TimeOfDay == TimeSpan.Zero)
                fechaHoraSugerida = NextHalfHour(DateTime.Now);

            _cargando = true;
            _reserva  = new Reservation
            {
                ProfessionalId = professionalId,
                Date           = fechaHoraSugerida,
                IsBlock        = false
            };

            lblTitulo.Text       = "Nueva Cita";
            lblSubtitulo.Text    = "";
            pnlEstadoBtn.Visible = false;

            CargarServiciosCombo();
            FiltrarProfesionalesDisponibles();
            CargarDatosEnPantalla();
            OcultarListaClientes();

            btnEliminar.Visible = false;
            btnCobrar.Visible   = false;

            _cargando   = false;
            _hayCambios = false;
        }

        public void CargarParaEditar(Reservation reserva)
        {
            _cargando = true;
            _reserva  = reserva;

            lblTitulo.Text = reserva.ClienteNombre != null
                ? $"Reserva de {reserva.ClienteNombre}"
                : $"Editar Cita #{reserva.ReservationId}";

            CargarServiciosCombo();
            FiltrarProfesionalesDisponibles();
            CargarDatosEnPantalla();
            OcultarListaClientes();

            btnEliminar.Visible  = true;
            pnlEstadoBtn.Visible = true;
            ActualizarEstadoBtn(reserva.Status ?? ReservationStatus.Pendiente);
            ActualizarSubtitulo();
            RenderizarFooterCobro(reserva.Status ?? ReservationStatus.Pendiente);

            _cargando   = false;
            _hayCambios = false;
        }

        private void CargarServiciosCombo()
        {
            var todos    = _servService.ListarActivos();
            var visibles = todos;

            // Filtrar por especialidades del profesional seleccionado
            // Si cboProfesional aún no tiene valor (durante la carga inicial), usar _reserva.ProfessionalId
            int? profId = cboProfesional.SelectedValue as int? ?? _reserva?.ProfessionalId;
            if (profId.HasValue && profId.Value > 0)
            {
                var profesional = _profService.ListarActivos().FirstOrDefault(p => p.ProfessionalId == profId.Value);
                if (profesional?.Services != null && profesional.Services.Any())
                {
                    var permitidos = profesional.Services.Select(s => s.ServiceId).ToHashSet();
                    visibles = todos.Where(s => permitidos.Contains(s.ServiceId)).ToList();
                }
            }

            // Preservar servicio original al editar (puede haber quedado fuera si el profesional cambió de especialidad)
            if (_reserva?.ServiceId is int actualId && visibles.All(s => s.ServiceId != actualId))
            {
                var actual = todos.FirstOrDefault(s => s.ServiceId == actualId);
                if (actual != null) visibles = visibles.Append(actual).ToList();
            }

            var items = visibles.Select(s => new ServicioItem(s)).ToList();
            var seleccionActual = cboServicio.SelectedValue as int?;

            cboServicio.DataSource    = items;
            cboServicio.DisplayMember = "Display";
            cboServicio.ValueMember   = "ServiceId";

            if (seleccionActual.HasValue && items.Any(i => i.ServiceId == seleccionActual.Value))
                cboServicio.SelectedValue = seleccionActual.Value;
        }

        private void FiltrarProfesionalesDisponibles()
        {
            if (_reserva == null) return;

            // Admin/Recepcionista ven todos los profesionales activos (sin filtro de horario laboral
            // — el operador decide si puede asignar fuera de horario).
            var disponibles = _profService.ListarActivos();

            // Profesional solo puede crear turnos para sí mismo
            if (_userRole == UserRole.Profesional)
                disponibles = disponibles.Where(p => p.UserId == _currentUser.UserId).ToList();

            var seleccionActual = cboProfesional.SelectedValue as int?;
            cboProfesional.DataSource    = disponibles;
            cboProfesional.DisplayMember = "FullName";
            cboProfesional.ValueMember   = "ProfessionalId";

            if (seleccionActual.HasValue && disponibles.Any(p => p.ProfessionalId == seleccionActual))
                cboProfesional.SelectedValue = seleccionActual;
        }

        private void CargarDatosEnPantalla()
        {
            if (_reserva == null) return;

            dtpFecha.Value = _reserva.Date.Date;
            dtpHora.Value  = _reserva.Date;

            if (_reserva.ServiceId.HasValue)
                cboServicio.SelectedValue = _reserva.ServiceId.Value;

            if (cboProfesional.DataSource != null)
                cboProfesional.SelectedValue = _reserva.ProfessionalId;

            if (_reserva.ClientId.HasValue)
            {
                var cliente = _clienteService.ObtenerPorId(_reserva.ClientId.Value);
                if (cliente != null)
                {
                    txtCliente.Text  = cliente.FullName;
                    txtCliente.Tag   = cliente.ClientId;
                    txtTelefono.Text = cliente.PhoneNumber ?? "";
                }
            }

            OcultarListaClientes();
            ActualizarInfoServicio();
        }

        private void ActualizarSubtitulo()
        {
            if (cboServicio.SelectedItem is ServicioItem si && _reserva?.ReservationId > 0)
                lblSubtitulo.Text = si.Servicio.Name;
        }

        // ── Autocompletar ─────────────────────────────────────────────

        private void TxtCliente_TextChanged(object? sender, EventArgs e)
        {
            MarcarCambio();
            if (_seleccionandoCliente || _cargando) return;

            string termino = txtCliente.Text.Trim();
            if (termino.Length < 1) { OcultarListaClientes(); return; }

            var resultados = _clienteService.BuscarParaAutocomplete(termino);
            if (!resultados.Any()) { OcultarListaClientes(); return; }

            _listBoxClientes.Items.Clear();
            foreach (var c in resultados.Take(8))
                _listBoxClientes.Items.Add(new ClienteItem(c));

            var pt = this.PointToClient(txtCliente.PointToScreen(new Point(0, txtCliente.Height)));
            _listBoxClientes.SetBounds(pt.X, pt.Y + 2, txtCliente.Width, Math.Min(8, resultados.Count) * 26 + 4);
            _listBoxClientes.Visible = true;
            _listBoxClientes.BringToFront();
        }

        private void ListBoxClientes_MouseDown(object? sender, MouseEventArgs e)
        {
            int index = _listBoxClientes.IndexFromPoint(e.Location);
            if (index >= 0) { _listBoxClientes.SelectedIndex = index; SeleccionarClienteDeLista(); }
        }

        private void SeleccionarClienteDeLista()
        {
            if (_listBoxClientes.SelectedItem is ClienteItem item)
            {
                _seleccionandoCliente = true;
                txtCliente.Text  = item.Cliente.FullName;
                txtCliente.Tag   = item.Cliente.ClientId;
                txtTelefono.Text = item.Cliente.PhoneNumber ?? "";
                OcultarListaClientes();
                _seleccionandoCliente = false;

                if (_reserva?.ReservationId > 0)
                    lblTitulo.Text = $"Reserva de {item.Cliente.FullName}";

                MarcarCambio();
            }
        }

        private void OcultarListaClientes()
        {
            _listBoxClientes.Visible = false;
            _listBoxClientes.Items.Clear();
        }

        private void ActualizarInfoServicio()
        {
            txtPrecio.Text = cboServicio.SelectedItem is ServicioItem si
                ? $"$ {si.Servicio.Price:N0}"
                : "$ 0";
        }

        // ── Cobrar en footer ──────────────────────────────────────────

        private void RenderizarFooterCobro(string estado)
        {
            btnCobrar.Visible = false;
            if (_reserva == null || estado == ReservationStatus.Cancelado) return;

            bool yaPagado = _reserva.SaleId != null && _reserva.SaleId > 0;
            if (yaPagado)
            {
                btnCobrar.Text      = "✓ Ya cobrado";
                btnCobrar.Enabled   = false;
                btnCobrar.Visible   = true;
                UiButtonStyles.ApplyDisabled(btnCobrar);
            }
            else
            {
                string precio       = _reserva.AgreedPrice > 0 ? $"  ${_reserva.AgreedPrice:N0}" : "";
                btnCobrar.Text      = $"Cobrar{precio}  ↗";
                btnCobrar.Enabled   = true;
                btnCobrar.Visible   = true;
                UiButtonStyles.Apply(btnCobrar, UiButtonKind.Primary);
            }
        }

        // ── Nuevo cliente ─────────────────────────────────────────────

        private void BtnNuevoCliente_Click(object? sender, EventArgs e)
        {
            using var frm = _serviceProvider.GetRequiredService<frmCargaCliente>();
            if (ModalHelper.ShowDimmed(this, frm) != DialogResult.OK) return;

            var creado = frm.ClienteCreado;
            if (creado == null) return;

            _seleccionandoCliente = true;
            txtCliente.Text  = creado.FullName;
            txtCliente.Tag   = creado.ClientId;
            txtTelefono.Text = creado.PhoneNumber ?? "";
            _seleccionandoCliente = false;

            if (_reserva?.ReservationId > 0)
                lblTitulo.Text = $"Reserva de {creado.FullName}";

            MarcarCambio();
        }

        // ── Agregar otra reserva ──────────────────────────────────────

        private void LblAgregarOtra_Click(object? sender, EventArgs e)
        {
            if (!ValidarCampos()) return;
            try
            {
                GuardarInterno();
                AbrirOtraReserva = true;
                _hayCambios      = false;
                DialogResult     = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                if (ex.InnerException != null) msg += $"\n\n{ex.InnerException.Message}";
                MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Guardar ───────────────────────────────────────────────────

        private bool ValidarCampos()
        {
            if (cboProfesional.SelectedValue == null)
            { MessageBox.Show("Seleccione un profesional.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            if (cboServicio.SelectedValue == null)
            { MessageBox.Show("Seleccione un servicio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            if (string.IsNullOrWhiteSpace(txtCliente.Text) || txtCliente.Tag == null)
            { MessageBox.Show("Seleccione un cliente válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            return true;
        }

        private bool ConfirmarSiFueraDeHorario()
        {
            var cfg = ConfigManager.Load();
            if (!TimeSpan.TryParse(cfg.HoraApertura, out var apertura)) return true;
            if (!TimeSpan.TryParse(cfg.HoraCierre,   out var cierre))   return true;

            var inicio  = dtpHora.Value.TimeOfDay;
            int duracion = cboServicio.SelectedItem is ServicioItem si ? si.Servicio.DurationMinutes : 0;
            var fin     = inicio.Add(TimeSpan.FromMinutes(duracion));

            if (inicio < apertura || fin > cierre)
            {
                var res = MessageBox.Show(
                    $"Este turno cae fuera del horario del negocio ({cfg.HoraApertura} a {cfg.HoraCierre}).\n\n¿Guardar de todas formas?",
                    "Fuera de horario",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                return res == DialogResult.Yes;
            }
            return true;
        }

        private bool ValidarFechaNoAnterior()
        {
            DateTime fechaReserva = dtpFecha.Value.Date;
            DateTime hoy = DateTime.Today;

            if (fechaReserva < hoy)
            {
                MessageBox.Show(
                    "No se pueden crear reservas en días anteriores a hoy.",
                    "Fecha inválida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void GuardarInterno()
        {
            _reserva!.ProfessionalId = (int)cboProfesional.SelectedValue!;
            _reserva.ServiceId       = (int)cboServicio.SelectedValue!;
            _reserva.ClientId        = (int)txtCliente.Tag!;
            _reserva.Date            = dtpFecha.Value.Date.Add(dtpHora.Value.TimeOfDay);

            if (cboServicio.SelectedItem is ServicioItem si)
            {
                _reserva.AgreedPrice = si.Servicio.Price;
                _reserva.EndDate     = _reserva.Date.AddMinutes(si.Servicio.DurationMinutes);
            }

            _reservaService.GuardarReserva(_reserva);
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (!ValidarCampos()) return;
            if (!ConfirmarSiFueraDeHorario()) return;
            if (!ValidarFechaNoAnterior()) return;
            try
            {
                GuardarInterno();
                _hayCambios  = false;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                if (ex.InnerException != null) msg += $"\n\nDetalle: {ex.InnerException.Message}";
                MessageBox.Show(msg, "Error al guardar cita", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LblCobrar_Click(object? sender, EventArgs e)
        {
            if (_reserva?.ReservationId == 0) return;
            ReservaParaCobrar = _reserva;
            _hayCambios       = false;
            DialogResult      = DialogResult.Yes;
            Close();
        }

        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (_reserva?.ReservationId == 0) return;
            if (MessageBox.Show("¿Desea anular esta cita?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                _reservaService.Eliminar(_reserva!.ReservationId,
                    SesionActual.Usuario?.UserId, SesionActual.Usuario?.Username);
                _hayCambios  = false;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al eliminar cita", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Clases internas ───────────────────────────────────────────

        private class ServicioItem(Service servicio)
        {
            public Service Servicio  => servicio;
            public int     ServiceId => servicio.ServiceId;
            public string  Display   => $"{servicio.Name} — ${servicio.Price:N0}";
        }

        private class ClienteItem(Client cliente)
        {
            public Client Cliente => cliente;
            public override string ToString() => cliente.FullName;
        }

        protected override Module GetCurrentModule() => Module.Agenda;

        protected override void ConfigureUIByPermissions()
        {
            base.ConfigureUIByPermissions();
            if (_userRole == UserRole.Profesional)
            {
                cboProfesional.Enabled = false;
            }
        }
    }
}
