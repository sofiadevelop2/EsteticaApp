using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CapaDeNegocio;
using CapaEntidad;

namespace CapaPresentacionUI
{
    public partial class frmCargaProducto : Form
    {
        private readonly ProductoService _productoService;
        private Product _productoSeleccionado = null;

        public frmCargaProducto(ProductoService productoService)
        {
            InitializeComponent();
            _productoService = productoService ?? throw new ArgumentNullException(nameof(productoService));
        }

        private void frmCargaProducto_Load(object sender, EventArgs e)
        {
            btnCerrar.Visible = false;
            btnNuevaMarca.Visible = false;
            btnNuevaCategoria.Visible = false;
            btnNuevoFormato.Visible = false;
            CompactLayout();
            // Recolocar al resize — pnlContainer puede recibir su size real DESPUÉS del Load.
            pnlContainer.SizeChanged += (_, _) => CompactLayout();
            CargarCombos();
            
            if (_productoSeleccionado != null)
            {
                lblTitulo.Text = "Editar producto";
                btnGuardar.Text = "Guardar cambios";
                
                txtNombre.Text = _productoSeleccionado.Name;
                txtCodigoBarras.Text = _productoSeleccionado.Barcode;
                txtMarca.Text = _productoSeleccionado.BrandName;
                txtCategoria.Text = _productoSeleccionado.CategoryName;
                txtFormato.Text = _productoSeleccionado.FormatName;
                numPrecioVenta.Value = _productoSeleccionado.SellPrice;
                numCosto.Value = _productoSeleccionado.CostPrice;
                numStockActual.Value = (decimal)_productoSeleccionado.StockQuantity;
                numStockMinimo.Value = (decimal)_productoSeleccionado.MinStock;
                
                if (_productoSeleccionado.ExpiryDate.HasValue)
                {
                    dtpVencimiento.Value = _productoSeleccionado.ExpiryDate.Value;
                    dtpVencimiento.Checked = true;
                }
                else dtpVencimiento.Checked = false;
                
                chkVentaPublico.Checked = _productoSeleccionado.IsForSale;
                chkInsumo.Checked = _productoSeleccionado.IsForInternalUse;
                chkEstado.Checked = _productoSeleccionado.IsActive;
                btnEliminar.Visible = true;
            }
            else
            {
                lblTitulo.Text = "Nuevo producto";
                btnGuardar.Text = "Crear producto";
                chkEstado.Checked = true;
                btnEliminar.Visible = false;
                dtpVencimiento.Checked = false;
            }
        }

        public void CargarDatos(Product p)
        {
            _productoSeleccionado = p;
        }

        private void CargarCombos()
        {
            try
            {
                var categorias = _productoService.ListarCategorias().Where(c => !c.IsForServices).ToList();
                txtCategoria.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                txtCategoria.AutoCompleteSource = AutoCompleteSource.CustomSource;
                var sourceC = new AutoCompleteStringCollection();
                sourceC.AddRange(categorias.Select(c => c.Name).ToArray());
                txtCategoria.AutoCompleteCustomSource = sourceC;

                // Autocomplete for Brands
                var marcas = _productoService.ListarMarcas();
                txtMarca.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                txtMarca.AutoCompleteSource = AutoCompleteSource.CustomSource;
                var sourceM = new AutoCompleteStringCollection();
                sourceM.AddRange(marcas.Select(m => m.Name).ToArray());
                txtMarca.AutoCompleteCustomSource = sourceM;

                // Autocomplete for Formats
                var formatos = _productoService.ListarFormatos();
                txtFormato.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                txtFormato.AutoCompleteSource = AutoCompleteSource.CustomSource;
                var sourceF = new AutoCompleteStringCollection();
                sourceF.AddRange(formatos.Select(f => f.Name).ToArray());
                txtFormato.AutoCompleteCustomSource = sourceF;
            }
            catch { }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text)) { Warn("El nombre es obligatorio.", txtNombre); return; }
            if (System.Text.RegularExpressions.Regex.IsMatch(txtNombre.Text.Trim(), @"^\d"))
            { Warn("El nombre del producto no puede comenzar con números.", txtNombre); return; }
            if (string.IsNullOrWhiteSpace(txtCategoria.Text)) { Warn("Ingrese una categoría.", txtCategoria); return; }
            if (string.IsNullOrWhiteSpace(txtCodigoBarras.Text)) { Warn("El código de barras es obligatorio.", txtCodigoBarras); return; }

            try
            {
                // Resolve BrandId — debe existir, no crear automáticamente
                string brandName = txtMarca.Text.Trim().ToUpper();
                Brand brand = null;
                if (!string.IsNullOrWhiteSpace(brandName))
                {
                    brand = _productoService.ListarMarcas().FirstOrDefault(m => m.Name.ToUpper() == brandName);
                    if (brand == null) { Warn($"La marca \"{txtMarca.Text.Trim()}\" no existe. Cree la marca desde 'Gestionar' antes de guardar.", txtMarca); return; }
                }

                // Resolve CategoryId — debe existir
                string catName = txtCategoria.Text.Trim().ToUpper();
                var cat = _productoService.ListarCategorias().FirstOrDefault(c => c.Name.ToUpper() == catName && !c.IsForServices);
                if (cat == null) { Warn($"La categoría \"{txtCategoria.Text.Trim()}\" no existe. Cree la categoría desde 'Gestionar' antes de guardar.", txtCategoria); return; }

                // Resolve FormatId — debe existir
                string formatName = txtFormato.Text.Trim().ToUpper();
                Format format = null;
                if (!string.IsNullOrWhiteSpace(formatName))
                {
                    format = _productoService.ListarFormatos().FirstOrDefault(f => f.Name.ToUpper() == formatName);
                    if (format == null) { Warn($"El formato \"{txtFormato.Text.Trim()}\" no existe. Cree el formato desde 'Gestionar' antes de guardar.", txtFormato); return; }
                }

                var p = _productoSeleccionado ?? new Product();
                p.Name = txtNombre.Text.Trim();
                p.Barcode = txtCodigoBarras.Text.Trim();
                p.BrandId = brand?.BrandId ?? 1;
                p.FormatId = format?.FormatId ?? 1;
                p.CategoryId = cat.CategoryId;
                p.SellPrice = numPrecioVenta.Value;
                p.CostPrice = numCosto.Value;
                p.StockQuantity = (int)numStockActual.Value;
                p.MinStock = (int)numStockMinimo.Value;
                p.ExpiryDate = dtpVencimiento.Checked ? dtpVencimiento.Value : (DateTime?)null;
                p.IsForSale = chkVentaPublico.Checked;
                p.IsForInternalUse = chkInsumo.Checked;
                p.IsActive = chkEstado.Checked;

                _productoService.GuardarProducto(p, SesionActual.Usuario.UserId, SesionActual.Usuario.Username);
                
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException?.InnerException?.Message ?? ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show($"Error al guardar: {msg}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_productoSeleccionado == null) return;

            string nombre = _productoSeleccionado.Name;

            var resp = MessageBox.Show(
                $"¿Qué desea hacer con el producto '{nombre}'?\n\n" +
                "[Sí]       → Desactivar  (recomendado — conserva el historial de ventas)\n" +
                "[No]       → Eliminar permanentemente\n" +
                "[Cancelar] → Volver sin cambios",
                "Eliminar producto",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (resp == DialogResult.Cancel) return;

            try
            {
                if (resp == DialogResult.Yes)
                {
                    _productoSeleccionado.IsActive = false;
                    _productoService.GuardarProducto(_productoSeleccionado,
                        SesionActual.Usuario.UserId, SesionActual.Usuario.Username);
                    MessageBox.Show(
                        $"'{nombre}' fue desactivado.\nPuede reactivarlo desde la lista cuando sea necesario.",
                        "Producto desactivado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var confirmar = MessageBox.Show(
                        $"¿Confirma la eliminación PERMANENTE de '{nombre}'?\n\nEsta acción no se puede deshacer.",
                        "Confirmar eliminación definitiva",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (confirmar != DialogResult.Yes) return;

                    _productoService.EliminarDefinitivo(_productoSeleccionado.ProductId,
                        SesionActual.Usuario.UserId, SesionActual.Usuario.Username);
                    MessageBox.Show($"'{nombre}' fue eliminado permanentemente.",
                        "Eliminado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Operación bloqueada", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        
        private void CompactLayout()
        {
            pnlContainer.AutoScroll = false;

            // Adaptativo: usa el ancho/alto reales del pnlContainer
            int W = pnlContainer.ClientSize.Width;
            int H = pnlContainer.ClientSize.Height;

            const int padX = 40;
            const int gapX = 40;
            const int btnW = 38;
            const int lH   = 22;
            const int iH   = 48;
            // Offset X del label respecto al x del toggle. El toggle mide 45px; con +45 (0 de aire) o
            // incluso +55 (10px) el pill del Guna2ToggleSwitch seguia pisando el 1er glifo del label
            // ("Venta"->"enta", "Uso"->"so"). +63 = 18px de clearance, ya con aire real.
            const int lblGap = 63;

            int colW  = (W - 2 * padX - gapX) / 2;
            int x1    = padX;
            int x2    = padX + colW + gapX;
            int fullW = W - 2 * padX;

            const int rows = 7;
            const int padY = 24;
            int totalRowH = rows * (lH + iH);
            int rowGap = Math.Max(18, (H - 2 * padY - totalRowH) / Math.Max(1, rows - 1));

            int y = padY;

            // Row 1: Nombre (full width)
            lblNombre.Location = new Point(x1, y);
            txtNombre.Location = new Point(x1, y + lH);
            txtNombre.Size     = new Size(fullW, iH);

            y += lH + iH + rowGap;

            // Row 2: Marca | Categoría
            lblMarca.Location      = new Point(x1, y);
            txtMarca.Location      = new Point(x1, y + lH);
            txtMarca.Size          = new Size(colW, iH);

            lblCategoria.Location      = new Point(x2, y);
            txtCategoria.Location      = new Point(x2, y + lH);
            txtCategoria.Size          = new Size(colW, iH);

            y += lH + iH + rowGap;

            // Row 3: Formato | Código de barras
            lblFormato.Location      = new Point(x1, y);
            txtFormato.Location      = new Point(x1, y + lH);
            txtFormato.Size          = new Size(colW, iH);

            lblCodigo.Location       = new Point(x2, y);
            txtCodigoBarras.Location = new Point(x2, y + lH);
            txtCodigoBarras.Size     = new Size(colW, iH);

            y += lH + iH + rowGap;

            // Row 4: Precio | Costo
            lblPrecioVenta.Text     = "Precio ($)";
            lblPrecioVenta.Location = new Point(x1, y);
            numPrecioVenta.Location = new Point(x1, y + lH);
            numPrecioVenta.Size     = new Size(colW, iH);

            lblCosto.Text     = "Costo ($)";
            lblCosto.Location = new Point(x2, y);
            numCosto.Location = new Point(x2, y + lH);
            numCosto.Size     = new Size(colW, iH);

            y += lH + iH + rowGap;

            // Row 5: Stock actual | Stock mínimo
            lblStockActual.Text     = "Stock actual";
            lblStockActual.Location = new Point(x1, y);
            numStockActual.Location = new Point(x1, y + lH);
            numStockActual.Size     = new Size(colW, iH);

            lblStockMin.Text     = "Stock mín.";
            lblStockMin.Location = new Point(x2, y);
            numStockMinimo.Location = new Point(x2, y + lH);
            numStockMinimo.Size     = new Size(colW, iH);

            y += lH + iH + rowGap;

            // Row 6: Vencimiento (con check ya incluido en DateTimePicker)
            lblVencimiento.Location = new Point(x1, y);
            dtpVencimiento.Location = new Point(x1, y + lH);
            dtpVencimiento.Size     = new Size(colW, 28);
            lblVencimientoHint.Visible = false;

            // Row 6 col 2: Toggle Estado activo
            chkEstado.Location = new Point(x2, y + lH + 5);
            lblEstado.Location = new Point(x2 + 45, y + lH + 7);

            // Row 6 termina con dtpVencimiento (28px) + toggles (20px) — más bajos que iH=48.
            // Compensamos con un gap extra explícito para separar los toggles de Row 7.
            y += lH + 28 + 36;

            // Row 7: Toggles Venta público | Insumo
            chkVentaPublico.Location = new Point(x1, y + 5);
            lblVentaPublico.Location = new Point(x1 + lblGap, y + 7);
            chkInsumo.Location       = new Point(x2, y + 5);
            lblInsumo.Location       = new Point(x2 + lblGap, y + 7);

            lblEstadoHint.Visible = false;
        }

        private void AbrirGestionAux(string tipo)
        {
            using var frm = new frmGestionProductosAuxiliares(_productoService);
            frm.SetTipoInicial(tipo);
            ModalHelper.ShowDimmed(this, frm);
            CargarCombos();
        }

        private void btnNuevaMarca_Click(object sender, EventArgs e)     => AbrirGestionAux("Marca");
        private void btnNuevaCategoria_Click(object sender, EventArgs e) => AbrirGestionAux("Categoría");
        private void btnNuevoFormato_Click(object sender, EventArgs e)   => AbrirGestionAux("Formato");

        private void Warn(string msg, Control c)
        {
            MessageBox.Show(msg, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            c.Focus();
        }
    }
}


