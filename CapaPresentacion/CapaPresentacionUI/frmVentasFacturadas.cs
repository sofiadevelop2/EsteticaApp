using CapaDeNegocio;
using CapaDeNegocio.Services;
using CapaEntidad;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Drawing;
using System.IO;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace CapaPresentacionUI
{
    public partial class frmVentasFacturadas : Form
    {
        private readonly VentaService _ventaService;
        private readonly SalePaymentService _paymentService;
        private readonly IServiceProvider _serviceProvider;
        private readonly int _userId;

        // Summary cards
        private Guna2Panel? _cardTotalVentas;
        private Guna2Panel? _cardCobrado;
        private Guna2Panel? _cardPendiente;
        private Guna2Panel? _cardHoy;

        public frmVentasFacturadas(VentaService ventaService, IServiceProvider serviceProvider)
        {
            _ventaService = ventaService;
            _serviceProvider = serviceProvider;
            _paymentService = _serviceProvider.GetRequiredService<SalePaymentService>();
            _userId = SesionActual.Usuario.UserId;
            InitializeComponent();

            ConstruirTarjetas();
            ConfigurarColumnas();
            ConfigurarEventos();

            dtpDesde.Value = DateTime.Today.AddDays(-30);
            dtpHasta.Value = DateTime.Now;

            this.Load += (_, _) => { this.Dock = System.Windows.Forms.DockStyle.Fill; CargarDatos(); };
        }

        // ─────────────────────────── TARJETAS ───────────────────────────

        private void ConstruirTarjetas()
        {
            flpCards.Controls.Clear();
            _cardTotalVentas = CrearStat("TOTAL VENTAS", "$ 0", UiTheme.TextPrimary);
            _cardCobrado     = CrearStat("COBRADO",      "$ 0", Color.FromArgb(21, 128, 61));
            _cardPendiente   = CrearStat("PENDIENTE",    "$ 0", Color.FromArgb(185, 28, 28));
            _cardHoy         = CrearStat("VENTAS HOY",   "0",   UiTheme.TextPrimary);

            flpCards.Controls.Add(_cardTotalVentas);
            flpCards.Controls.Add(_cardCobrado);
            flpCards.Controls.Add(_cardPendiente);
            flpCards.Controls.Add(_cardHoy);
        }

        private static Guna2Panel CrearStat(string titulo, string valor, Color valorColor)
        {
            var contenedor = new Guna2Panel
            {
                FillColor    = System.Drawing.Color.Transparent,
                BorderRadius = 0,
                Size         = new Size(155, 52),
                Margin       = new Padding(0, 0, 24, 0)
            };

            var lblT = new Label
            {
                Text      = titulo,
                Font      = new Font(UiTheme.FontFamily, 7.5F, FontStyle.Bold),
                ForeColor = UiTheme.TextSecondary,
                AutoSize  = true,
                Location  = new Point(0, 2),
                Tag       = "titulo"
            };

            var lblV = new Label
            {
                Text      = valor,
                Font      = new Font(UiTheme.FontFamily, 14F, FontStyle.Bold),
                ForeColor = valorColor,
                AutoSize  = true,
                Location  = new Point(0, 20),
                Tag       = "valor"
            };

            contenedor.Controls.Add(lblT);
            contenedor.Controls.Add(lblV);
            return contenedor;
        }

        private static void SetCardValue(Guna2Panel? card, string valor)
        {
            if (card == null) return;
            foreach (Control c in card.Controls)
                if (c is Label lbl && lbl.Tag?.ToString() == "valor")
                    lbl.Text = valor;
        }

        // ─────────────────────────── GRILLA ───────────────────────────

        private void ConfigurarColumnas()
        {
            DataGridViewStyler.ApplyModernStyle(dgvVentas);
            dgvVentas.AutoGenerateColumns = false;
            dgvVentas.Columns.Clear();

            dgvVentas.Columns.Add(new DataGridViewTextBoxColumn { Name = "ID", DataPropertyName = "ID", Visible = false });

            dgvVentas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Fecha",
                HeaderText = "FECHA",
                DataPropertyName = "Fecha",
                Width = 130,
                DefaultCellStyle = { Format = "yyyy-MM-dd HH:mm", Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            var colNum = new DataGridViewTextBoxColumn
            { Name = "Numero", HeaderText = "Nº VENTA", DataPropertyName = "Numero", Width = 120 };
            colNum.DefaultCellStyle.ForeColor = Color.FromArgb(80, 104, 140);
            colNum.DefaultCellStyle.Font = new Font(UiTheme.FontFamily, 9, FontStyle.Bold);
            dgvVentas.Columns.Add(colNum);

            dgvVentas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Cliente",
                HeaderText = "CLIENTE",
                DataPropertyName = "Cliente",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvVentas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Total",
                HeaderText = "TOTAL",
                DataPropertyName = "Total",
                Width = 110,
                DefaultCellStyle = { Format = "$ #,##0", Alignment = DataGridViewContentAlignment.MiddleRight,
                                   Font = new Font(UiTheme.FontFamily, 10, FontStyle.Bold) }
            });

            dgvVentas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CantProductos",
                HeaderText = "CANT. PRODUCTOS",
                DataPropertyName = "CantProductos",
                Width = 130,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvVentas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Pagado",
                HeaderText = "COBRADO",
                DataPropertyName = "Pagado",
                Width = 110,
                DefaultCellStyle = { Format = "$ #,##0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            dgvVentas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Saldo",
                HeaderText = "SALDO",
                DataPropertyName = "Saldo",
                Width = 110,
                DefaultCellStyle = { Format = "$ #,##0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            dgvVentas.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Estado",
                HeaderText = "ESTADO",
                DataPropertyName = "Estado",
                Width = 130,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            // ACCIONES — two button-like columns
            var colVer = new DataGridViewButtonColumn
            {
                Name = "ColVer",
                HeaderText = "ACCIONES",
                Text = "Ver",
                UseColumnTextForButtonValue = true,
                Width = 90,
                FlatStyle = FlatStyle.Flat
            };
            ApplyPlainGridAction(colVer, Color.FromArgb(37, 99, 235));
            colVer.Text = "Ticket";
            dgvVentas.Columns.Add(colVer);

            var colAbonar = new DataGridViewButtonColumn
            {
                Name = "ColAbonar",
                HeaderText = "",
                Text = "Abonar",
                UseColumnTextForButtonValue = true,
                Width = 90,
                FlatStyle = FlatStyle.Flat
            };
            ApplyPlainGridAction(colAbonar, Color.FromArgb(21, 128, 61));
            colAbonar.Text = "Cobrar";
            dgvVentas.Columns.Add(colAbonar);
        }

        private static void ApplyPlainGridAction(DataGridViewButtonColumn column, Color foreColor)
        {
            column.DefaultCellStyle.BackColor = Color.White;
            column.DefaultCellStyle.ForeColor = foreColor;
            column.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 237, 248);
            column.DefaultCellStyle.SelectionForeColor = foreColor;
            column.DefaultCellStyle.Font = new Font(UiTheme.FontFamily, 9F, FontStyle.Bold);
            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        // ─────────────────────────── EVENTOS ───────────────────────────

        private void ConfigurarEventos()
        {
            btnBuscar.Click += (_, _) => CargarDatos();
            btnTabTodas.Click += (_, _) => CargarDatos();
            btnTabCobradas.Click += (_, _) => CargarDatos();
            btnTabPendientes.Click += (_, _) => CargarDatos();

            dgvVentas.CellFormatting += DgvVentas_CellFormatting;
            dgvVentas.CellContentClick += DgvVentas_AccionesClick;

            btnAbonarModern.Click += btnAbonar_Click;
            if (btnAnular != null) btnAnular.Click += BtnAnular_Click;
        }

        // ─────────────────────────── CARGAR ───────────────────────────

        private void CargarDatos()
        {
            try
            {
                DateTime desde = dtpDesde.Value.Date;
                DateTime hasta = dtpHasta.Value.Date.AddDays(1).AddTicks(-1);
                string busqueda = txtBusqueda.Text.Trim();
                lblFechaHeader.Visible = false;

                var ventas = _ventaService.FiltrarVentas(desde, hasta, busqueda);

                var todos = ventas.Select(v => new
                {
                    ID = v.SaleId,
                    Fecha = v.SaleDate ?? DateTime.MinValue,
                    Numero = v.NumeroVenta ?? $"Ref-{v.SaleId}",
                    Cliente = v.Client != null ? $"{v.Client.FirstName} {v.Client.LastName}" : "Consumidor Final",
                    Estado = string.IsNullOrEmpty(v.Status) ? SaleStatus.Pendiente : v.Status.ToUpper(),
                    Total = v.TotalAmount,
                    // Cantidad de PRODUCTOS únicamente (excluye servicios)
                    CantProductos = v.SaleDetails != null
                        ? v.SaleDetails.Where(d => d.ProductId != null).Sum(d => d.Quantity)
                        : 0,
                    Pagado = v.AmountPaid ?? 0m,
                    Saldo = (v.TotalAmount - (v.AmountPaid ?? 0m)) > 0.05m
                              ? (v.TotalAmount - (v.AmountPaid ?? 0m)) : 0m,
                    Metodo = (v.Payments != null && v.Payments.Any())
                              ? (v.Payments.Count > 1 ? "Mixto" : (v.Payments.First().PaymentMethod ?? "-"))
                              : "Cta.Cte.",
                    Usuario = v.User?.Username ?? "-"
                }).OrderByDescending(x => x.Fecha).ToList();

                // Tab filter
                var datosVisuales = todos.AsEnumerable();
                if (btnTabCobradas.Checked)
                    datosVisuales = datosVisuales.Where(x => x.Estado == SaleStatus.Pagado);
                else if (btnTabPendientes.Checked)
                    datosVisuales = datosVisuales.Where(x => x.Estado == SaleStatus.Pendiente);
                var lista = datosVisuales.ToList();

                dgvVentas.DataSource = lista;
                lblEstadoVacio.Visible = (lista.Count == 0);

                // Summary cards
                decimal totalVentas = lista.Sum(x => x.Total);
                decimal totalCobrado = lista.Sum(x => x.Pagado);
                decimal totalDeuda = lista.Sum(x => x.Saldo);
                int hoy = todos.Count(x => x.Fecha.Date == DateTime.Today);

                SetCardValue(_cardTotalVentas, totalVentas.ToString("C0"));
                SetCardValue(_cardCobrado, totalCobrado.ToString("C0"));
                SetCardValue(_cardPendiente, totalDeuda.ToString("C0"));
                SetCardValue(_cardHoy, hoy.ToString());

                lblTotalPeriodo.Text = $"Período: {desde:dd/MM/yyyy} - {dtpHasta.Value.Date:dd/MM/yyyy}  |  Facturado: {totalVentas:C0}  |  Cobrado: {totalCobrado:C0}  |  Deuda: {totalDeuda:C0}";

                // Hide/show ColAbonar per row after bind
                HidePagoButtonForPagadas();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error cargando datos: {ex.Message}");
            }
        }

        private void HidePagoButtonForPagadas()
        {
            // We use CellFormatting to hide the abonar button for non-pending rows
        }

        // ─────────────────────────── FORMATEO ───────────────────────────

        private void DgvVentas_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvVentas.Rows[e.RowIndex].DataBoundItem is not { } item) return;

            e.CellStyle!.SelectionBackColor = Color.FromArgb(232, 237, 248);
            e.CellStyle.SelectionForeColor = Color.FromArgb(138, 158, 183);

            string colName = dgvVentas.Columns[e.ColumnIndex].Name;
            string estado = item.GetType().GetProperty("Estado")?.GetValue(item)?.ToString() ?? "";
            var saldoObj = item.GetType().GetProperty("Saldo")?.GetValue(item);
            decimal saldo = saldoObj is decimal d ? d : 0m;

            if (colName == "Estado")
            {
                if (estado == SaleStatus.Pagado)
                {
                    e.Value = "Cobrada";
                    e.CellStyle.BackColor = Color.FromArgb(240, 253, 244);
                    e.CellStyle.ForeColor = Color.FromArgb(21, 128, 61);
                    e.CellStyle.Font = new Font(UiTheme.FontFamily, 9F, FontStyle.Bold);
                    e.CellStyle.SelectionBackColor = Color.FromArgb(220, 252, 231);
                    e.CellStyle.SelectionForeColor = Color.FromArgb(21, 128, 61);
                    e.FormattingApplied = true;
                }
                else if (estado == SaleStatus.Pendiente)
                {
                    e.Value = "Pendiente";
                    e.CellStyle.BackColor = Color.FromArgb(255, 251, 235);
                    e.CellStyle.ForeColor = Color.FromArgb(180, 83, 9);
                    e.CellStyle.Font = new Font(UiTheme.FontFamily, 9F, FontStyle.Bold);
                    e.CellStyle.SelectionBackColor = Color.FromArgb(254, 243, 199);
                    e.CellStyle.SelectionForeColor = Color.FromArgb(180, 83, 9);
                    e.FormattingApplied = true;
                }
                else if (estado == SaleStatus.Anulada)
                {
                    e.Value = "Anulada";
                    e.CellStyle.BackColor = Color.FromArgb(254, 242, 242);
                    e.CellStyle.ForeColor = Color.FromArgb(185, 28, 28);
                    e.CellStyle.Font = new Font(UiTheme.FontFamily, 9F, FontStyle.Bold);
                    e.FormattingApplied = true;
                }
            }

            if (colName == "Saldo")
            {
                if (saldo > 0)
                {
                    e.CellStyle.ForeColor = Color.FromArgb(220, 38, 38);
                    e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                }
                else
                {
                    e.Value = "—";
                    e.CellStyle.ForeColor = Color.FromArgb(209, 213, 219);
                    e.FormattingApplied = true;
                }
            }

            if (colName == "Pagado")
            {
                var pagadoObj = item.GetType().GetProperty("Pagado")?.GetValue(item);
                decimal pagado = pagadoObj is decimal p ? p : 0m;
                e.CellStyle.ForeColor = pagado > 0
                    ? Color.FromArgb(21, 128, 61)
                    : Color.FromArgb(156, 163, 175);
            }

            // Hide abonar button when not pending
            if (colName == "ColAbonar" && estado != SaleStatus.Pendiente)
            {
                e.Value = "";
                e.CellStyle.BackColor = Color.White;
                e.FormattingApplied = true;
            }
        }

        // ─────────────────────────── ACCIONES EN GRILLA ───────────────────────────

        private void DgvVentas_AccionesClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string colName = dgvVentas.Columns[e.ColumnIndex].Name;

            var item = dgvVentas.Rows[e.RowIndex].DataBoundItem;
            if (item == null) return;

            int saleId = (int)(item.GetType().GetProperty("ID")?.GetValue(item) ?? 0);
            string estado = item.GetType().GetProperty("Estado")?.GetValue(item)?.ToString() ?? "";
            var saldoObj = item.GetType().GetProperty("Saldo")?.GetValue(item);
            decimal saldo = saldoObj is decimal d ? d : 0m;

            if (colName == "ColVer")
            {
                AbrirDetalleVenta(saleId);
            }
            else if (colName == "ColAbonar" && estado == SaleStatus.Pendiente && saldo > 0)
            {
                AbrirRegistrarPago(saleId, saldo);
            }
        }

        private void AbrirDetalleVenta(int saleId)
        {
            try
            {
                var venta = _ventaService.ObtenerVentaPorId(saleId);
                if (venta == null) { MessageBox.Show("Venta no encontrada."); return; }
                string profesional = "-";
                if (venta.ProfessionalId.HasValue)
                {
                    var profService = _serviceProvider.GetService<ProfessionalService>();
                    profesional = profService?.ObtenerPorId(venta.ProfessionalId.Value)?.FullName ?? "-";
                }
                using var frm = new frmDetalleVenta(venta, profesional);
                ModalHelper.ShowDimmed(this, frm);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir detalle: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AbrirRegistrarPago(int saleId, decimal saldo)
        {
            try
            {
                using var frm = new frmRegistrarPago(_paymentService, saleId, saldo, _userId);
                if (ModalHelper.ShowDimmed(this, frm) == DialogResult.OK)
                    CargarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir pago: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─────────────────────────── ABONAR / ANULAR (botones superiores) ───────────────────────────

        private void btnAbonar_Click(object? sender, EventArgs e)
        {
            if (dgvVentas.CurrentRow?.DataBoundItem is not { } item) return;
            var propId = item.GetType().GetProperty("ID");
            var propSaldo = item.GetType().GetProperty("Saldo");
            if (propId?.GetValue(item) is not int saleId) return;
            decimal saldo = propSaldo?.GetValue(item) is decimal d ? d : 0m;
            if (saldo <= 0) return;
            AbrirRegistrarPago(saleId, saldo);
        }

        private async void BtnAnular_Click(object? sender, EventArgs e)
        {
            if (dgvVentas.CurrentRow?.DataBoundItem is not { } item) return;
            if (item.GetType().GetProperty("ID")?.GetValue(item) is not int saleId) return;
            string numero = item.GetType().GetProperty("Numero")?.GetValue(item)?.ToString() ?? "";
            string roleName = SesionActual.Usuario.Role?.Name ?? "";

            if (roleName.Equals("Recepcionista", StringComparison.OrdinalIgnoreCase))
            {
                string motivo = Microsoft.VisualBasic.Interaction.InputBox(
                    $"Anulando venta #{numero}. Ingresá el motivo:", "Motivo de Anulación", "");
                if (string.IsNullOrWhiteSpace(motivo))
                {
                    MessageBox.Show("Anulación cancelada — el motivo es obligatorio.", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                try
                {
                    await _ventaService.AnularVentaAsync(saleId, _userId, SesionActual.Usuario.Username ?? "Recepcionista");
                    MessageBox.Show("Venta anulada.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarDatos();
                }
                catch (Exception ex) { MessageBox.Show("Error al anular: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
            else if (roleName.Equals("Administrador", StringComparison.OrdinalIgnoreCase) ||
                     roleName.Equals("Administrador General", StringComparison.OrdinalIgnoreCase))
            {
                if (MessageBox.Show($"¿Anular venta {numero}?\n\nSe revertirá el stock y el dinero en caja.", "Confirmar Anulación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        await _ventaService.AnularVentaAsync(saleId, _userId, SesionActual.Usuario.Username ?? "Admin");
                        MessageBox.Show("Venta anulada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarDatos();
                    }
                    catch (Exception ex) { MessageBox.Show("Error al anular: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
            }
        }

        // ─────────────────────────── TICKET (legacy) ───────────────────────────

        private void DgvVentas_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvVentas.Columns[e.ColumnIndex].Name != "btnImprimir") return;
            try
            {
                int idVenta = (int)dgvVentas.Rows[e.RowIndex].Cells["ID"].Value;
                var venta = _ventaService.ObtenerVentaPorId(idVenta);
                if (venta == null) { MessageBox.Show("No se encontró la venta."); return; }
                if (!string.IsNullOrEmpty(venta.TicketPath) && File.Exists(venta.TicketPath))
                {
                    var p = new Process { StartInfo = new ProcessStartInfo(venta.TicketPath) { UseShellExecute = true } };
                    p.Start();
                }
                else
                {
                    var ticketService = _serviceProvider.GetRequiredService<TicketService>();
                    string nuevoPath = ticketService.GenerarTicketPDF(venta);
                    _ventaService.ActualizarRutaTicket(venta.SaleId, nuevoPath);
                    var p = new Process { StartInfo = new ProcessStartInfo(nuevoPath) { UseShellExecute = true } };
                    p.Start();
                    CargarDatos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al procesar el ticket: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e) { }

        private void dgvVentas_CellContentClick_1(object? sender, DataGridViewCellEventArgs e)
        {
            DgvVentas_CellContentClick(sender, e);
        }
    }
}
