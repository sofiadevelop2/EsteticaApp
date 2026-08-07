using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CapaDeNegocio;
using CapaDeNegocio.Services;

namespace CapaPresentacionUI
{
    public partial class frmMovimientos : Form
    {
        private readonly StockMovementService _stockService;
        private readonly ProductoService _productoService;

        public frmMovimientos(StockMovementService stockService, ProductoService productoService)
        {
            InitializeComponent();
            _stockService = stockService ?? throw new ArgumentNullException(nameof(stockService));
            _productoService = productoService;

            AplicarTema();
            ConfigurarEventos();
            ConfigurarGrilla();

            this.Load += (s, e) =>
            {
                this.Dock = DockStyle.Fill;
                dtpDesde.Value = DateTime.Today.AddDays(-30);
                dtpHasta.Value = DateTime.Now;
                CargarProductos();
                CargarDatos();
            };
        }

        private void AplicarTema()
        {
            BackColor = UiTheme.GhostWhite;
            pnlPrincipal.BackColor = UiTheme.GhostWhite;
            pnlTop.BackColor = UiTheme.GhostWhite;
            pnlFiltros.BackColor = UiTheme.GhostWhite;
            pnlGrid.BackColor = UiTheme.GhostWhite;
            cboProducto.FocusedState.BorderColor = UiTheme.FocusBorder;
        }

        private void ConfigurarEventos()
        {
            cboProducto.SelectedIndexChanged += (s, e) => CargarDatos();
            btnBuscar.Click += (s, e) => CargarDatos();
        }

        private void ConfigurarGrilla()
        {
            dgvMovimientos.Columns.Clear();
            dgvMovimientos.AutoGenerateColumns = false;
            DataGridViewStyler.ApplyModernStyle(dgvMovimientos);
            dgvMovimientos.AllowUserToAddRows = false;

            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Fecha", HeaderText = "FECHA", DataPropertyName = "MeasurementDate", Width = 170 });
            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Producto", HeaderText = "PRODUCTO", DataPropertyName = "ProductName", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Cantidad", HeaderText = "CANTIDAD", DataPropertyName = "Cantidad", Width = 110 });
            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Cliente", HeaderText = "CLIENTE", DataPropertyName = "ClientName", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Usuario", HeaderText = "USUARIO", DataPropertyName = "UserName", Width = 160 });
            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn { Name = "StockFinal", HeaderText = "STOCK RESULTANTE", DataPropertyName = "StockFinal", Width = 140 });

            dgvMovimientos.CellFormatting += (sender, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = dgvMovimientos.Rows[e.RowIndex];
                if (row.DataBoundItem is not MovementViewModel vm) return;
                string colName = dgvMovimientos.Columns[e.ColumnIndex].Name;

                if (colName == "Cantidad")
                {
                    e.CellStyle!.Font = new Font(UiTheme.FontFamily ?? "Segoe UI", 10.5F, FontStyle.Bold);
                    e.CellStyle!.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                if (colName == "Fecha" || colName == "Usuario")
                {
                    e.CellStyle!.ForeColor = Color.FromArgb(90, 99, 117);
                }

                // Stock resultante en rojo bold si quedó negativo (consumo interno que
                // superó el stock disponible — visible sin ir a Auditoría).
                if (colName == "StockFinal" && vm.StockFinal < 0)
                {
                    e.CellStyle!.ForeColor = Color.FromArgb(185, 28, 28);
                    e.CellStyle!.Font = new Font(UiTheme.FontFamily ?? "Segoe UI", 10F, FontStyle.Bold);
                }
            };
        }

        private void CargarProductos()
        {
            try
            {
                var productos = _productoService.BuscarProductos("", false, false, false)
                    .OrderBy(p => p.Name)
                    .ToList();

                cboProducto.Items.Clear();
                cboProducto.Items.Add("Todos los productos");

                foreach (var p in productos)
                {
                    cboProducto.Items.Add(p.Name);
                }

                cboProducto.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message);
            }
        }

        private void CargarDatos()
        {
            try
            {
                string pFiltro = cboProducto.SelectedIndex > 0 && cboProducto.SelectedItem != null
                    ? cboProducto.SelectedItem.ToString() ?? ""
                    : "";
                DateTime desde = dtpDesde.Value.Date;
                DateTime hasta = dtpHasta.Value.Date.AddDays(1).AddTicks(-1);
                var lista = _stockService.FiltrarMovimientos(desde, hasta, pFiltro);

                var displayList = lista.Select(m => new MovementViewModel
                {
                    MeasurementDate = m.MovementDate.ToString("yyyy-MM-dd HH:mm"),
                    ProductName = m.Product?.Name ?? "N/A",
                    Cantidad = Math.Abs(m.QuantityChange),
                    ClientName = m.Sale?.Client != null
                        ? $"{m.Sale.Client.FirstName} {m.Sale.Client.LastName}".Trim()
                        : "Consumidor Final",
                    UserName = m.User?.FullName ?? (m.User?.Username ?? "Sistema"),
                    StockFinal = m.StockAfter
                })
                .OrderByDescending(x => x.MeasurementDate)
                .ToList();

                dgvMovimientos.DataSource = displayList;
                lblCount.Text = $"{displayList.Count} movimientos";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar movimientos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private class MovementViewModel
        {
            public string MeasurementDate { get; set; } = "";
            public string ProductName { get; set; } = "";
            public int Cantidad { get; set; }
            public string ClientName { get; set; } = "";
            public string UserName { get; set; } = "";
            public int StockFinal { get; set; }
        }
    }
}
