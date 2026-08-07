using CapaDeNegocio;
using CapaDeNegocio.Services;
using CapaEntidad;
using CapaEntidad.Enums;
using CapaPresentacionUI.Base;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ClosedXML.Excel;
using System.IO;

namespace CapaPresentacionUI
{
    public partial class frmReportes : SecureForm
    {
        private readonly ReportService _reportService;
        private readonly ProfessionalService _professionalService;

        public frmReportes(ReportService reportService, PermissionService permissionService, ProfessionalService professionalService)
            : base(permissionService)
        {
            InitializeComponent();
            _reportService = reportService ?? throw new ArgumentNullException(nameof(reportService));
            _professionalService = professionalService ?? throw new ArgumentNullException(nameof(professionalService));

            ConfigurarGrillaProfesional();
            ConfigurarEventos();

            this.Load += FrmReportes_Load;
        }

        private void FrmReportes_Load(object sender, EventArgs e)
        {
            // Fechas por defecto: Día de hoy (Capa 1.5)
            dtpDesde.Value = DateTime.Today;
            dtpHasta.Value = DateTime.Now;

            // IMPORTANTE: cboProfesional debe cargarse ANTES de setear cboTipoReporte.SelectedIndex,
            // porque el SelectedIndexChanged de cboTipoReporte accede a cboProfesional para habilitarlo/
            // resetearlo. Si cboProfesional está vacío en ese momento, tirar SelectedIndex=0 crashea.
            CargarComboProfesionales();

            // Cargar tipos de reportes (Unificamos todos tus botones anteriores en este combo)
            cboTipoReporte.Items.Clear();
            cboTipoReporte.Items.Add("Ventas Detalladas");
            cboTipoReporte.Items.Add("Stock Actual");
            cboTipoReporte.Items.Add("Stock Bajo");
            cboTipoReporte.Items.Add("Stock por Vencer");
            cboTipoReporte.Items.Add("Consumo Interno");
            cboTipoReporte.Items.Add("Top Clientes");
            cboTipoReporte.Items.Add("Clientes con Deuda");
            cboTipoReporte.Items.Add("Productos Más Vendidos");
            cboTipoReporte.SelectedIndex = 0;
        }

        private void CargarComboProfesionales()
        {
            cboProfesional.Items.Clear();
            // Item[0] es la opción "sin filtro". Guardamos "-1" como convención (los IDs reales son > 0).
            cboProfesional.Items.Add(new ProfesionalItem { Id = -1, Nombre = "Todos los profesionales" });
            foreach (var p in _professionalService.ListarActivos())
                cboProfesional.Items.Add(new ProfesionalItem { Id = p.ProfessionalId, Nombre = p.FullName });
            cboProfesional.DisplayMember = nameof(ProfesionalItem.Nombre);
            cboProfesional.ValueMember   = nameof(ProfesionalItem.Id);
            // Guard: aunque siempre hay al menos "Todos los profesionales", protegemos por si algo raro pasa.
            if (cboProfesional.Items.Count > 0)
                cboProfesional.SelectedIndex = 0;
        }

        // Item para el combo de profesionales. Id=-1 = "sin filtro".
        private sealed class ProfesionalItem
        {
            public int Id { get; set; }
            public string Nombre { get; set; } = "";
            public override string ToString() => Nombre;
        }

        // Devuelve el profesionalId a filtrar, o null si es "Todos los profesionales".
        private int? GetProfesionalIdSeleccionado()
        {
            if (cboProfesional.SelectedItem is ProfesionalItem it && it.Id > 0) return it.Id;
            return null;
        }

        private void ConfigurarGrillaProfesional()
        {
            DataGridViewStyler.AplicarEstilo(dgvReportes);
        }

        private void ConfigurarEventos()
        {
            btnGenerar.Click += BtnGenerar_Click;
            btnExportar.Click += BtnExportar_Click;
            cboFiltroRapido.SelectedIndexChanged += CboFiltroRapido_SelectedIndexChanged;

            cboTipoReporte.SelectedIndexChanged += (s, e) =>
            {
                string rep = cboTipoReporte.SelectedItem?.ToString() ?? "";
                bool requiereFechas = !rep.Contains("Stock") && !rep.Contains("Deuda");
                dtpDesde.Enabled = requiereFechas;
                dtpHasta.Enabled = requiereFechas;

                // El filtro por profesional solo aplica al Consumo Interno.
                bool esConsumo = rep == "Consumo Interno";
                cboProfesional.Enabled = esConsumo;
                lblProfesional.ForeColor = esConsumo
                    ? System.Drawing.Color.FromArgb(120, 120, 120)
                    : System.Drawing.Color.FromArgb(200, 200, 200);
                // Guard: si el combo aún no fue poblado (orden de inicialización)
                // o quedó vacío por algún motivo, no tocar SelectedIndex — crashea.
                if (!esConsumo && cboProfesional.Items.Count > 0 && cboProfesional.SelectedIndex > 0)
                    cboProfesional.SelectedIndex = 0; // resetear a "Todos" para no confundir

                GenerarPreviewReporte();
            };

            dtpDesde.ValueChanged += (s, e) => GenerarPreviewReporte();
            dtpHasta.ValueChanged += (s, e) => GenerarPreviewReporte();
            cboProfesional.SelectedIndexChanged += (s, e) =>
            {
                // Solo regenera si estamos viendo el reporte de consumo interno.
                if (cboTipoReporte.SelectedItem?.ToString() == "Consumo Interno")
                    GenerarPreviewReporte();
            };
        }

        private void CboFiltroRapido_SelectedIndexChanged(object? sender, EventArgs e)
        {
            var hoy = DateTime.Today;
            switch (cboFiltroRapido.SelectedItem?.ToString())
            {
                case "Hoy":
                    dtpDesde.Value = hoy;
                    dtpHasta.Value = DateTime.Now;
                    break;
                case "Esta Semana":
                    int diff = (7 + (hoy.DayOfWeek - DayOfWeek.Monday)) % 7;
                    dtpDesde.Value = hoy.AddDays(-1 * diff).Date;
                    dtpHasta.Value = DateTime.Now;
                    break;
                case "Este Mes":
                    dtpDesde.Value = new DateTime(hoy.Year, hoy.Month, 1);
                    dtpHasta.Value = DateTime.Now;
                    break;
            }
        }

        private void GenerarPreviewReporte()
        {
            try
            {
                string reporte = cboTipoReporte.SelectedItem?.ToString() ?? "";

                switch (reporte)
                {
                    case "Ventas Detalladas": GenerarPreviewVentas(); break;
                    case "Stock Actual": GenerarPreviewStock(); break;
                    case "Stock Bajo": GenerarPreviewStockBajo(); break;
                    case "Stock por Vencer": GenerarPreviewPorVencer(); break;
                    case "Consumo Interno": GenerarPreviewConsumo(); break;
                    case "Top Clientes": GenerarPreviewTopClientes(); break;
                    case "Clientes con Deuda": GenerarPreviewClientesDeuda(); break;
                    case "Productos Más Vendidos": GenerarPreviewProductosMasVendidos(); break;
                }
            }
            catch
            {
                dgvReportes.DataSource = null;
                dgvReportes.Rows.Clear();
                lblTotalPeriodo.Text = "Error cargando preview...";
            }
        }

        private void GenerarPreviewVentas()
        {
            ConfigurarGrillaVentas();
            var desde = dtpDesde.Value;
            var hasta = dtpHasta.Value;

            var ventas = _reportService.ObtenerReporteVentas(desde, hasta, "TODOS", null).Take(10).ToList();
            var resumen = _reportService.ObtenerResumenVentas(desde, hasta);

            dgvReportes.Rows.Clear();
            foreach (var v in ventas)
            {
                dgvReportes.Rows.Add(
                    v.FechaVenta.ToString("dd/MM/yyyy HH:mm"),
                    v.NumeroVenta,
                    v.Cliente,
                    v.Total.ToString("C2"),
                    v.Pagado.ToString("C2"),
                    v.Estado,
                    v.MetodoPago,
                    v.Usuario
                );
            }

            lblTotalPeriodo.Text = $"Total: {resumen.TotalVentas:C2} | Pagado: {resumen.TotalPagado:C2} | Pendiente: {resumen.TotalPendiente:C2} ({resumen.CantidadVentas} ventas)";
        }

        private void GenerarPreviewStock()
        {
            ConfigurarGrillaStock();
            var productos = _reportService.ObtenerReporteStock().Take(10).ToList();

            dgvReportes.Rows.Clear();
            foreach (var p in productos)
            {
                var color = p.EstadoStock == "SIN_STOCK" ? ColorTranslator.FromHtml("#DC2626") :
                            p.EstadoStock == "BAJO" ? ColorTranslator.FromHtml("#F5A623") :
                            p.EstadoStock == "POR_VENCER" ? ColorTranslator.FromHtml("#F5A623") : ColorTranslator.FromHtml("#16A34A");

                var row = dgvReportes.Rows.Add(
                    p.Nombre, p.Categoria, p.Marca, p.StockActual,
                    p.StockMinimo, p.EstadoStock,
                    p.PrecioVenta.ToString("C2"), p.PrecioCompra.ToString("C2")
                );
                dgvReportes.Rows[row].Cells[5].Style.ForeColor = color;
                dgvReportes.Rows[row].Cells[5].Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            }

            var todosProductos = _reportService.ObtenerReporteStock();
            lblTotalPeriodo.Text = $"Total catálogo: {todosProductos.Count()} | Mostrando primeros 10";
        }

        private void GenerarPreviewStockBajo()
        {
            ConfigurarGrillaStock();
            var productos = _reportService.ObtenerProductosBajoStock().Take(10).ToList();
            dgvReportes.Rows.Clear();
            foreach (var p in productos)
            {
                var row = dgvReportes.Rows.Add(
                    p.Nombre, p.Categoria, p.Marca, p.StockActual,
                    p.StockMinimo, p.EstadoStock,
                    p.PrecioVenta.ToString("C2"), p.PrecioCompra.ToString("C2")
                );
                dgvReportes.Rows[row].Cells[5].Style.ForeColor = ColorTranslator.FromHtml("#DC2626");
            }

            var todosBajo = _reportService.ObtenerProductosBajoStock();
            lblTotalPeriodo.Text = $"Stock crítico: {todosBajo.Count()} | Mostrando primeros 10";
        }

        private void GenerarPreviewPorVencer()
        {
            ConfigurarGrillaStock();
            var productos = _reportService.ObtenerProductosPorVencer(30).Take(10).ToList();
            dgvReportes.Rows.Clear();
            foreach (var p in productos)
            {
                var row = dgvReportes.Rows.Add(
                    p.Nombre, p.Categoria, p.Marca, p.StockActual,
                    p.StockMinimo, p.EstadoStock,
                    p.PrecioVenta.ToString("C2"), p.PrecioCompra.ToString("C2")
                );
                dgvReportes.Rows[row].Cells[5].Style.ForeColor = ColorTranslator.FromHtml("#F5A623");
            }

            var todosPorVencer = _reportService.ObtenerProductosPorVencer(30);
            lblTotalPeriodo.Text = $"Por vencer: {todosPorVencer.Count()} | Mostrando primeros 10";
        }

        private void GenerarPreviewConsumo()
        {
            ConfigurarGrillaConsumo();
            var desde = dtpDesde.Value;
            var hasta = dtpHasta.Value;
            int? profId = GetProfesionalIdSeleccionado();

            var consumos = _reportService.ObtenerReporteConsumoInterno(desde, hasta, profId).Take(10).ToList();

            dgvReportes.Rows.Clear();
            foreach (var c in consumos)
            {
                dgvReportes.Rows.Add(
                    c.Fecha.ToString("dd/MM/yyyy HH:mm"),
                    c.Profesional,
                    c.Producto,
                    c.Cantidad,
                    c.CostoTotal.ToString("C2")
                );
            }

            var todoConsumo = _reportService.ObtenerReporteConsumoInterno(desde, hasta, profId);
            lblTotalPeriodo.Text = $"Inversión: {todoConsumo.Sum(c => c.CostoTotal):C2} | {todoConsumo.Count()} movimientos";
        }

        private void GenerarPreviewTopClientes()
        {
            ConfigurarGrillaClientes();
            var desde = dtpDesde.Value;
            var hasta = dtpHasta.Value;

            var clientes = _reportService.ObtenerTopClientes(desde, hasta, 20).Take(10).ToList();

            dgvReportes.Rows.Clear();
            foreach (var c in clientes)
            {
                dgvReportes.Rows.Add(
                    c.Nombre, c.Telefono, c.CantidadCompras,
                    c.TotalComprado.ToString("C2"),
                    c.DeudaPendiente.ToString("C2"),
                    c.UltimaCompra?.ToString("dd/MM/yyyy") ?? "-"
                );
            }

            var todosClientes = _reportService.ObtenerTopClientes(desde, hasta, 20);
            lblTotalPeriodo.Text = $"Top 20 Clientes | Total: {todosClientes.Sum(c => c.TotalComprado):C2} | Mostrando primeros 10";
        }

        private void GenerarPreviewClientesDeuda()
        {
            ConfigurarGrillaClientes();
            var clientes = _reportService.ObtenerClientesConDeuda().Take(10).ToList();

            dgvReportes.Rows.Clear();
            foreach (var c in clientes)
            {
                var row = dgvReportes.Rows.Add(
                    c.Nombre, c.Telefono, c.CantidadCompras,
                    c.TotalComprado.ToString("C2"),
                    c.DeudaPendiente.ToString("C2"),
                    c.UltimaCompra?.ToString("dd/MM/yyyy") ?? "-"
                );
                dgvReportes.Rows[row].Cells[4].Style.ForeColor = ColorTranslator.FromHtml("#DC2626");
            }

            var todosDeuda = _reportService.ObtenerClientesConDeuda();
            lblTotalPeriodo.Text = $"Deuda a recuperar: {todosDeuda.Sum(c => c.DeudaPendiente):C2} | {todosDeuda.Count()} clientes";
        }

        private void GenerarPreviewProductosMasVendidos()
        {
            ConfigurarGrillaProductos();
            var desde = dtpDesde.Value;
            var hasta = dtpHasta.Value;

            var productos = _reportService.ObtenerProductosMasVendidos(desde, hasta, 15).Take(10).ToList();

            dgvReportes.Rows.Clear();
            foreach (var p in productos)
            {
                dgvReportes.Rows.Add(
                    p.NombreProducto, p.Categoria, p.CantidadVendida,
                    p.TotalVendido.ToString("C2"),
                    p.CostoTotal.ToString("C2"),
                    p.Ganancia.ToString("C2")
                );
            }

            var todosProductos = _reportService.ObtenerProductosMasVendidos(desde, hasta, 15);
            lblTotalPeriodo.Text = $"Top 15 Productos | Ganancia: {todosProductos.Sum(p => p.Ganancia):C2} | Mostrando primeros 10";
        }

        private void BtnExportar_Click(object sender, EventArgs e)
        {
            if (dgvReportes.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos generados para exportar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string nombreReporte = cboTipoReporte.SelectedItem?.ToString()?.Replace(" ", "_") ?? "Reporte";

                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Excel Workbook|*.xlsx";
                    sfd.FileName = $"{nombreReporte}_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";
                    sfd.Title = "Exportar Reporte a Excel";

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        Cursor = Cursors.WaitCursor;

                        using (var workbook = new XLWorkbook())
                        {
                            var worksheet = workbook.Worksheets.Add("Reporte");

                            // 1. Escribir Cabeceras
                            for (int i = 0; i < dgvReportes.Columns.Count; i++)
                            {
                                var cell = worksheet.Cell(1, i + 1);
                                cell.Value = dgvReportes.Columns[i].HeaderText;

                                // Estilo a la cabecera
                                cell.Style.Font.Bold = true;
                                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#111111");
                                cell.Style.Font.FontColor = XLColor.White;
                            }

                            // 2. Escribir Filas de Datos
                            for (int i = 0; i < dgvReportes.Rows.Count; i++)
                            {
                                for (int j = 0; j < dgvReportes.Columns.Count; j++)
                                {
                                    var valorCelda = dgvReportes.Rows[i].Cells[j].Value?.ToString();
                                    worksheet.Cell(i + 2, j + 1).Value = valorCelda;
                                }
                            }

                            // 3. Ajustar el ancho de las columnas automáticamente al contenido
                            worksheet.Columns().AdjustToContents();

                            // 4. Guardar archivo
                            workbook.SaveAs(sfd.FileName);
                        }

                        MessageBox.Show("Reporte exportado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al exportar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }
        private void BtnGenerar_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                string reporte = cboTipoReporte.SelectedItem?.ToString() ?? "";

                switch (reporte)
                {
                    case "Ventas Detalladas": GenerarReporteVentas(); break;
                    case "Stock Actual": GenerarReporteStock(); break;
                    case "Stock Bajo": GenerarReporteStockBajo(); break;
                    case "Stock por Vencer": GenerarReportePorVencer(); break;
                    case "Consumo Interno": GenerarReporteConsumo(); break;
                    case "Top Clientes": GenerarTopClientes(); break;
                    case "Clientes con Deuda": GenerarClientesDeuda(); break;
                    case "Productos Más Vendidos": GenerarProductosMasVendidos(); break;
                    default: MessageBox.Show("Seleccione un reporte válido."); break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar reporte: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        #region CONFIGURACIÓN DINÁMICA DE COLUMNAS (Tus métodos originales adaptados)

        private void ConfigurarGrillaVentas()
        {
            dgvReportes.Columns.Clear();
            dgvReportes.Columns.Add("Fecha", "Fecha");
            dgvReportes.Columns.Add("Numero", "N° Venta");
            dgvReportes.Columns.Add("Cliente", "Cliente");
            dgvReportes.Columns.Add("Total", "Total");
            dgvReportes.Columns.Add("Pagado", "Pagado");
            dgvReportes.Columns.Add("Estado", "Estado");
            dgvReportes.Columns.Add("Metodo", "Método Pago");
            dgvReportes.Columns.Add("Usuario", "Usuario");
        }

        private void ConfigurarGrillaStock()
        {
            dgvReportes.Columns.Clear();
            dgvReportes.Columns.Add("Producto", "Producto");
            dgvReportes.Columns.Add("Categoria", "Categoría");
            dgvReportes.Columns.Add("Marca", "Marca");
            dgvReportes.Columns.Add("Stock", "Stock");
            dgvReportes.Columns.Add("Minimo", "Mínimo");
            dgvReportes.Columns.Add("Estado", "Estado");
            dgvReportes.Columns.Add("Venta", "P. Venta");
            dgvReportes.Columns.Add("Compra", "P. Compra");
        }

        private void ConfigurarGrillaConsumo()
        {
            dgvReportes.Columns.Clear();
            dgvReportes.Columns.Add("Fecha", "Fecha");
            dgvReportes.Columns.Add("Profesional", "Profesional");
            dgvReportes.Columns.Add("Producto", "Producto");
            dgvReportes.Columns.Add("Cantidad", "Cantidad");
            dgvReportes.Columns.Add("Costo", "Costo Total");
        }

        private void ConfigurarGrillaClientes()
        {
            dgvReportes.Columns.Clear();
            dgvReportes.Columns.Add("Nombre", "Nombre");
            dgvReportes.Columns.Add("Telefono", "Teléfono");
            dgvReportes.Columns.Add("Compras", "N° Compras");
            dgvReportes.Columns.Add("Total", "Total Comprado");
            dgvReportes.Columns.Add("Deuda", "Deuda");
            dgvReportes.Columns.Add("Ultima", "Última Compra");
        }

        private void ConfigurarGrillaProductos()
        {
            dgvReportes.Columns.Clear();
            dgvReportes.Columns.Add("Producto", "Producto");
            dgvReportes.Columns.Add("Categoria", "Categoría");
            dgvReportes.Columns.Add("Cantidad", "Cantidad Vendida");
            dgvReportes.Columns.Add("Total", "Total Vendido");
            dgvReportes.Columns.Add("Costo", "Costo");
            dgvReportes.Columns.Add("Ganancia", "Ganancia");
        }

        #endregion

        #region TUS MÉTODOS DE GENERACIÓN (Restaurados y apuntando a dgvReportes)

        private void GenerarReporteVentas()
        {
            ConfigurarGrillaVentas();
            var desde = dtpDesde.Value;
            var hasta = dtpHasta.Value;

            // Nota: Como quitamos los combos específicos para hacer el diseño más limpio, 
            // pasamos "TODOS" por defecto. Si necesitas estos filtros en pantalla, 
            // puedes agregar los controles al panelFiltros.
            var ventas = _reportService.ObtenerReporteVentas(desde, hasta, "TODOS", null);
            var resumen = _reportService.ObtenerResumenVentas(desde, hasta);

            dgvReportes.Rows.Clear();
            foreach (var v in ventas)
            {
                dgvReportes.Rows.Add(
                    v.FechaVenta.ToString("dd/MM/yyyy HH:mm"),
                    v.NumeroVenta,
                    v.Cliente,
                    v.Total.ToString("C2"),
                    v.Pagado.ToString("C2"),
                    v.Estado,
                    v.MetodoPago,
                    v.Usuario
                );
            }

            lblTotalPeriodo.Text = $"Ventas: {resumen.TotalVentas:C2} | Pagado: {resumen.TotalPagado:C2} | Pendiente: {resumen.TotalPendiente:C2}";
        }

        private void GenerarReporteStock()
        {
            ConfigurarGrillaStock();
            var productos = _reportService.ObtenerReporteStock();

            dgvReportes.Rows.Clear();
            foreach (var p in productos)
            {
                // Restauramos tu lógica de colores exactos
                var color = p.EstadoStock == "SIN_STOCK" ? ColorTranslator.FromHtml("#DC2626") :
                            p.EstadoStock == "BAJO" ? ColorTranslator.FromHtml("#F5A623") :
                            p.EstadoStock == "POR_VENCER" ? ColorTranslator.FromHtml("#F5A623") : ColorTranslator.FromHtml("#16A34A");

                var row = dgvReportes.Rows.Add(
                    p.Nombre, p.Categoria, p.Marca, p.StockActual,
                    p.StockMinimo, p.EstadoStock,
                    p.PrecioVenta.ToString("C2"), p.PrecioCompra.ToString("C2")
                );
                dgvReportes.Rows[row].Cells[5].Style.ForeColor = color;
                dgvReportes.Rows[row].Cells[5].Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            }
            lblTotalPeriodo.Text = $"Total de Ítems en Catálogo: {productos.Count()}";
        }

        private void GenerarReporteStockBajo()
        {
            ConfigurarGrillaStock();
            var productos = _reportService.ObtenerProductosBajoStock();
            dgvReportes.Rows.Clear();
            foreach (var p in productos)
            {
                var row = dgvReportes.Rows.Add(
                    p.Nombre, p.Categoria, p.Marca, p.StockActual,
                    p.StockMinimo, p.EstadoStock,
                    p.PrecioVenta.ToString("C2"), p.PrecioCompra.ToString("C2")
                );
                dgvReportes.Rows[row].Cells[5].Style.ForeColor = ColorTranslator.FromHtml("#DC2626");
            }
            lblTotalPeriodo.Text = $"Productos con stock crítico: {productos.Count()}";
        }

        private void GenerarReportePorVencer()
        {
            ConfigurarGrillaStock();
            var productos = _reportService.ObtenerProductosPorVencer(30);
            dgvReportes.Rows.Clear();
            foreach (var p in productos)
            {
                var row = dgvReportes.Rows.Add(
                    p.Nombre, p.Categoria, p.Marca, p.StockActual,
                    p.StockMinimo, p.EstadoStock,
                    p.PrecioVenta.ToString("C2"), p.PrecioCompra.ToString("C2")
                );
                dgvReportes.Rows[row].Cells[5].Style.ForeColor = ColorTranslator.FromHtml("#F5A623");
            }
            lblTotalPeriodo.Text = $"Productos próximos a vencer: {productos.Count()}";
        }

        private void GenerarReporteConsumo()
        {
            ConfigurarGrillaConsumo();
            var desde = dtpDesde.Value;
            var hasta = dtpHasta.Value;
            int? profId = GetProfesionalIdSeleccionado();

            var consumos = _reportService.ObtenerReporteConsumoInterno(desde, hasta, profId);

            dgvReportes.Rows.Clear();
            foreach (var c in consumos)
            {
                dgvReportes.Rows.Add(
                    c.Fecha.ToString("dd/MM/yyyy HH:mm"),
                    c.Profesional,
                    c.Producto,
                    c.Cantidad,
                    c.CostoTotal.ToString("C2")
                );
            }
            lblTotalPeriodo.Text = $"Inversión en Insumos: {consumos.Sum(c => c.CostoTotal):C2}";
        }

        private void GenerarTopClientes()
        {
            ConfigurarGrillaClientes();
            var desde = dtpDesde.Value;
            var hasta = dtpHasta.Value;

            var clientes = _reportService.ObtenerTopClientes(desde, hasta, 20);

            dgvReportes.Rows.Clear();
            foreach (var c in clientes)
            {
                dgvReportes.Rows.Add(
                    c.Nombre, c.Telefono, c.CantidadCompras,
                    c.TotalComprado.ToString("C2"),
                    c.DeudaPendiente.ToString("C2"),
                    c.UltimaCompra?.ToString("dd/MM/yyyy") ?? "-"
                );
            }
            lblTotalPeriodo.Text = $"Top 20 Clientes | Total Comprado: {clientes.Sum(c => c.TotalComprado):C2}";
        }

        private void GenerarClientesDeuda()
        {
            ConfigurarGrillaClientes();
            var clientes = _reportService.ObtenerClientesConDeuda();

            dgvReportes.Rows.Clear();
            foreach (var c in clientes)
            {
                var row = dgvReportes.Rows.Add(
                    c.Nombre, c.Telefono, c.CantidadCompras,
                    c.TotalComprado.ToString("C2"),
                    c.DeudaPendiente.ToString("C2"),
                    c.UltimaCompra?.ToString("dd/MM/yyyy") ?? "-"
                );
                dgvReportes.Rows[row].Cells[4].Style.ForeColor = ColorTranslator.FromHtml("#DC2626");
            }
            lblTotalPeriodo.Text = $"Total en Deuda a Recuperar: {clientes.Sum(c => c.DeudaPendiente):C2}";
        }

        private void GenerarProductosMasVendidos()
        {
            ConfigurarGrillaProductos();
            var desde = dtpDesde.Value;
            var hasta = dtpHasta.Value;

            // Por defecto traemos el Top 15 (puedes ajustar este número)
            var productos = _reportService.ObtenerProductosMasVendidos(desde, hasta, 15);

            dgvReportes.Rows.Clear();
            foreach (var p in productos)
            {
                dgvReportes.Rows.Add(
                    p.NombreProducto, p.Categoria, p.CantidadVendida,
                    p.TotalVendido.ToString("C2"),
                    p.CostoTotal.ToString("C2"),
                    p.Ganancia.ToString("C2")
                );
            }
            lblTotalPeriodo.Text = $"Top 15 Productos | Ganancia Neta: {productos.Sum(p => p.Ganancia):C2}";
        }

        #endregion

        protected override Module GetCurrentModule() => Module.Reportes;
    }
}