using CapaDeNegocio.Services;
using CapaEntidad;
using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace CapaPresentacionUI
{
    public partial class frmRegistrarPago : Form
    {
        private readonly SalePaymentService _paymentService;
        private readonly int _saleId;
        private readonly decimal _saldo;
        private readonly int _userId;
        private string _metodoPago = SalePaymentMethod.Efectivo;

        public frmRegistrarPago(SalePaymentService paymentService, int saleId, decimal saldo, int userId)
        {
            _paymentService = paymentService;
            _saleId         = saleId;
            _saldo          = saldo;
            _userId         = userId;
            InitializeComponent();
            ModalHelper.HideCloseBoxes(this);
            ConfigurarEventos();
            lblSaldo.Text = $"Saldo pendiente: {saldo:C0}";
            txtMonto.Text = saldo.ToString("F0");
        }

        private void ConfigurarEventos()
        {
            btnEfectivo.Click     += (s, e) => SeleccionarMetodo(SalePaymentMethod.Efectivo,      btnEfectivo);
            btnDebito.Click       += (s, e) => SeleccionarMetodo(SalePaymentMethod.TarjetaDebito, btnDebito);
            btnCredito.Click      += (s, e) => SeleccionarMetodo(SalePaymentMethod.TarjetaCredito, btnCredito);
            btnTransferencia.Click += (s, e) => SeleccionarMetodo(SalePaymentMethod.Transferencia, btnTransferencia);
            btnCancelar.Click     += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            btnRegistrar.Click    += BtnRegistrar_ClickAsync;
            btnCerrarX.Click      += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            txtMonto.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',')
                    e.Handled = true;
                if (e.KeyChar == ',' && ((Control)s!).Text.Contains(','))
                    e.Handled = true;
            };

            // Default selection
            SeleccionarMetodo(SalePaymentMethod.Efectivo, btnEfectivo);
        }

        private void SeleccionarMetodo(string metodo, Guna2Button btnActivo)
        {
            _metodoPago = metodo;
            var todos = new[] { btnEfectivo, btnDebito, btnCredito, btnTransferencia };
            foreach (var b in todos)
            {
                b.FillColor = Color.FromArgb(246, 247, 249);
                b.ForeColor = Color.FromArgb(75, 85, 99);
            }
            btnActivo.FillColor = Color.FromArgb(232, 237, 248);
            btnActivo.ForeColor = Color.FromArgb(138, 158, 183);
        }

        private async void BtnRegistrar_ClickAsync(object? sender, EventArgs e)
        {
            if (!decimal.TryParse(txtMonto.Text.Replace(',', '.'), System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out decimal monto) || monto <= 0)
            {
                MessageBox.Show("Ingresá un monto válido.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnRegistrar.Enabled = false;
            try
            {
                await _paymentService.RegistrarAbonoAsync(_saleId, monto, _metodoPago, _userId);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al registrar pago: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRegistrar.Enabled = true;
            }
        }
    }
}
