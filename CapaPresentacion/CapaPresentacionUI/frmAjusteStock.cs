using System;
using System.Drawing;
using System.Windows.Forms;
using CapaDeNegocio;
using CapaDeNegocio.Services;
using CapaEntidad;

namespace CapaPresentacionUI
{
    public partial class frmAjusteStock : Form
    {
        private readonly ProductoService _productoService;
        private readonly StockMovementService _stockService;
        private Product _producto;
        private int _stockBase;

        public frmAjusteStock(ProductoService productoService, StockMovementService stockService, Product p)
        {
            InitializeComponent();
            ModalHelper.HideCloseBoxes(this);
            _productoService = productoService ?? throw new ArgumentNullException(nameof(productoService));
            _stockService = stockService ?? throw new ArgumentNullException(nameof(stockService));
            _producto = p ?? throw new ArgumentNullException(nameof(p));

            _stockBase = p.StockQuantity;
            ConfigurarForm();
        }

        private void ConfigurarForm()
        {
            lblProducto.Text = $"{_producto.Name} ({_producto.FormatName})";
            lblStockActual.Text = _stockBase.ToString();
            lblNuevoStock.Text = _stockBase.ToString();
            numAjuste.Value = 0;

            numAjuste.ValueChanged += (s, e) => {
                int nuevo = _stockBase + (int)numAjuste.Value;
                lblNuevoStock.Text = nuevo.ToString();
                lblNuevoStock.ForeColor = nuevo < 0 ? Color.Red : Color.FromArgb(244, 153, 177);
            };

            btnCancelar.Click += (s, e) => this.Close();
            btnConfirmar.Click += (s, e) => GuardarAjuste();
        }

        private void GuardarAjuste()
        {
            int ajuste = (int)numAjuste.Value;
            if (ajuste == 0) { this.Close(); return; }

            try
            {
                int nuevoStock = _stockBase + ajuste;
                if (nuevoStock < 0) {
                    MessageBox.Show("El stock no puede ser negativo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Actualizar producto
                _producto.StockQuantity = nuevoStock;
                _productoService.GuardarProducto(_producto, SesionActual.Usuario.UserId, SesionActual.Usuario.Username);

                MessageBox.Show("Stock ajustado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al ajustar stock: {ex.Message}");
            }
        }
    }
}
