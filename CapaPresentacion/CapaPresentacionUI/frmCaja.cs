using CapaDeNegocio.Services;
using CapaEntidad;
using CapaEntidad.Entities;
using CapaEntidad.Enums;
using CapaPresentacionUI.Base;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

// Alias para evitar ambigüedad
using PaymentMethodEnum = CapaEntidad.Enums.PaymentMethod;

namespace CapaPresentacionUI
{
    public partial class frmCaja : SecureForm
    {
        private readonly CashRegisterService _cajaService;
        private readonly int _userId;
        private CashRegisterSession? _sesionActual;
        // Guard de re-entrada para evitar concurrencia de DbContext entre handlers async
        private bool _operacionEnCurso = false;

        // Form controls - Ingreso
        private Panel _pnlTabIngreso = null!;
        private Label _lblMontoIngreso = null!;
        private Guna2TextBox _txtMontoIngreso = null!;
        private Label _lblDetalleIngreso = null!;
        private Guna2TextBox _txtDetalleIngreso = null!;
        private Guna2Button _btnGuardarIngreso = null!;
        private Guna2Button _btnCancelarIngreso = null!;

        // Form controls - Egreso
        private Panel _pnlTabEgreso = null!;
        private Label _lblMontoEgreso = null!;
        private Guna2TextBox _txtMontoEgreso = null!;
        private Label _lblMetodoPago = null!;
        private ComboBox _cmbMetodoPago = null!;
        private Label _lblDetalleEgreso = null!;
        private Guna2TextBox _txtDetalleEgreso = null!;
        private Guna2Button _btnGuardarEgreso = null!;
        private Guna2Button _btnCancelarEgreso = null!;

        // Tab controls
        private Panel _pnlTabs = null!;
        private Label _btnTabIngreso = null!;
        private Label _btnTabEgreso = null!;

        public frmCaja(CashRegisterService cajaService, PermissionService permissionService)
            : base(permissionService)
        {
            InitializeComponent();
            _cajaService = cajaService;
            _userId = SesionActual.Usuario.UserId;
            ConfigurarGrilla();
            ConfigurarFormularioInline();
            ConfigurarEventos();
        }

        private void ConfigurarGrilla()
        {
            dgvMovimientos.Columns.Clear();
            DataGridViewStyler.ApplyModernStyle(dgvMovimientos);
            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Hora",        HeaderText = "Hora",        DataPropertyName = "Hora",        Width = 90 });
            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Tipo",        HeaderText = "Tipo",        DataPropertyName = "Tipo",        Width = 120 });
            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Monto",       HeaderText = "Monto",       DataPropertyName = "Monto",       Width = 130, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Descripcion", HeaderText = "Descripción", DataPropertyName = "Descripcion", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Usuario",     HeaderText = "Usuario",     DataPropertyName = "Usuario",     Width = 140 });
            dgvMovimientos.CellFormatting += DgvMovimientos_CellFormatting;
        }

        private void ConfigurarFormularioInline()
        {
            // ── Tab bar ──────────────────────────────────────────
            _pnlTabs = new Panel
            {
                Dock = DockStyle.Top,
                Height = 48,
                BackColor = UiTheme.PageBackground,
                BorderStyle = BorderStyle.None
            };

            _btnTabIngreso = new Label
            {
                Text = "Registrar Ingreso",
                Font = new Font(UiTheme.FontFamily, 10F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(187, 43, 27),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Left,
                Width = 210,
                Cursor = Cursors.Hand,
                Tag = "ingreso"
            };
            _btnTabIngreso.Click += (s, e) => MostrarTabIngreso();

            _btnTabEgreso = new Label
            {
                Text = "Registrar Egreso",
                Font = new Font(UiTheme.FontFamily, 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(27, 94, 32),
                BackColor = Color.FromArgb(182, 210, 150),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Left,
                Width = 210,
                Cursor = Cursors.Hand,
                Tag = "egreso"
            };
            _btnTabEgreso.Click += (s, e) => MostrarTabEgreso();

            _pnlTabs.Controls.Add(_btnTabEgreso);
            _pnlTabs.Controls.Add(_btnTabIngreso);

            // ── Tab Ingreso ──────────────────────────────────────
            _pnlTabIngreso = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.PageBackground,
                Padding = new Padding(16, 12, 16, 16),
                AutoScroll = true,
                BorderStyle = BorderStyle.None
            };

            var flpIngreso = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(0)
            };

            _lblMontoIngreso = CrearLabel("MONTO ($)", new Padding(0, 0, 0, 6));
            _txtMontoIngreso = CrearTextBox("0,00", 42, false);
            _txtMontoIngreso.TextChanged += ValidarIngreso;
            _txtMontoIngreso.KeyPress += TxtMonto_KeyPress;

            _lblDetalleIngreso = CrearLabel("DETALLE / MOTIVO", new Padding(0, 0, 0, 6));
            _txtDetalleIngreso = CrearTextBox("Descripción del ingreso...", 100, true);
            _txtDetalleIngreso.TextChanged += ValidarIngreso;

            _btnGuardarIngreso = CrearBoton("Guardar ingreso", true);
            _btnGuardarIngreso.Click += async (s, e) => await GuardarIngreso();

            _btnCancelarIngreso = CrearBoton("Cancelar", false);
            _btnCancelarIngreso.Click += (s, e) => LimpiarFormIngreso();

            flpIngreso.Controls.AddRange(new Control[] { _lblMontoIngreso, _txtMontoIngreso, _lblDetalleIngreso, _txtDetalleIngreso, _btnGuardarIngreso, _btnCancelarIngreso });
            _pnlTabIngreso.Controls.Add(flpIngreso);

            // ── Tab Egreso ───────────────────────────────────────
            _pnlTabEgreso = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.PageBackground,
                Padding = new Padding(16, 12, 16, 16),
                AutoScroll = true,
                Visible = false,
                BorderStyle = BorderStyle.None
            };

            var flpEgreso = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(0)
            };

            _lblMontoEgreso = CrearLabel("MONTO ($)", new Padding(0, 0, 0, 6));
            _txtMontoEgreso = CrearTextBox("0,00", 42, false);
            _txtMontoEgreso.TextChanged += ValidarEgreso;
            _txtMontoEgreso.KeyPress += TxtMonto_KeyPress;

            _lblMetodoPago = CrearLabel("MÉTODO DE PAGO", new Padding(0, 0, 0, 6));
            _cmbMetodoPago = new ComboBox
            {
                Width = 380,
                Height = 40,
                Font = new Font(UiTheme.FontFamily, 11F),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(0, 0, 0, 12)
            };
            _cmbMetodoPago.Items.AddRange(new[] { "Efectivo", "Transferencia", "Tarjeta Débito", "Tarjeta Crédito" });
            _cmbMetodoPago.SelectedIndex = 0;

            _lblDetalleEgreso = CrearLabel("DETALLE / MOTIVO", new Padding(0, 0, 0, 6));
            _txtDetalleEgreso = CrearTextBox("Descripción del gasto...", 100, true);
            _txtDetalleEgreso.TextChanged += ValidarEgreso;

            _btnGuardarEgreso = CrearBoton("Guardar egreso", true);
            _btnGuardarEgreso.Click += async (s, e) => await GuardarEgreso();

            _btnCancelarEgreso = CrearBoton("Cancelar", false);
            _btnCancelarEgreso.Click += (s, e) => LimpiarFormEgreso();

            flpEgreso.Controls.AddRange(new Control[] { _lblMontoEgreso, _txtMontoEgreso, _lblMetodoPago, _cmbMetodoPago, _lblDetalleEgreso, _txtDetalleEgreso, _btnGuardarEgreso, _btnCancelarEgreso });
            _pnlTabEgreso.Controls.Add(flpEgreso);

            pnlFormulario.Controls.Add(_pnlTabEgreso);
            pnlFormulario.Controls.Add(_pnlTabIngreso);
            pnlFormulario.Controls.Add(_pnlTabs);

            pnlBody.Resize += (s, e) => AjustarLayoutFormularioCaja();
            pnlFormulario.Resize += (s, e) => AjustarLayoutFormularioCaja();
            AjustarLayoutFormularioCaja();
        }

        private void AjustarLayoutFormularioCaja()
        {
            if (pnlBody.ClientSize.Width <= 0 || pnlFormulario.ClientSize.Width <= 0)
                return;

            pnlFormulario.Width = pnlBody.ClientSize.Width / 4;

            int tabWidth = Math.Max(120, pnlFormulario.ClientSize.Width / 2);
            _btnTabIngreso.Width = tabWidth;
            _btnTabEgreso.Width = tabWidth;

            int controlWidth = Math.Max(220, pnlFormulario.ClientSize.Width - 32);
            _txtMontoIngreso.Width = controlWidth;
            _txtDetalleIngreso.Width = controlWidth;
            _btnGuardarIngreso.Width = controlWidth;
            _btnCancelarIngreso.Width = controlWidth;

            _txtMontoEgreso.Width = controlWidth;
            _cmbMetodoPago.Width = controlWidth;
            _txtDetalleEgreso.Width = controlWidth;
            _btnGuardarEgreso.Width = controlWidth;
            _btnCancelarEgreso.Width = controlWidth;
        }

        private Label CrearLabel(string text, Padding margin)
        {
            return new Label
            {
                Text = text,
                Font = new Font(UiTheme.FontFamily, 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(107, 114, 128),
                AutoSize = true,
                Margin = margin
            };
        }

        private Guna2TextBox CrearTextBox(string placeholder, int height, bool multiline)
        {
            return new Guna2TextBox
            {
                Width = 380,
                Height = height,
                Font = new Font(UiTheme.FontFamily, multiline ? 11F : 12F),
                PlaceholderText = placeholder,
                BorderColor = UiTheme.BorderLight,
                BorderRadius = 8,
                FillColor = Color.White,
                ForeColor = UiTheme.TextPrimary,
                PlaceholderForeColor = UiTheme.TextInactive,
                Multiline = multiline,
                Margin = new Padding(0, 0, 0, 12),
                AcceptsTab = false
            };
        }

        private Guna2Button CrearBoton(string text, bool esGuardar)
        {
            var btn = new Guna2Button
            {
                Text = text,
                Width = 380,
                Height = 44,
                BorderRadius = 8,
                Font = new Font(UiTheme.FontFamily, 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 0, esGuardar ? 8 : 0)
            };

            if (esGuardar)
            {
                btn.FillColor = Color.FromArgb(21, 128, 61);
                btn.ForeColor = Color.White;
                btn.Enabled = false;
            }
            else
            {
                btn.FillColor = Color.FromArgb(243, 244, 246);
                btn.ForeColor = UiTheme.TextPrimary;
                btn.BorderColor = UiTheme.BorderLight;
                btn.BorderThickness = 1;
            }

            return btn;
        }

        private void MostrarTabIngreso()
        {
            _pnlTabIngreso.Visible = true;
            _pnlTabEgreso.Visible = false;
            _btnTabIngreso.BackColor = Color.FromArgb(187, 43, 27);
            _btnTabIngreso.ForeColor = Color.White;
            _btnTabEgreso.BackColor = Color.FromArgb(249, 250, 251);
            _btnTabEgreso.ForeColor = Color.FromArgb(156, 163, 175);
            _txtMontoIngreso.Focus();
        }

        private void MostrarTabEgreso()
        {
            _pnlTabIngreso.Visible = false;
            _pnlTabEgreso.Visible = true;
            _btnTabIngreso.BackColor = Color.FromArgb(249, 250, 251);
            _btnTabIngreso.ForeColor = Color.FromArgb(156, 163, 175);
            _btnTabEgreso.BackColor = Color.FromArgb(182, 210, 150);
            _btnTabEgreso.ForeColor = Color.FromArgb(27, 94, 32);
            _txtMontoEgreso.Focus();
        }

        private void EstilarTab(Label tab, bool activo)
        {
            if (activo)
            {
                tab.Font = new Font(UiTheme.FontFamily, 10F, FontStyle.Bold);
                tab.ForeColor = Color.White;
                // Color se mantiene según el tag (verde ingreso, rojo egreso)
            }
            else
            {
                tab.Font = new Font(UiTheme.FontFamily, 10F);
                tab.ForeColor = Color.FromArgb(156, 163, 175);
                tab.BackColor = Color.FromArgb(249, 250, 251);
            }
        }

        private void ValidarIngreso(object? sender, EventArgs e)
        {
            bool montoValido = decimal.TryParse(_txtMontoIngreso.Text, out decimal m) && m > 0;
            bool detalleValido = !string.IsNullOrWhiteSpace(_txtDetalleIngreso.Text);
            _btnGuardarIngreso.Enabled = montoValido && detalleValido;
            _txtMontoIngreso.ForeColor = montoValido ? UiTheme.TextPrimary : Color.Red;
        }

        private void ValidarEgreso(object? sender, EventArgs e)
        {
            bool montoValido = decimal.TryParse(_txtMontoEgreso.Text, out decimal m) && m > 0;
            bool detalleValido = !string.IsNullOrWhiteSpace(_txtDetalleEgreso.Text);
            _btnGuardarEgreso.Enabled = montoValido && detalleValido;
            _txtMontoEgreso.ForeColor = montoValido ? UiTheme.TextPrimary : Color.Red;
        }

        private void LimpiarFormIngreso()
        {
            _txtMontoIngreso.Text = "0,00";
            _txtDetalleIngreso.Text = "";
        }

        private void LimpiarFormEgreso()
        {
            _txtMontoEgreso.Text = "0,00";
            _txtDetalleEgreso.Text = "";
            _cmbMetodoPago.SelectedIndex = 0;
        }

        private void ConfigurarEventos()
        {
            this.Load         += async (s, e) => { this.Dock = DockStyle.Fill; await RefrescarAsync(); };
            btnAbrirCaja.Click  += async (s, e) => await AbrirCajaAsync();
            btnCerrarCaja.Click += async (s, e) => await CerrarCajaAsync();
        }

        // ── Refresco completo ─────────────────────────────────────────────────

        private async Task RefrescarAsync()
        {
            if (_operacionEnCurso) return;
            _operacionEnCurso = true;
            try
            {
            _sesionActual = await _cajaService.GetOpenSessionAsync(_userId)
                         ?? await _cajaService.GetAnyOpenSessionAsync();
            bool abierta  = _sesionActual != null;

            // Estado
            lblEstadoVal.Text      = abierta ? "ABIERTO" : "CERRADO";
            lblEstadoVal.ForeColor = abierta ? Color.FromArgb(21, 128, 61) : Color.FromArgb(156, 163, 175);
            lblSubtitulo.Text      = abierta
                ? $"Sesión activa · Abierta a las {_sesionActual!.OpenDate:HH:mm}"
                : "Sin sesión activa";

            if (abierta)
            {
                lblInicioVal.Text = _sesionActual!.InitialBalance.ToString("C2");
                await CargarMovimientosAsync();
                MostrarTabIngreso();
            }
            else
            {
                lblInicioVal.Text = "—";
                lblVentasVal.Text = "—";
                lblEnCajaVal.Text = "—";
                dgvMovimientos.DataSource = null;
            }

            // Botones
            btnAbrirCaja.Enabled   = !abierta;
            btnIngreso.Enabled     = abierta;
            btnEgreso.Enabled      = abierta;
            btnCerrarCaja.Enabled  = abierta;

            if (abierta)
            {
                UiButtonStyles.ApplyDisabled(btnAbrirCaja);
                UiButtonStyles.Apply(btnCerrarCaja, UiButtonKind.DangerOutline);
            }
            else
            {
                UiButtonStyles.Apply(btnAbrirCaja, UiButtonKind.Success);
                UiButtonStyles.ApplyDisabled(btnCerrarCaja);
            }
            }
            finally { _operacionEnCurso = false; }
        }

        private async Task CargarMovimientosAsync()
        {
            if (_sesionActual == null) return;

            var movs    = (await _cajaService.GetMovementsBySessionAsync(_sesionActual.SessionId)).ToList();
            var activos = movs.Where(m => !m.IsCancelled).ToList();

            decimal ingresos = activos.Where(m => m.Type == MovementType.Ingreso).Sum(m => m.Amount);
            decimal ventas   = activos.Where(m => m.Type == MovementType.Ingreso
                                           && m.ReferenceType == CashReferenceType.Venta).Sum(m => m.Amount);
            decimal egresos  = activos.Where(m => m.Type == MovementType.Egreso).Sum(m => m.Amount);
            decimal enCaja   = _sesionActual.InitialBalance + ingresos - egresos;

            lblVentasVal.Text = ventas.ToString("C2");
            lblEnCajaVal.Text = enCaja.ToString("C2");

            dgvMovimientos.DataSource = movs.OrderByDescending(m => m.Date).Select(m => new
            {
                Hora        = m.Date.ToString("HH:mm:ss"),
                Tipo        = ClasificarTipo(m),
                Monto       = m.Amount.ToString("C2"),
                Descripcion = m.Description ?? "",
                Usuario     = m.User?.FullName ?? m.User?.Username ?? SesionActual.Usuario.FullName
            }).ToList();
        }

        private static string ClasificarTipo(CashMovement m)
        {
            if (m.Description?.Contains("Apertura", StringComparison.OrdinalIgnoreCase) == true) return "APERTURA";
            return m.Type == MovementType.Ingreso ? "INGRESO" : "EGRESO";
        }

        // ── Formato de celdas ─────────────────────────────────────────────────

        private void DgvMovimientos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.CellStyle == null) return;
            string col = dgvMovimientos.Columns[e.ColumnIndex].Name;

            if (col == "Tipo")
            {
                string val = e.Value?.ToString() ?? "";
                e.CellStyle.ForeColor = val switch
                {
                    "INGRESO"  => Color.FromArgb(21, 128, 61),
                    "APERTURA" => Color.FromArgb(37, 99, 235),
                    _          => Color.FromArgb(185, 28, 28)
                };
                e.CellStyle.Font = new Font(dgvMovimientos.Font ?? DefaultFont, FontStyle.Bold);
                e.FormattingApplied = true;
            }
            else if (col == "Monto")
            {
                e.CellStyle.Font = new Font(dgvMovimientos.Font ?? DefaultFont, FontStyle.Bold);
                e.CellStyle.ForeColor = Color.FromArgb(21, 128, 61);
                e.FormattingApplied = true;
            }
        }

        // ── Acciones de Ingreso/Egreso ───────────────────────────────────

        private async Task GuardarIngreso()
        {
            if (_operacionEnCurso) return;
            if (!decimal.TryParse(_txtMontoIngreso.Text, out decimal monto) || monto <= 0)
            {
                MessageBox.Show("Ingrese un monto válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(_txtDetalleIngreso.Text))
            {
                MessageBox.Show("Ingrese un detalle.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _operacionEnCurso = true;
            _btnGuardarIngreso.Enabled = false;
            try
            {
                await _cajaService.RegisterIncomeAsync(_userId, monto, _txtDetalleIngreso.Text.Trim(), CashReferenceType.Ingreso, PaymentMethodEnum.Efectivo);
                await CargarMovimientosAsync();
                LimpiarFormIngreso();
                MessageBox.Show("Ingreso registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar ingreso: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _operacionEnCurso = false;
                _btnGuardarIngreso.Enabled = true;
            }
        }

        private async Task GuardarEgreso()
        {
            if (_operacionEnCurso) return;
            if (!decimal.TryParse(_txtMontoEgreso.Text, out decimal monto) || monto <= 0)
            {
                MessageBox.Show("Ingrese un monto válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(_txtDetalleEgreso.Text))
            {
                MessageBox.Show("Ingrese un detalle.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _operacionEnCurso = true;
            _btnGuardarEgreso.Enabled = false;
            try
            {
                var metodo = _cmbMetodoPago.SelectedItem?.ToString() switch
                {
                    "Transferencia" => PaymentMethodEnum.Transferencia,
                    "Tarjeta Débito" => PaymentMethodEnum.TarjetaDebito,
                    "Tarjeta Crédito" => PaymentMethodEnum.TarjetaCredito,
                    _ => PaymentMethodEnum.Efectivo
                };

                await _cajaService.RegisterExpenseAsync(_userId, monto, _txtDetalleEgreso.Text.Trim(), CashReferenceType.Egreso, metodo);
                await CargarMovimientosAsync();
                LimpiarFormEgreso();
                MessageBox.Show("Egreso registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar egreso: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _operacionEnCurso = false;
                _btnGuardarEgreso.Enabled = true;
            }
        }

        private void TxtMonto_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '.')
            {
                e.Handled = true;
                return;
            }

            var sep = System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
            if ((e.KeyChar == ',' || e.KeyChar == '.') && ((sender as Guna2TextBox)?.Text.Contains(sep) ?? false))
                e.Handled = true;

            if (e.KeyChar == '.' && sep == ",")
                e.KeyChar = ',';
        }

        // ── Acciones ──────────────────────────────────────────────────────────

        private async Task AbrirCajaAsync()
        {
            if (_operacionEnCurso) return;
            _operacionEnCurso = true;
            btnAbrirCaja.Enabled = false;
            try
            {
                using var frm = new frmAbrirCaja(_cajaService, _userId);
                var resultado = ModalHelper.ShowDimmed(this, frm);
                _operacionEnCurso = false; // permitir el RefrescarAsync interno
                if (resultado == DialogResult.OK) await RefrescarAsync();
            }
            finally
            {
                _operacionEnCurso = false;
                btnAbrirCaja.Enabled = true;
            }
        }

        private async Task CerrarCajaAsync()
        {
            if (_operacionEnCurso) return;
            if (_sesionActual == null) return;
            _operacionEnCurso = true;
            btnCerrarCaja.Enabled = false;
            try
            {
                decimal saldo   = await _cajaService.GetBalanceBySessionAsync(_sesionActual.SessionId);
                var movs        = (await _cajaService.GetMovementsBySessionAsync(_sesionActual.SessionId)).ToList();
                decimal ingresos = movs.Where(m => m.Type == MovementType.Ingreso).Sum(m => m.Amount);

                using var frm = new frmCierreCaja(_cajaService, _sesionActual.SessionId, saldo, _sesionActual.InitialBalance, ingresos, _userId);
                var resultado = ModalHelper.ShowDimmed(this, frm);
                _operacionEnCurso = false; // permitir el RefrescarAsync interno
                if (resultado == DialogResult.OK) await RefrescarAsync();
            }
            finally
            {
                _operacionEnCurso = false;
                btnCerrarCaja.Enabled = true;
            }
        }

        protected override Module GetCurrentModule() => Module.Finanzas;

        protected override void ConfigureUIByPermissions()
        {
            base.ConfigureUIByPermissions();
            if (_currentUser.RoleId == RolIds.Recepcionista)
            {
                btnCerrarCaja.Visible = false;
            }
        }
    }
}
