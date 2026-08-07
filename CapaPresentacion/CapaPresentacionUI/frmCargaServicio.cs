using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CapaDeDatos.Repositories;
using CapaDeNegocio;
using CapaEntidad;
using Guna.UI2.WinForms;

namespace CapaPresentacionUI
{
    public partial class frmCargaServicio : Form
    {
        private readonly ServicioService _servicioService;
        private readonly ServiceProductRepository _serviceProductRepo;
        private Service? _editando = null;
        private List<Product> _productosUsoInterno = new();

        public frmCargaServicio(ServicioService servicioService, ServiceProductRepository serviceProductRepo)
        {
            InitializeComponent();
            ModalHelper.HideCloseBoxes(this);
            _servicioService = servicioService ?? throw new ArgumentNullException(nameof(servicioService));
            _serviceProductRepo = serviceProductRepo ?? throw new ArgumentNullException(nameof(serviceProductRepo));

            btnCancelar.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            btnEliminar.Visible = false;
            btnNuevaCategoria.Visible = false;
            txtCategoria.Size = new System.Drawing.Size(580, txtCategoria.Height);

            btnAgregarProducto.Click += (s, e) => AgregarFilaProducto(null, 0m);
            dgvProductos.CellContentClick += DgvProductos_CellContentClick;
        }

        private void frmCargaServicio_Load(object sender, EventArgs e)
        {
            CargarCategorias();
            ConfigurarGrillaProductos();
            this.BackColor = UiTheme.GhostWhite;

            if (_editando != null)
            {
                lblTitulo.Text = "Editar Servicio";
                btnGuardar.Text = "Guardar Cambios";
                txtNombre.Text = _editando.Name;
                txtCategoria.Text = _editando.CategoryName ?? "";
                numDuracion.Value = _editando.DurationMinutes;
                numPrecio.Value = _editando.Price;
                txtDescripcion.Text = _editando.Description ?? "";
                chkConsentimiento.Checked = _editando.RequiresConsent;
                chkEstado.Checked = _editando.IsActive;
                btnEliminar.Visible = true;

                // Precargar productos consumidos por este servicio
                var asociados = _serviceProductRepo.ObtenerPorServicio(_editando.ServiceId);
                foreach (var sp in asociados)
                    AgregarFilaProducto(sp.ProductId, sp.Quantity);
            }
            else
            {
                lblTitulo.Text = "Nuevo Servicio";
                btnGuardar.Text = "Crear Servicio";
            }
        }

        // ── Grilla de productos consumidos ───────────────────────────────────

        private void ConfigurarGrillaProductos()
        {
            _productosUsoInterno = _serviceProductRepo.ObtenerProductosUsoInterno();

            dgvProductos.AutoGenerateColumns = false;
            dgvProductos.Columns.Clear();

            var colProducto = new DataGridViewComboBoxColumn
            {
                Name = "Producto",
                HeaderText = "Producto",
                DataSource = _productosUsoInterno,
                DisplayMember = nameof(Product.Name),
                ValueMember = nameof(Product.ProductId),
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FlatStyle = FlatStyle.Flat
            };
            var colCantidad = new DataGridViewTextBoxColumn
            {
                Name = "Cantidad",
                HeaderText = "Cantidad",
                Width = 110,
                DefaultCellStyle = { Format = "F2", Alignment = DataGridViewContentAlignment.MiddleRight }
            };
            var colQuitar = new DataGridViewButtonColumn
            {
                Name = "Quitar",
                HeaderText = "",
                Text = "X",
                UseColumnTextForButtonValue = true,
                Width = 46,
                FlatStyle = FlatStyle.Flat
            };

            dgvProductos.Columns.Add(colProducto);
            dgvProductos.Columns.Add(colCantidad);
            dgvProductos.Columns.Add(colQuitar);
        }

        private void AgregarFilaProducto(int? productId, decimal cantidad)
        {
            if (_productosUsoInterno.Count == 0)
            {
                MessageBox.Show(
                    "No hay productos marcados como 'uso interno' activos.\n" +
                    "Marcá el producto como uso interno desde el módulo de Productos para poder asociarlo.",
                    "Sin productos disponibles", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int idx = dgvProductos.Rows.Add();
            var row = dgvProductos.Rows[idx];
            if (productId.HasValue && _productosUsoInterno.Any(p => p.ProductId == productId.Value))
                row.Cells["Producto"].Value = productId.Value;
            row.Cells["Cantidad"].Value = cantidad > 0 ? cantidad : 1m;
        }

        private void DgvProductos_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvProductos.Columns[e.ColumnIndex].Name != "Quitar") return;
            dgvProductos.Rows.RemoveAt(e.RowIndex);
        }

        /// <summary>
        /// Extrae las filas del grid como ServiceProduct. Valida cantidad > 0 y sin duplicados.
        /// Devuelve null si hay error (muestra el warn y retorna).
        /// </summary>
        private List<ServiceProduct>? LeerGridProductos()
        {
            // Forzar commit de la celda en edición: si el usuario tipeó un valor
            // (ej. cantidad = 0) y no salió de la celda antes de "Guardar",
            // sin esto la validación lee el valor VIEJO y deja pasar cosas mal.
            dgvProductos.EndEdit();

            var resultado = new List<ServiceProduct>();
            var vistos = new HashSet<int>();

            foreach (DataGridViewRow row in dgvProductos.Rows)
            {
                if (row.IsNewRow) continue;

                var cellProd = row.Cells["Producto"].Value;
                var cellCant = row.Cells["Cantidad"].Value;

                if (cellProd == null)
                {
                    MessageBox.Show("Elegí un producto en cada fila (o quitá las filas vacías).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }

                int productId = Convert.ToInt32(cellProd);
                if (!vistos.Add(productId))
                {
                    var nombre = _productosUsoInterno.FirstOrDefault(p => p.ProductId == productId)?.Name ?? $"ID {productId}";
                    MessageBox.Show($"El producto '{nombre}' está agregado dos veces. Consolidá la cantidad en una sola fila.",
                        "Producto duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }

                if (!decimal.TryParse(Convert.ToString(cellCant), out decimal qty) || qty <= 0)
                {
                    var nombre = _productosUsoInterno.FirstOrDefault(p => p.ProductId == productId)?.Name ?? $"ID {productId}";
                    MessageBox.Show($"La cantidad para '{nombre}' debe ser un número mayor a 0.",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }

                resultado.Add(new ServiceProduct { ProductId = productId, Quantity = qty });
            }
            return resultado;
        }

        // Called when editing an existing service
        public void CargarDatos(Service s)
        {
            _editando = s;
        }

        // ── Internals ────────────────────────────────────────────────────────

        private void CargarCategorias()
        {
            var cats = _servicioService.ListarCategorias();
            txtCategoria.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtCategoria.AutoCompleteSource = AutoCompleteSource.CustomSource;
            var source = new AutoCompleteStringCollection();
            source.AddRange(cats.Select(c => c.Name).ToArray());
            txtCategoria.AutoCompleteCustomSource = source;
        }

        // ── Handlers ─────────────────────────────────────────────────────────

        private void btnNuevaCategoria_Click(object sender, EventArgs e)
        {
            using var frm = new frmGestionCategoriaServicio(_servicioService);
            ModalHelper.ShowDimmed(this, frm);
            CargarCategorias();
        }

        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text)) { Warn("El nombre del servicio es obligatorio.", txtNombre); return; }
            if (System.Text.RegularExpressions.Regex.IsMatch(txtNombre.Text.Trim(), @"\d"))
            { Warn("El nombre del servicio no debe contener números.", txtNombre); return; }
            if (string.IsNullOrWhiteSpace(txtCategoria.Text)) { Warn("Ingrese una categoría.", txtCategoria); return; }
            if (numDuracion.Value <= 0) { Warn("La duración debe ser mayor a 0 minutos.", numDuracion); return; }
            if (numPrecio.Value <= 0) { Warn("El precio debe ser mayor a cero.", numPrecio); return; }

            // Validar la grilla de productos consumidos ANTES de guardar el servicio
            // (así si hay error no queda un servicio guardado sin sus asociaciones).
            var productosConsumidos = LeerGridProductos();
            if (productosConsumidos == null) return;

            try
            {
                string catName = txtCategoria.Text.Trim().ToUpper();
                var cat = _servicioService.ListarCategorias().FirstOrDefault(c => c.Name.ToUpper() == catName);
                if (cat == null)
                {
                    var nueva = new Category { Name = txtCategoria.Text.Trim(), IsForServices = true, IsActive = true };
                    _servicioService.GuardarCategoria(nueva);
                    cat = _servicioService.ListarCategorias().FirstOrDefault(c => c.Name.ToUpper() == catName);
                }
                if (cat == null) { Warn("No se pudo resolver la categoría.", txtCategoria); return; }

                var s = _editando ?? new Service();
                s.Name = txtNombre.Text.Trim();
                s.CategoryId = cat.CategoryId;
                s.DurationMinutes = (int)numDuracion.Value;
                s.Price = numPrecio.Value;
                s.Description = txtDescripcion.Text.Trim();
                s.RequiresConsent = chkConsentimiento.Checked;
                s.IsActive = chkEstado.Checked;

                _servicioService.GuardarServicio(s, SesionActual.Usuario.UserId, SesionActual.Usuario.Username);

                // Persistir la asociación producto-servicio recién ahora que sabemos el ServiceId
                // (necesario para "Nuevo Servicio" donde s.ServiceId == 0 antes de guardar).
                _serviceProductRepo.Guardar(s.ServiceId, productosConsumidos);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                var inner = ex.InnerException?.InnerException ?? ex.InnerException ?? ex;
                MessageBox.Show("Error al guardar: " + inner.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object? sender, EventArgs e)
        {
            if (_editando == null) return;

            string nombre = _editando.Name;

            var resp = MessageBox.Show(
                $"¿Qué desea hacer con el servicio '{nombre}'?\n\n" +
                "[Sí]       → Desactivar  (recomendado — conserva el historial de reservas)\n" +
                "[No]       → Eliminar permanentemente\n" +
                "[Cancelar] → Volver sin cambios",
                "Eliminar servicio",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (resp == DialogResult.Cancel) return;

            try
            {
                if (resp == DialogResult.Yes)
                {
                    _editando.IsActive = false;
                    _servicioService.GuardarServicio(_editando,
                        SesionActual.Usuario.UserId, SesionActual.Usuario.Username);
                }
                else
                {
                    var confirmar = MessageBox.Show(
                        $"Esta acción eliminará '{nombre}' de forma permanente y no se puede deshacer.\n\n¿Continuar?",
                        "Eliminación permanente",
                        MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);

                    if (confirmar != DialogResult.OK) return;

                    _servicioService.EliminarDefinitivo(_editando.ServiceId,
                        SesionActual.Usuario.UserId, SesionActual.Usuario.Username);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Operación bloqueada", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        // ── Helpers ──────────────────────────────────────────────────────────

        private static void Warn(string msg, System.Windows.Forms.Control focus)
        {
            MessageBox.Show(msg, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            focus.Focus();
        }
    }
}
