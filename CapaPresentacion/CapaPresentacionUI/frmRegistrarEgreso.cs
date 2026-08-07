using CapaDeNegocio;
using CapaDeNegocio.Services;
using CapaEntidad;
using CapaEntidad.Entities;
using CapaEntidad.Enums;
using System;
using System.Drawing;
using System.Windows.Forms;

// Alias para evitar ambigüedad
using PaymentMethodEnum = CapaEntidad.Enums.PaymentMethod;

namespace CapaPresentacionUI
{
    public partial class frmRegistrarEgreso : Form
    {
        private readonly CashRegisterService _cajaService;
        private readonly int _usuarioId;
        private readonly int _sessionId;

        public frmRegistrarEgreso(CashRegisterService cajaService, int usuarioId, int sessionId)
        {
            InitializeComponent();
            ModalHelper.HideCloseBoxes(this);
            _cajaService = cajaService;
            _usuarioId = usuarioId;
            _sessionId = sessionId;

            ConfigurarControlesIniciales();

            // VINCULACIÓN MANUAL
            this.Load += frmRegistrarEgreso_Load;
            this.btnGuardar.Click += btnGuardar_Click;
            this.btnCancelar.Click += btnCancelar_Click;
            this.txtMonto.TextChanged += txtMonto_TextChanged;
            this.txtMonto.KeyPress += txtMonto_KeyPress;
            this.txtDetalle.TextChanged += txtDetalle_TextChanged;
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtMonto.Text, out decimal monto) || monto <= 0)
            {
                MessageBox.Show("Ingrese un monto válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDetalle.Text))
            {
                MessageBox.Show("Ingrese un detalle.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var metodo = cmbMetodoPago.SelectedItem?.ToString() switch
                {
                    "Transferencia"   => PaymentMethodEnum.Transferencia,
                    "Tarjeta Débito"  => PaymentMethodEnum.TarjetaDebito,
                    "Tarjeta Crédito" => PaymentMethodEnum.TarjetaCredito,
                    _                 => PaymentMethodEnum.Efectivo
                };

                await _cajaService.RegisterExpenseAsync(_usuarioId, monto, txtDetalle.Text.Trim(), CashReferenceType.Egreso, metodo);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar egreso: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void frmRegistrarEgreso_Load(object sender, EventArgs e)
        {
            txtMonto.Focus();
            txtMonto.SelectAll();
        }

        private void ConfigurarControlesIniciales()
        {
            txtDetalle.Text = string.Empty;
            txtMonto.Text = "0,00";
            // Limpiar combo si no quieres valores por defecto del diseñador
            // cmbMetodoPago.SelectedIndex = 0;
            btnGuardar.Enabled = false;
        }

        private void txtMonto_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtMonto.Text, out decimal monto) && monto > 0)
            {
                btnGuardar.Enabled = !string.IsNullOrWhiteSpace(txtDetalle.Text);
                txtMonto.ForeColor = Color.Black;
            }
            else
            {
                btnGuardar.Enabled = false;
                txtMonto.ForeColor = Color.Red;
            }
        }

        private void txtDetalle_TextChanged(object sender, EventArgs e)
        {
            btnGuardar.Enabled = decimal.TryParse(txtMonto.Text, out decimal m) && m > 0
                               && !string.IsNullOrWhiteSpace(txtDetalle.Text);
        }

        private void txtMonto_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '.')
            {
                e.Handled = true;
                return;
            }

            var separador = System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
            if ((e.KeyChar == ',' || e.KeyChar == '.') && txtMonto.Text.Contains(separador))
            {
                e.Handled = true;
            }

            if (e.KeyChar == '.' && separador == ",")
            {
                e.KeyChar = ',';
            }
        }
        private void txtMonto_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && btnGuardar.Enabled)
            {
                btnGuardar.PerformClick();
                e.SuppressKeyPress = true;
            }
        }

    }
}