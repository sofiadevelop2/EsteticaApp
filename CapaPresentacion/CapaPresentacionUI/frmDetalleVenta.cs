using CapaEntidad;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CapaPresentacionUI
{
    public partial class frmDetalleVenta : Form
    {
        private readonly Sale _venta;
        private readonly string _profesional;

        public frmDetalleVenta(Sale venta, string profesional = "-")
        {
            _venta = venta;
            _profesional = string.IsNullOrWhiteSpace(profesional) ? "-" : profesional;
            InitializeComponent();
            ModalHelper.HideCloseBoxes(this);
            CargarDatos();
        }

        private void CargarDatos()
        {
            string numero = _venta.NumeroVenta ?? $"Ref-{_venta.SaleId}";
            string fecha = (_venta.SaleDate ?? DateTime.MinValue).ToString("yyyy-MM-dd HH:mm");
            string cliente = _venta.Client != null
                ? $"{_venta.Client.FirstName} {_venta.Client.LastName}"
                : "Consumidor Final";
            string metodo = _venta.Payments != null && _venta.Payments.Any()
                ? string.Join(" + ", _venta.Payments.Select(p => $"{p.PaymentMethod} ${p.Amount:N0}"))
                : (_venta.PaymentMethod ?? "-");

            lblTitulo.Text = $"Venta #{numero}";
            lblFechaCliente.Text = $"Fecha y hora:  {fecha}        Cliente:  {cliente}";
            lblMetodo.Text = $"Metodo de pago:  {metodo}";
            lblProfesional.Text = $"Profesional:  {_profesional}";

            pnlItems.Controls.Clear();
            int y = 0;
            int width = pnlItems.Width;

            AddSectionTitle("Detalle", ref y);
            AddHeaderRow(ref y, width);

            decimal subtotal = 0m;
            if (_venta.SaleDetails != null)
            {
                foreach (var det in _venta.SaleDetails)
                {
                    decimal sub = det.SubTotal > 0 ? det.SubTotal : det.UnitPrice * det.Quantity;
                    subtotal += sub;
                    AddItemRow(det.ItemName, det.Quantity, det.UnitPrice, sub, ref y, width);
                }
            }

            decimal descuento = Math.Max(0, subtotal - _venta.TotalAmount);
            AddSeparator(ref y, width);
            AddSummaryRow("Subtotal", subtotal, ref y, width, false);
            if (descuento > 0)
                AddSummaryRow("Descuento", -descuento, ref y, width, false);
            AddSummaryRow("Total", _venta.TotalAmount, ref y, width, true);

            y += 10;
            AddSectionTitle("Pie", ref y);
            decimal cobrado = _venta.AmountPaid ?? 0m;
            decimal saldo = Math.Max(0, _venta.TotalAmount - cobrado);
            string estado = saldo <= 0.05m ? "Pagada" : "Pendiente";

            AddTextRow("Total cobrado", cobrado.ToString("C0"), ref y, width);
            AddTextRow("Saldo pendiente", saldo.ToString("C0"), ref y, width);
            AddTextRow("Metodo de pago", metodo, ref y, width);
            AddTextRow("Estado", estado, ref y, width);

            pnlItems.Height = y + 10;

            int newHeight = pnlItemsOuter.Top + Math.Min(Math.Max(pnlItems.Height + 24, 340), 460) + 88;
            ClientSize = new Size(Math.Max(ClientSize.Width, 640), Math.Max(newHeight, 560));
            pnlItemsOuter.Size = new Size(ClientSize.Width - 56, ClientSize.Height - pnlItemsOuter.Top - 88);
            pnlItems.Size = new Size(pnlItemsOuter.ClientSize.Width - 24, Math.Max(pnlItems.Height, pnlItemsOuter.ClientSize.Height - 24));
            btnCerrar.Location = new Point(ClientSize.Width - btnCerrar.Width - 28, ClientSize.Height - btnCerrar.Height - 24);

            btnCerrar.Click += (s, e) => Close();
            btnCerrarX.Click += (s, e) => Close();
        }

        private void AddSectionTitle(string text, ref int y)
        {
            pnlItems.Controls.Add(new Label
            {
                Text = text,
                Font = new Font(UiTheme.FontFamily, 10F, FontStyle.Bold),
                ForeColor = UiTheme.TextPrimary,
                Location = new Point(0, y),
                AutoSize = true
            });
            y += 28;
        }

        private void AddHeaderRow(ref int y, int width)
        {
            pnlItems.Controls.Add(MakeHeader("Item", new Point(0, y), new Size(width - 285, 20), ContentAlignment.MiddleLeft));
            pnlItems.Controls.Add(MakeHeader("Cant.", new Point(width - 280, y), new Size(50, 20), ContentAlignment.MiddleRight));
            pnlItems.Controls.Add(MakeHeader("Unitario", new Point(width - 220, y), new Size(90, 20), ContentAlignment.MiddleRight));
            pnlItems.Controls.Add(MakeHeader("Subtotal", new Point(width - 120, y), new Size(120, 20), ContentAlignment.MiddleRight));
            y += 24;
        }

        private static Label MakeHeader(string text, Point location, Size size, ContentAlignment align)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = UiTheme.TextSecondary,
                Location = location,
                Size = size,
                TextAlign = align
            };
        }

        private void AddItemRow(string item, int cantidad, decimal unitario, decimal subtotal, ref int y, int width)
        {
            pnlItems.Controls.Add(new Label { Text = item, Font = new Font("Segoe UI", 9.5F), ForeColor = Color.FromArgb(55, 65, 81), Location = new Point(0, y), Size = new Size(width - 285, 24), AutoEllipsis = true });
            pnlItems.Controls.Add(new Label { Text = cantidad.ToString(), Font = new Font("Segoe UI", 9.5F), ForeColor = Color.FromArgb(55, 65, 81), Location = new Point(width - 280, y), Size = new Size(50, 24), TextAlign = ContentAlignment.MiddleRight });
            pnlItems.Controls.Add(new Label { Text = unitario.ToString("C0"), Font = new Font("Segoe UI", 9.5F), ForeColor = Color.FromArgb(55, 65, 81), Location = new Point(width - 220, y), Size = new Size(90, 24), TextAlign = ContentAlignment.MiddleRight });
            pnlItems.Controls.Add(new Label { Text = subtotal.ToString("C0"), Font = new Font(UiTheme.FontFamily, 9.5F, FontStyle.Bold), ForeColor = UiTheme.TextPrimary, Location = new Point(width - 120, y), Size = new Size(120, 24), TextAlign = ContentAlignment.MiddleRight });
            y += 30;
        }

        private void AddSeparator(ref int y, int width)
        {
            pnlItems.Controls.Add(new Panel { BackColor = Color.FromArgb(229, 231, 235), Location = new Point(0, y), Size = new Size(width, 1) });
            y += 10;
        }

        private void AddSummaryRow(string label, decimal value, ref int y, int width, bool strong)
        {
            var font = new Font(UiTheme.FontFamily, strong ? 11F : 9.5F, strong ? FontStyle.Bold : FontStyle.Regular);
            pnlItems.Controls.Add(new Label { Text = label, Font = font, ForeColor = UiTheme.TextPrimary, Location = new Point(width - 260, y), Size = new Size(130, 24), TextAlign = ContentAlignment.MiddleRight });
            pnlItems.Controls.Add(new Label { Text = value.ToString("C0"), Font = font, ForeColor = UiTheme.TextPrimary, Location = new Point(width - 120, y), Size = new Size(120, 24), TextAlign = ContentAlignment.MiddleRight });
            y += 28;
        }

        private void AddTextRow(string label, string value, ref int y, int width)
        {
            pnlItems.Controls.Add(new Label { Text = label, Font = new Font("Segoe UI", 9F), ForeColor = UiTheme.TextSecondary, Location = new Point(0, y), Size = new Size(160, 24) });
            pnlItems.Controls.Add(new Label { Text = value, Font = new Font(UiTheme.FontFamily, 9.5F, FontStyle.Bold), ForeColor = UiTheme.TextPrimary, Location = new Point(170, y), Size = new Size(width - 170, 24), AutoEllipsis = true });
            y += 28;
        }
    }
}
