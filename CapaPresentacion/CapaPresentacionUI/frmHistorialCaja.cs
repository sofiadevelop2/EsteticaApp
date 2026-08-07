using CapaDeDatos;
using CapaDeNegocio;
using CapaDeNegocio.Services;
using CapaEntidad;
using CapaEntidad.Entities;
using CapaEntidad.Enums;
using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CapaPresentacionUI
{
    public partial class frmHistorialCaja : Form
    {
        private readonly CashRegisterService _cashRegisterService;
        private readonly UsuarioService _usuarioService;
        private readonly VentaRepository _ventaRepo;
        private System.Collections.Generic.List<CapaEntidad.Entities.CashRegisterSession> _sesiones = new();

        public frmHistorialCaja(CashRegisterService cashRegisterService, UsuarioService usuarioService, VentaRepository ventaRepo)
        {
            InitializeComponent();
            _cashRegisterService = cashRegisterService;
            _usuarioService = usuarioService;
            _ventaRepo = ventaRepo;

            ConfigurarGrillas();
            ConfigurarEventos();
            CargarCombos();

            // Fechas por defecto: Solo el día de hoy (Capa 1.5)
            dtpDesde.Value = DateTime.Today;
            dtpHasta.Value = DateTime.Today;

            // Cargar datos al iniciar
            this.Load += async (_, _) => { this.Dock = System.Windows.Forms.DockStyle.Fill; await CargarDatos(); };
        }
        private void ConfigurarGrillas()
        {
            // ==========================================
            // --- GRILLA SESIONES (MAESTRO) ---
            // ==========================================
            dgvSesiones.AutoGenerateColumns = false;
            dgvSesiones.Columns.Clear();
            DataGridViewStyler.ApplyModernStyle(dgvSesiones);
            dgvSesiones.Columns.Add(new DataGridViewTextBoxColumn { Name = "SessionId",     HeaderText = "ID",             DataPropertyName = "SessionId",     Width = 40,  Visible = false });
            dgvSesiones.Columns.Add(new DataGridViewTextBoxColumn { Name = "Operador",      HeaderText = "Operador",       DataPropertyName = "Operador",      Width = 120 });
            dgvSesiones.Columns.Add(new DataGridViewTextBoxColumn { Name = "FechaApertura", HeaderText = "Apertura",       DataPropertyName = "FechaApertura", Width = 130 });
            dgvSesiones.Columns.Add(new DataGridViewTextBoxColumn { Name = "IngresosCaja",  HeaderText = "Ingresos Caja",  DataPropertyName = "IngresosCaja",  Width = 110, ToolTipText = "Efectivo que efectivamente entró a la caja en la sesión (plata real).", DefaultCellStyle = { Format = "C0", Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvSesiones.Columns.Add(new DataGridViewTextBoxColumn { Name = "Efectivo",      HeaderText = "Efectivo",       DataPropertyName = "Efectivo",      Width = 100, DefaultCellStyle = { Format = "C0", Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvSesiones.Columns.Add(new DataGridViewTextBoxColumn { Name = "Transferencia", HeaderText = "Transferencia",  DataPropertyName = "Transferencia", Width = 110, DefaultCellStyle = { Format = "C0", Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvSesiones.Columns.Add(new DataGridViewTextBoxColumn { Name = "Debito",        HeaderText = "Débito",         DataPropertyName = "Debito",        Width = 100, DefaultCellStyle = { Format = "C0", Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvSesiones.Columns.Add(new DataGridViewTextBoxColumn { Name = "Credito",       HeaderText = "Crédito",        DataPropertyName = "Credito",       Width = 100, DefaultCellStyle = { Format = "C0", Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvSesiones.Columns.Add(new DataGridViewTextBoxColumn { Name = "TotalVentas",   HeaderText = "Total Ventas",   DataPropertyName = "TotalVentas",   Width = 110, ToolTipText = "Composición de cobros de las ventas de la sesión (suma de los 4 métodos). Incluye transferencia/tarjeta, que NO entran al cajón — por eso puede diferir de Ingresos Caja.", DefaultCellStyle = { Format = "C0", Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvSesiones.Columns.Add(new DataGridViewTextBoxColumn { Name = "Estado",        HeaderText = "Estado",         DataPropertyName = "Estado",        Width = 80,  DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } });

            // ==========================================
            // --- GRILLA DETALLE (MOVIMIENTOS) ---
            // ==========================================
            dgvDetalle.AutoGenerateColumns = false;
            dgvDetalle.Columns.Clear();
            DataGridViewStyler.ApplyModernStyle(dgvDetalle);
            dgvDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "Date", HeaderText = "Hora", DataPropertyName = "Date", Width = 50, DefaultCellStyle = { Format = "HH:mm" } });
            dgvDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "Type", HeaderText = "Tipo", DataPropertyName = "Type", Width = 60 });
            dgvDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "ReferenceType", HeaderText = "Ref", DataPropertyName = "ReferenceType", Width = 50 });
            dgvDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "Description", HeaderText = "Descripción", DataPropertyName = "Description", Width = 200 });
            dgvDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "PaymentMethod", HeaderText = "Métodos", DataPropertyName = "PaymentMethod", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "Amount", HeaderText = "Monto", DataPropertyName = "Amount", Width = 100, DefaultCellStyle = { Format = "C2", Alignment = DataGridViewContentAlignment.MiddleRight } });

        }
        private void ConfigurarEventos()
        {
            // Evento para búsqueda por texto
            txtBusqueda.TextChanged += async (_, _) => await CargarDatos();

            // Evento para botón Buscar (con funcionalidad de limpiar si está vacío)
            btnBuscar.Click += async (_, _) =>
            {
                if (!string.IsNullOrWhiteSpace(txtBusqueda.Text))
                {
                    txtBusqueda.Clear();
                }
                await CargarDatos();
            };

            // Eventos para filtros de fecha
            dtpDesde.ValueChanged += async (_, _) => await CargarDatos();
            dtpHasta.ValueChanged += async (_, _) => await CargarDatos();

            dgvSesiones.SelectionChanged += DgvSesiones_SelectionChanged;
            dgvSesiones.CellFormatting += DgvSesiones_CellFormatting;
            cboUsuarios.SelectedIndexChanged += async (_, _) => await CargarDatos();

            // Evento de teclado para limpiar con Ctrl+L
            this.KeyPreview = true;
            this.KeyDown += async (_, e) =>
            {
                if (e.Control && e.KeyCode == Keys.L)
                {
                    txtBusqueda.Clear();
                    await CargarDatos();
                    e.Handled = true;
                }
            };
        }

        // Composición de cobros de la sesión, por método (Opción B). Se computa de los
        // SalePayments cuya PaymentDate cae en la ventana [OpenDate, CloseDate) de la sesión
        // —NO iterando CashMovements—, así cada pago se cuenta UNA sola vez: resuelve de raíz
        // el doble-conteo del abono (antes se sumaba por el movimiento Venta leyendo
        // sale.Payments completo, Y otra vez por el movimiento Abono).
        // Ventana media-abierta [OpenDate, CloseDate): robusta aun si las sesiones fueran
        // contiguas. Sesión abierta (CloseDate null) -> [OpenDate, inf). Solo los 4 métodos
        // canónicos; REASIGNACION_DEUDA y cualquier no-canónico quedan fuera por diseño.
        private (decimal efectivo, decimal transferencia, decimal debito, decimal credito)
            CalcularDesglosePorMetodo(CashRegisterSession sesion, System.Collections.Generic.List<SalePayment> pagos)
        {
            decimal efectivo = 0, transferencia = 0, debito = 0, credito = 0;
            foreach (var pago in pagos)
            {
                if (pago.PaymentDate < sesion.OpenDate) continue;
                if (sesion.CloseDate.HasValue && pago.PaymentDate >= sesion.CloseDate.Value) continue;
                switch (pago.PaymentMethod)
                {
                    case SalePaymentMethod.Efectivo:       efectivo += pago.Amount; break;
                    case SalePaymentMethod.Transferencia:  transferencia += pago.Amount; break;
                    case SalePaymentMethod.TarjetaDebito:  debito += pago.Amount; break;
                    case SalePaymentMethod.TarjetaCredito: credito += pago.Amount; break;
                }
            }
            return (efectivo, transferencia, debito, credito);
        }

        private void CargarCombos()
        {
            try
            {
                var usuarios = _usuarioService.ObtenerTodos();

                // Agregar opción "Todos"
                usuarios.Insert(0, new CapaEntidad.User { UserId = 0, FirstName = "Todos", LastName = "" });

                cboUsuarios.DataSource = usuarios;
                cboUsuarios.DisplayMember = "FullName";
                cboUsuarios.ValueMember = "UserId";
                cboUsuarios.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error cargando usuarios: {ex.Message}");
            }
        }

        private async Task CargarDatos()
        {
            try
            {
                int? userId = null;
                if (cboUsuarios.SelectedItem is CapaEntidad.User user)
                    userId = user.UserId;
                else if (cboUsuarios.SelectedValue != null)
                    userId = Convert.ToInt32(cboUsuarios.SelectedValue);
                if (userId == 0) userId = null;

                var historial = (await _cashRegisterService.GetSessionsByDateRangeAsync(dtpDesde.Value, dtpHasta.Value, userId)).ToList();

                if (!string.IsNullOrWhiteSpace(txtBusqueda.Text))
                {
                    string busqueda = txtBusqueda.Text.ToLower();
                    historial = historial.Where(h =>
                        h.SessionId.ToString().Contains(busqueda) ||
                        (h.User?.FullName?.ToLower().Contains(busqueda) == true) ||
                        h.Status.ToString().ToLower().Contains(busqueda)
                    ).ToList();
                }

                _sesiones = historial;

                // Composición por método (Opción B): cargar los pagos una sola vez y filtrar
                // por ventana de sesión en memoria. Desde la apertura más vieja mostrada hasta
                // ahora cubre todas las sesiones del listado.
                DateTime desdePagos = historial.Count > 0 ? historial.Min(s => s.OpenDate) : DateTime.Now;
                var pagos = _ventaRepo.ObtenerPagosPorRango(desdePagos, DateTime.Now);

                // Proyectar a objetos con columnas calculadas
                var rows = historial.OrderByDescending(s => s.OpenDate).Select(s =>
                {
                    var movs        = s.Movements ?? new System.Collections.Generic.List<CapaEntidad.Entities.CashMovement>();
                    decimal ventas  = movs.Where(m => m.Type == CapaEntidad.Enums.MovementType.Ingreso && !m.IsCancelled).Sum(m => m.Amount);
                    decimal retiros = movs.Where(m => m.Type == CapaEntidad.Enums.MovementType.Egreso  && !m.IsCancelled).Sum(m => m.Amount);
                    decimal esperado  = s.InitialBalance + ventas - retiros;
                    decimal cierre    = s.ClosingBalanceReported ?? 0;
                    decimal diferencia = s.Status == CashRegisterStatus.Cerrada ? cierre - esperado : 0;

                    // Calcular desglose de métodos (composición por ventana temporal)
                    var (efectivo, transferencia, debito, credito) = CalcularDesglosePorMetodo(s, pagos);
                    decimal compVentas = efectivo + transferencia + debito + credito;

                    return new
                    {
                        s.SessionId,
                        Operador      = s.User?.FullName ?? "-",
                        FechaApertura = s.OpenDate.ToString("dd/MM/yyyy HH:mm"),
                        IngresosCaja  = ventas,        // plata real que entró al cajón
                        Efectivo      = efectivo,
                        Transferencia = transferencia,
                        Debito        = debito,
                        Credito       = credito,
                        TotalVentas   = compVentas,    // composición de cobros (suma de los 4 métodos)
                        Estado        = s.Status == CashRegisterStatus.Abierta ? "ABIERTO" : "CERRADO",
                        Diferencia    = s.Status == CashRegisterStatus.Cerrada ? (decimal?)diferencia : null,
                        _diff         = diferencia,
                        _abierta      = s.Status == CashRegisterStatus.Abierta
                    };
                }).ToList();

                dgvSesiones.DataSource = rows;
                lblEstadoVacio.Visible = (rows.Count == 0);

                // Totales del período
                int total    = historial.Count;
                int cerradas = historial.Count(s => s.Status == CashRegisterStatus.Cerrada);
                decimal totalVentas = historial.Sum(s =>
                    (s.Movements ?? new System.Collections.Generic.List<CapaEntidad.Entities.CashMovement>())
                    .Where(m => m.Type == CapaEntidad.Enums.MovementType.Ingreso && !m.IsCancelled)
                    .Sum(m => m.Amount));
                decimal totalDiferencias = rows.Sum(r => r.Diferencia ?? 0);

                lblDiferenciaTotal.Text = $"Total turnos: {total} ({cerradas} cerrados) | Ingresos Caja: {totalVentas:C2} | Diferencia acumulada: {totalDiferencias:C2}";
                lblDiferenciaTotal.ForeColor = totalDiferencias < -0.01m ? UiTheme.BadgeRedText
                                             : totalDiferencias >  0.01m ? UiTheme.BadgeGreenText
                                             : UiTheme.MatchaText;

                if (historial.Count == 0) dgvDetalle.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error cargando historial: {ex.Message}");
            }
        }

        private void DgvSesiones_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvSesiones.CurrentRow?.Cells["SessionId"]?.Value is int sessionId)
            {
                var sesion = _sesiones.FirstOrDefault(s => s.SessionId == sessionId);
                if (sesion != null)
                {
                    // Enriquecer movimientos con métodos de pago de Sales
                    var movimientosEnriquecidos = sesion.Movements?.OrderByDescending(m => m.Date).Select(m =>
                    {
                        var mov = new
                        {
                            m.Date,
                            m.Type,
                            m.ReferenceType,
                            m.Description,
                            PaymentMethod = m.PaymentMethod.ToString(),
                            m.Amount,
                            MovementId = m.MovementId
                        };

                        // Si es una venta, cargar todos sus métodos de pago
                        if (m.ReferenceType == CashReferenceType.Venta && m.ReferenceId.HasValue)
                        {
                            try
                            {
                                var venta = _ventaRepo.ObtenerVentaConDetalles(m.ReferenceId.Value);
                                if (venta?.Payments?.Any() == true)
                                {
                                    // Mostrar todos los métodos de pago
                                    mov = new
                                    {
                                        mov.Date,
                                        mov.Type,
                                        mov.ReferenceType,
                                        mov.Description,
                                        PaymentMethod = string.Join(" + ", venta.Payments.Select(p => $"{SalePaymentMethod.ToDisplay(p.PaymentMethod)} ${p.Amount:N0}")),
                                        mov.Amount,
                                        mov.MovementId
                                    };
                                }
                            }
                            catch { /* Si falla cargar venta, usar método original */ }
                        }

                        return mov;
                    }).ToList();

                    dgvDetalle.DataSource = movimientosEnriquecidos;
                    MostrarResumenSesion(sesion);
                    return;
                }
            }
            dgvDetalle.DataSource = null;
        }

        private void MostrarResumenSesion(CashRegisterSession sesion)
        {
            decimal sistema = sesion.SystemBalance ?? 0;
            decimal real = sesion.ClosingBalanceReported ?? 0;
            decimal diferencia = real - sistema;

            // Actualizar labels con formato visual
            string resumen = $"Caja #{sesion.SessionId} | ";

            if (sesion.Status == CashRegisterStatus.Abierta)
            {
                resumen += $"ABIERTA | Saldo inicial: {sesion.InitialBalance:C2} | Saldo actual sistema: {sistema:C2}";
                lblDiferenciaTotal.ForeColor = UiTheme.MatchaText;
            }
            else
            {
                resumen += $"CERRADA | Sistema: {sistema:C2} | Real: {real:C2} | ";

                if (diferencia < -0.01m)
                {
                    resumen += $"⚠ FALTANTE: {Math.Abs(diferencia):C2}";
                    lblDiferenciaTotal.ForeColor = UiTheme.BadgeRedText;
                }
                else if (diferencia > 0.01m)
                {
                    resumen += $"SOBRANTE: {diferencia:C2}";
                    lblDiferenciaTotal.ForeColor = UiTheme.BadgeGreenText;
                }
                else
                {
                    resumen += "CUADRA PERFECTO ✓";
                    lblDiferenciaTotal.ForeColor = UiTheme.MatchaText;
                }
            }

            lblDiferenciaTotal.Text = resumen;
        }

        private void DgvSesiones_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var colName = dgvSesiones.Columns[e.ColumnIndex].Name;

            if (colName == "Diferencia")
            {
                if (e.Value is decimal diferencia)
                {
                    e.Value = diferencia.ToString("C2");
                    if (diferencia < -0.01m)
                    {
                        e.CellStyle!.ForeColor = ColorTranslator.FromHtml("#DC2626");
                        e.CellStyle.SelectionForeColor = ColorTranslator.FromHtml("#DC2626");
                    }
                    else if (diferencia > 0.01m)
                    {
                        e.CellStyle!.ForeColor = ColorTranslator.FromHtml("#4F46E5");
                        e.CellStyle.SelectionForeColor = ColorTranslator.FromHtml("#4F46E5");
                    }
                    else
                    {
                        e.CellStyle!.ForeColor = ColorTranslator.FromHtml("#16A34A");
                        e.CellStyle.SelectionForeColor = ColorTranslator.FromHtml("#16A34A");
                    }
                }
                else
                {
                    e.Value = "-";
                }
                e.FormattingApplied = true;
            }

            if (colName == "Estado")
            {
                if (e.Value?.ToString() == "ABIERTO")
                {
                    e.CellStyle!.ForeColor = ColorTranslator.FromHtml("#16A34A");
                    e.CellStyle.SelectionForeColor = ColorTranslator.FromHtml("#16A34A");
                    e.CellStyle.Font = new Font(dgvSesiones.Font ?? DefaultFont, FontStyle.Bold);
                }
                else
                {
                    e.CellStyle!.ForeColor = Color.Gray;
                    e.CellStyle.SelectionForeColor = Color.Gray;
                }
            }
        }
    }
}
