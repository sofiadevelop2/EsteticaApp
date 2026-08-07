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

namespace CapaPresentacionUI
{
    public partial class frmProductos : SecureForm
    {
        private readonly ProductoService _productoService;
        private readonly StockMovementService _stockService;
        private readonly Action _onProductosCambiados;

        private int _filtroEstado = 1; // 1=Activos, -1=Inactivos
        private bool _filtroBajoStock = false;
        private bool _filtroPorVencer = false;

        public frmProductos(ProductoService productoService, StockMovementService stockService, PermissionService permissionService)
            : base(permissionService)
        {
            InitializeComponent();
            _productoService = productoService ?? throw new ArgumentNullException(nameof(productoService));
            _stockService = stockService ?? throw new ArgumentNullException(nameof(stockService));

            _onProductosCambiados = () =>
            {
                if (InvokeRequired) Invoke(RefrescarTodo);
                else RefrescarTodo();
            };
            _productoService.OnProductosChanged += _onProductosCambiados;

            ConfigurarUI();
            this.Load += (s, e) =>
            {
                this.Dock = DockStyle.Fill;
                pnlPrincipal.PerformLayout();
                ActualizarResumen();
                CargarDatos();
            };
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _productoService.OnProductosChanged -= _onProductosCambiados;
            base.OnFormClosed(e);
        }

        private void RefrescarTodo()
        {
            CargarDatos();
            ActualizarResumen();
        }

        private void ConfigurarUI()
        {
            AplicarTema();
            ConfigurarGrilla();
            ConfigurarBotones();
            pnlChips.Visible = false;
            AjustarLayoutFiltros();
            AjustarBotonesTop();
            pnlFiltros.SizeChanged += (s, e) => AjustarLayoutFiltros();
            pnlTop.SizeChanged     += (s, e) => AjustarBotonesTop();
            this.Shown             += (s, e) => { AjustarBotonesTop(); AjustarLayoutFiltros(); };

            var timer = new System.Windows.Forms.Timer { Interval = 350 };
            timer.Tick += (s, e) => { timer.Stop(); CargarDatos(); };
            txtBuscar.TextChanged += (s, e) => { timer.Stop(); timer.Start(); };
        }

        private void AjustarBotonesTop()
        {
            int right  = pnlTop.Width - pnlTop.Padding.Right;
            int btnY   = 20;
            int gap    = 10;

            // Orden derecha→izquierda: + Nuevo | Por Vencer | Bajo Stock | Stock | Gestionar
            btnNuevo.Location          = new Point(right - btnNuevo.Width, btnY);
            btnPorVencer.Location      = new Point(btnNuevo.Left - gap - btnPorVencer.Width, btnY + (btnNuevo.Height - btnPorVencer.Height) / 2);
            btnBajoStockCount.Location = new Point(btnPorVencer.Left - gap - btnBajoStockCount.Width, btnY + (btnNuevo.Height - btnBajoStockCount.Height) / 2);
            btnStock.Location          = new Point(btnBajoStockCount.Left - gap - btnStock.Width, btnY + (btnNuevo.Height - btnStock.Height) / 2);
            btnGestionar.Location      = new Point(btnStock.Left - gap - btnGestionar.Width, btnY);
        }

        private void AplicarTema()
        {
            // Backgrounds (no manejados por Dock)
            BackColor              = UiTheme.PageBackground;
            pnlPrincipal.BackColor = UiTheme.PageBackground;
            pnlTop.BackColor       = UiTheme.PageBackground;
            pnlFiltros.BackColor   = UiTheme.PageBackground;
            pnlGrid.BackColor      = UiTheme.PageBackground;

            // Anchor None para reposicionar manualmente desde AjustarBotonesTop
            btnNuevo.Anchor = AnchorStyles.None;
            btnBajoStockCount.Anchor = AnchorStyles.None;
            btnPorVencer.Anchor = AnchorStyles.None;
            btnStock.Anchor = AnchorStyles.None;
            btnGestionar.Anchor = AnchorStyles.None;
            // Colores definidos en Designer — no sobreescribir
        }

        private void AjustarLayoutFiltros()
        {
            pnlEstado.Location = new Point(
                pnlFiltros.Width - pnlEstado.Width - 32,
                pnlEstado.Location.Y);
        }

        private void ActualizarResumen()
        {
            try
            {
                var bajoStock = _productoService.BuscarProductos("", false, true, false).Count;
                var porVencer = _productoService.BuscarProductos("", false, false, true).Count;

                btnBajoStockCount.Text = $"Bajo Stock ({bajoStock})";
                btnPorVencer.Text = $"Por Vencer ({porVencer})";
                // Colores fijos definidos en Designer (no sobreescribir)
            }
            catch { }
        }

        private void ConfigurarGrilla()
        {
            dgvProductos.DataSource = null;
            dgvProductos.Columns.Clear();

            if (dgvProductos is Guna.UI2.WinForms.Guna2DataGridView gunaDgv)
                DataGridViewStyler.ApplyModernStyle(gunaDgv);

            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Producto", HeaderText = "PRODUCTO", DataPropertyName = "Name", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Codigo", HeaderText = "CÓDIGO", DataPropertyName = "Barcode", Width = 110 });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Marca", HeaderText = "MARCA", DataPropertyName = "BrandName", Width = 100 });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Categoria", HeaderText = "CATEGORÍA", DataPropertyName = "CategoryName", Width = 110 });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Formato", HeaderText = "FORMATO", DataPropertyName = "FormatName", Width = 100 });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Precio", HeaderText = "PRECIO VENTA", DataPropertyName = "SellPrice", Width = 90, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Costo", HeaderText = "COSTO", DataPropertyName = "CostPrice", Width = 90, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Stock", HeaderText = "STOCK", DataPropertyName = "StockQuantity", Width = 90, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter } });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Vencimiento", HeaderText = "VENCIMIENTO", DataPropertyName = "ExpiryDate", Width = 110 });
            dgvProductos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Estado", HeaderText = "ESTADO", DataPropertyName = "IsActive", Width = 110 });

            // Ícono de ajuste rápido por fila
            var btnAjuste = new DataGridViewButtonColumn
            {
                Name = "Ajustar",
                HeaderText = "",
                Text = "≡",
                UseColumnTextForButtonValue = true,
                Width = 44,
                FlatStyle = FlatStyle.Flat
            };
            btnAjuste.Visible = false; // Stock se ajusta desde el botÃ³n superior, no desde la grilla
            dgvProductos.Columns.Add(btnAjuste);

            dgvProductos.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                if (dgvProductos.Columns[e.ColumnIndex].Name == "Ajustar" && dgvProductos.Rows[e.RowIndex].DataBoundItem is Product p)
                    AbrirAjusteStock(_productoService.ObtenerPorId(p.ProductId));
            };

            dgvProductos.CellDoubleClick += (s, e) =>
            {
                if (_currentUser.RoleId == RolIds.StaffProfesional
                    || _currentUser.RoleId == RolIds.Recepcionista) return;
                if (e.RowIndex >= 0 && dgvProductos.Rows[e.RowIndex].DataBoundItem is Product p)
                    AbrirModalCarga(_productoService.ObtenerPorId(p.ProductId));
            };

            dgvProductos.CellFormatting += DgvProductos_CellFormatting;
        }

        private void AbrirAjusteStock(Product p)
        {
            using var modal = new frmAjusteStock(_productoService, _stockService, p);
            if (ModalHelper.ShowDimmed(this, modal) == DialogResult.OK) { CargarDatos(); ActualizarResumen(); }
        }

        private void ConfigurarBotones()
        {
            btnNuevo.Click += (s, e) => AbrirModalCarga(null);
            btnGestionar.Click += (s, e) => AbrirGestionAuxiliares();

            // Stock como botón antes de "Todos"
            btnStock.Click += (s, e) =>
            {
                if (dgvProductos.CurrentRow?.DataBoundItem is Product p)
                    AbrirAjusteStock(_productoService.ObtenerPorId(p.ProductId));
                else
                    MessageBox.Show("Seleccioná un producto de la lista para ajustar su stock.",
                        "Seleccionar producto", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            btnBajoStockCount.Click += (s, e) =>
            {
                _filtroBajoStock = !_filtroBajoStock;
                _filtroPorVencer = false;
                btnBajoStockCount.Checked = _filtroBajoStock;
                btnPorVencer.Checked = false;
                CargarDatos();
            };

            btnPorVencer.Click += (s, e) =>
            {
                _filtroPorVencer = !_filtroPorVencer;
                _filtroBajoStock = false;
                btnPorVencer.Checked = _filtroPorVencer;
                btnBajoStockCount.Checked = false;
                CargarDatos();
            };

            btnActivos.Click += (s, e) => { _filtroEstado = 1; CargarDatos(); };
            btnInactivos.Click += (s, e) => { _filtroEstado = -1; CargarDatos(); };
        }

        private void CargarDatos()
        {
            try
            {
                string busqueda = txtBuscar.Text.Trim();
                List<Product> lista;
                bool verInactivos = (_filtroEstado == -1);
                lista = _productoService.BuscarProductos(busqueda, verInactivos, _filtroBajoStock, _filtroPorVencer);
                if (_filtroEstado == 1) lista = lista.Where(p => p.IsActive).ToList();

                dgvProductos.DataSource = null;
                dgvProductos.DataSource = lista.OrderByDescending(p => p.ProductId).ToList();
                lblEstadoVacio.Visible = (lista.Count == 0);
                dgvProductos.ClearSelection();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void AbrirModalCarga(Product p)
        {
            using var modal = new frmCargaProducto(_productoService);
            if (p != null) modal.CargarDatos(p);
            modal.StartPosition = FormStartPosition.Manual;
            modal.Size = new Size(900, this.ClientSize.Height);
            modal.Location = new Point(
                this.PointToScreen(Point.Empty).X + (this.ClientSize.Width - modal.Width) / 2,
                this.PointToScreen(Point.Empty).Y);
            if (ModalHelper.ShowDimmed(this, modal) == DialogResult.OK) { CargarDatos(); ActualizarResumen(); }
        }

        private void AbrirGestionAuxiliares()
        {
            using var modal = new frmGestionProductosAuxiliares(_productoService);
            ModalHelper.ShowDimmed(this, modal);
            CargarDatos();
        }

        private void DgvProductos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvProductos.Rows[e.RowIndex].DataBoundItem is not Product p) return;

            var col = dgvProductos.Columns[e.ColumnIndex].Name;
            if (col == "Precio" || col == "Costo")
            {
                e.Value = $"$ {Convert.ToDecimal(e.Value):N0}";
                e.FormattingApplied = true;
            }
            else if (col == "Stock")
            {
                e.Value = $"{p.StockQuantity} / mín {p.MinStock}";
                e.CellStyle!.ForeColor = p.StockQuantity <= p.MinStock ? Color.FromArgb(235, 120, 0) : Color.FromArgb(34, 139, 34);
                e.FormattingApplied = true;
            }
            else if (col == "Vencimiento")
            {
                var cs = e.CellStyle!;
                if (p.ExpiryDate == null)
                {
                    e.Value = "---";
                    cs.ForeColor = UiTheme.TextInactive;
                }
                else
                {
                    int days = (p.ExpiryDate.Value.Date - DateTime.Today).Days;
                    e.Value = p.ExpiryDate.Value.ToString("yyyy-MM-dd");

                    if (days < 0)
                    {
                        cs.BackColor = Color.FromArgb(254, 242, 242);
                        cs.ForeColor = Color.FromArgb(185, 28, 28);
                        cs.Font      = new Font(dgvProductos.Font ?? DefaultFont, FontStyle.Bold);
                    }
                    else if (days <= 30)
                    {
                        cs.BackColor = Color.FromArgb(254, 242, 242);
                        cs.ForeColor = Color.FromArgb(185, 28, 28);
                    }
                    else if (days <= 90)
                    {
                        cs.BackColor = Color.FromArgb(255, 247, 237);
                        cs.ForeColor = Color.FromArgb(180, 83, 9);
                    }
                    else
                    {
                        cs.ForeColor = Color.FromArgb(21, 128, 61);
                    }
                }
                e.FormattingApplied = true;
            }
            else if (col == "Estado")
            {
                e.Value = p.IsActive ? "Activo" : "Inactivo";
                e.CellStyle!.ForeColor = p.IsActive ? UiTheme.StatusActiveFore : Color.FromArgb(183, 28, 28);
                e.CellStyle.Font = new Font(dgvProductos.Font ?? Control.DefaultFont, FontStyle.Bold);
                e.FormattingApplied = true;
            }
        }

        protected override Module GetCurrentModule() => Module.Inventario;

        protected override void ConfigureUIByPermissions()
        {
            base.ConfigureUIByPermissions();
            if (_currentUser.RoleId == RolIds.StaffProfesional
                || _currentUser.RoleId == RolIds.Recepcionista)
            {
                btnNuevo.Visible      = false;
                btnGestionar.Visible  = false;
                btnStock.Visible      = false;
                dgvProductos.Columns["Costo"].Visible = false;
            }
        }
    }
}
