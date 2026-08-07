using CapaDeNegocio.Services;
using CapaEntidad.Entities;
using CapaEntidad.Enums;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

using PaymentMethodEnum = CapaEntidad.Enums.PaymentMethod;

namespace CapaPresentacionUI
{
    public partial class frmCierreCaja : Form
    {
        private readonly CashRegisterService _cajaService;
        private readonly int _sessionId;
        private readonly decimal _saldoSistema;
        private readonly decimal _saldoApertura;
        private readonly decimal _ingresosDelDia;
        private readonly int _userId;
        private Dictionary<string, decimal> _metodosDesglose = new();
        // Guard de re-entrada para evitar concurrencia de DbContext entre Load y Cerrar
        private bool _operacionEnCurso = false;

        public frmCierreCaja(CashRegisterService cajaService, int sessionId,
            decimal saldoSistema, decimal saldoApertura, decimal ingresosDelDia, int userId)
        {
            InitializeComponent();
            ModalHelper.HideCloseBoxes(this);
            _cajaService    = cajaService;
            _sessionId      = sessionId;
            _saldoSistema   = saldoSistema;
            _saldoApertura  = saldoApertura;
            _ingresosDelDia = ingresosDelDia;
            _userId         = userId;

            ConfigurarEventos();
            this.Load += FrmCierreCaja_Load;
        }

        private async void FrmCierreCaja_Load(object? sender, EventArgs e)
        {
            // Calcular desglose directamente desde los movimientos de la sesión
            // (la versión anterior dependía de un cast frágil sobre un objeto anónimo
            //  devuelto por GetCurrentSessionSummaryAsync y siempre quedaba vacío)
            if (_operacionEnCurso) return;
            _operacionEnCurso = true;
            try
            {
                var movs = (await _cajaService.GetMovementsBySessionAsync(_sessionId))
                    .Where(m => !m.IsCancelled)
                    .ToList();

                // EFECTIVO = apertura + ingresos efectivo − egresos efectivo
                decimal efectivoIn = movs
                    .Where(m => m.Type == MovementType.Apertura
                             || (m.Type == MovementType.Ingreso && m.PaymentMethod == PaymentMethodEnum.Efectivo))
                    .Sum(m => m.Amount);

                decimal efectivoOut = movs
                    .Where(m => m.Type == MovementType.Egreso && m.PaymentMethod == PaymentMethodEnum.Efectivo)
                    .Sum(m => m.Amount);

                _metodosDesglose["EFECTIVO"] = efectivoIn - efectivoOut;

                // Otros métodos de pago para el desglose visual
                var otros = movs
                    .Where(m => m.Type == MovementType.Ingreso && m.PaymentMethod != PaymentMethodEnum.Efectivo)
                    .GroupBy(m => m.PaymentMethod.ToString().ToUpperInvariant())
                    .ToDictionary(g => g.Key, g => g.Sum(m => m.Amount));

                foreach (var kv in otros)
                    _metodosDesglose[kv.Key] = kv.Value;
            }
            catch { /* Silent fallback si falla la carga de movimientos */ }
            finally { _operacionEnCurso = false; }

            ActualizarDesglose();
            txtMontoReal.Focus();
        }

        private void ActualizarDesglose()
        {
            // Calcular altura dinámica: encabezado + 3 filas fijas + N métodos de pago
            int metodoCount = _metodosDesglose.Count;
            int altura = 110 + (metodoCount * 28);

            pnlResumen.Controls.Clear();
            pnlResumen.Size = new Size(460, altura);

            int y = 0;
            AgregarFilaDesglose(pnlResumen, "Saldo apertura",   _saldoApertura.ToString("C0"),   Color.FromArgb(90, 99, 117), y);
            y += 32;
            AgregarFilaDesglose(pnlResumen, "Ingresos del día", $"+{_ingresosDelDia:C0}",         Color.FromArgb(21, 128, 61),  y);
            y += 36;

            // Mostrar desglose de métodos de pago si los hay
            if (_metodosDesglose.Any())
            {
                AgregarFilaDesglose(pnlResumen, "──── Métodos ────", "", Color.FromArgb(150, 158, 170), y, bold: false, isHeader: true);
                y += 28;

                foreach (var (metodo, monto) in _metodosDesglose.OrderByDescending(x => x.Value))
                {
                    AgregarFilaDesglose(pnlResumen, $"  {metodo}", monto.ToString("C0"), Color.FromArgb(75, 85, 99), y);
                    y += 28;
                }
                y += 4;
            }

            AgregarFilaDesglose(pnlResumen, "Saldo sistema",    _saldoSistema.ToString("C0"),     Color.FromArgb(38, 49, 63),   y, bold: true);

            // Mostrar solo el EFECTIVO en el card esperado, no todo el sistema
            decimal efectivoEnCaja = _metodosDesglose.ContainsKey("EFECTIVO") ? _metodosDesglose["EFECTIVO"] : 0m;
            decimal otrosMétodos = _saldoSistema - efectivoEnCaja;

            // lblValEsperado muestra solo el efectivo que debe haber físicamente en la caja
            lblCapEsperado.Text = "EN CAJA (Efectivo)";
            lblValEsperado.Text = efectivoEnCaja.ToString("C0");

            // Agregar nota sobre otros métodos si los hay
            if (otrosMétodos > 0.01m)
            {
                string nota = $"(+{otrosMétodos:C0} en banco/transferencias)";
                var lblNota = new Label
                {
                    Text = nota,
                    Font = new Font(UiTheme.FontFamily, 8F),
                    ForeColor = Color.FromArgb(120, 120, 120),
                    AutoSize = true,
                    Location = new Point(0, y + 40)
                };
                pnlResumen.Controls.Add(lblNota);
            }
        }

        private static void AgregarFilaDesglose(Panel parent, string titulo, string valor, Color colorValor, int y, bool bold = false, bool isHeader = false)
        {
            var lblT = new Label
            {
                Text      = titulo,
                Font      = isHeader ? new Font(UiTheme.FontFamily, 8F, FontStyle.Regular)
                          : bold ? new Font(UiTheme.FontFamily, 10F, FontStyle.Bold)
                          : new Font(UiTheme.FontFamily, 9.5F),
                ForeColor = colorValor,
                Location  = new Point(0, y + 6),
                AutoSize  = true
            };
            var lblV = new Label
            {
                Text      = valor,
                Font      = bold ? new Font(UiTheme.FontFamily, 11F, FontStyle.Bold) : new Font(UiTheme.FontFamily, 10F),
                ForeColor = colorValor,
                Location  = new Point(280, y + 6),
                Size      = new Size(168, 24),
                TextAlign = ContentAlignment.MiddleRight
            };
            parent.Controls.Add(lblT);
            if (!string.IsNullOrEmpty(valor)) parent.Controls.Add(lblV);
        }

        private void ConfigurarEventos()
        {
            txtMontoReal.TextChanged += (s, e) => CalcularDiferencia();
            btnCerrarCaja.Click      += async (s, e) => await CerrarCajaAsync();
            btnCancelar.Click        += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            btnCerrarX.Click         += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            txtMontoReal.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',')
                    e.Handled = true;
                if (e.KeyChar == ',' && ((Control)s!).Text.Contains(','))
                    e.Handled = true;
            };
        }

        private void CalcularDiferencia()
        {
            if (decimal.TryParse(txtMontoReal.Text, out decimal real))
            {
                // Comparar solo contra EFECTIVO, no contra todo el sistema
                decimal efectivoEsperado = _metodosDesglose.ContainsKey("EFECTIVO") ? _metodosDesglose["EFECTIVO"] : 0m;
                decimal diff = real - efectivoEsperado;
                lblValDiferencia.Text = Math.Abs(diff) < 0.01m
                    ? "✓ Cuadra"
                    : (diff >= 0 ? $"+ {diff:C0}" : $"- {Math.Abs(diff):C0}");

                bool cuadra = Math.Abs(diff) < 0.5m;
                cardDiferencia.FillColor    = cuadra ? Color.FromArgb(240, 253, 244) : Color.FromArgb(254, 242, 242);
                lblValDiferencia.ForeColor  = cuadra ? Color.FromArgb(21, 128, 61)   : Color.FromArgb(220, 38, 38);
                lblCapDiferencia.ForeColor  = cuadra ? Color.FromArgb(21, 128, 61)   : Color.FromArgb(185, 28, 28);
            }
            else
            {
                lblValDiferencia.Text      = "$ --";
                cardDiferencia.FillColor   = Color.FromArgb(248, 250, 252);
                lblValDiferencia.ForeColor = Color.Gray;
                lblCapDiferencia.ForeColor = Color.FromArgb(90, 99, 117);
            }
        }

        private async System.Threading.Tasks.Task CerrarCajaAsync()
        {
            if (_operacionEnCurso) return;
            if (!decimal.TryParse(txtMontoReal.Text, out decimal real) || real < 0)
            {
                MessageBox.Show("Ingresá un monto real válido.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _operacionEnCurso = true;
            btnCerrarCaja.Enabled = false;
            try
            {
                await _cajaService.CloseCashRegisterAsync(_sessionId, real, _userId, "Cierre de caja");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cerrar la caja: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _operacionEnCurso = false;
                btnCerrarCaja.Enabled = true;
            }
        }
    }
}
