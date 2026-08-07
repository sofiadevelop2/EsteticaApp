using CapaDeNegocio.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CapaPresentacionUI
{
    public partial class frmAbrirCaja : Form
    {
        private readonly CashRegisterService _cajaService;
        private readonly int _userId;

        public frmAbrirCaja(CashRegisterService cajaService, int userId)
        {
            InitializeComponent();
            ModalHelper.HideCloseBoxes(this);
            _cajaService = cajaService;
            _userId = userId;

            ConfigurarEventos();
        }

        private void ConfigurarEventos()
        {
            btnAbrir.Click += async (s, e) => await AbrirCajaAsync();
            btnCancelar.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            
            // Allow only numbers and separators
            txtMontoApertura.KeyPress += (s, e) => {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != ',')) e.Handled = true;
                if ((e.KeyChar == ',') && ((s as Control)?.Text?.IndexOf(',') > -1)) e.Handled = true;
            };
        }

        private async System.Threading.Tasks.Task AbrirCajaAsync()
        {
            try
            {
                if (!decimal.TryParse(txtMontoApertura.Text, out decimal montoInicial) || montoInicial < 0)
                {
                    MessageBox.Show("Por favor, ingrese un monto inicial válido.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                await _cajaService.OpenCashRegisterAsync(_userId, montoInicial, montoInicial, _userId);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                var inner = ex.InnerException?.InnerException?.Message ?? ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show($"Error al abrir la caja:\n{ex.Message}\n\n{inner}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}