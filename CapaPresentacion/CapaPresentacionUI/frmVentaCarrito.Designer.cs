using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace CapaPresentacionUI
{
    partial class frmVentaCarrito
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        // ═══════════════════════════════════════════════════════════════════════
        // InitializeComponent — estructura estática del formulario
        // ═══════════════════════════════════════════════════════════════════════
        private void InitializeComponent()
        {
            // ── Instanciar controles estáticos ─────────────────────────────────
            pnlMain = new Panel();
            pnlLeft = new Panel();
            lblTituloMain = new Label();
            pnlClientSearch = new Panel();
            txtBuscarCliente = new Guna2TextBox();
            btnLimpiarCliente = new Guna2Button();
            btnNuevoCliente = new Guna2Button();
            pnlCatalogSearch = new Panel();
            txtSearchCatalog = new Guna2TextBox();
            btnTabInterno = new Guna2Button();
            pnlCartArea = new Panel();
            flpCarrito = new FlowLayoutPanel();
            pnlRight = new Panel();
            pnlMetodos = new TableLayoutPanel();
            btnEfectivo = new Guna2Button();
            btnDebito = new Guna2Button();
            btnTransferencia = new Guna2Button();
            btnCredito = new Guna2Button();
            flpPagos = new FlowLayoutPanel();
            pnlAbono = new Panel();
            txtMontoAbono = new Guna2TextBox();
            chkPagoParcial = new Guna2ToggleSwitch();
            btnCobrar = new Guna2Button();

            // ── Instanciar controles dinámicos (referenciados desde la lógica) ─
            _pnlClientCard = new Panel();
            _lblSubtotal = new Label();
            _lblDescuentoVal = new Label();
            _lblDeudaLbl = new Label();
            _lblDeudaVal = new Label();
            _lblTotal = new Label();
            _lblSaldoBar = new Label();
            _lblAbonoWarn = new Label();
            _chkAbono = new CheckBox();
            _txtDescuento = new Guna2TextBox();

            // ── Configurar Form ────────────────────────────────────────────────
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Name = "frmVentaCarrito";
            this.Controls.Add(pnlMain);

            ConfigurarLayout();
            ConfigurarPanelIzquierdo();
            ConfigurarPanelDerecho();
        }

        // ═══════════════════════════════════════════════════════════════════════
        // Layout principal
        // ═══════════════════════════════════════════════════════════════════════
        private void ConfigurarLayout()
        {
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.BackColor = Color.White;
            pnlMain.Padding = new Padding(0);
            pnlMain.Controls.Add(pnlLeft);
            pnlMain.Controls.Add(pnlRight);
        }

        // ═══════════════════════════════════════════════════════════════════════
        // Panel izquierdo — búsquedas + carrito
        // ═══════════════════════════════════════════════════════════════════════
        private void ConfigurarPanelIzquierdo()
        {
            // ── pnlLeft ───────────────────────────────────────────────────────
            pnlLeft.Dock = DockStyle.Fill;
            pnlLeft.BackColor = Color.White;
            pnlLeft.Padding = new Padding(40, 40, 40, 40);

            // Título
            lblTituloMain.Text = "Punto de Venta";
            lblTituloMain.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTituloMain.ForeColor = Color.FromArgb(17, 24, 39);
            lblTituloMain.AutoSize = true;
            lblTituloMain.Dock = DockStyle.Top;
            lblTituloMain.Padding = new Padding(0, 0, 0, 16);

            // Agregar en orden inverso (Top dock apila desde arriba)
            pnlLeft.Controls.Add(pnlCartArea);        // Fill — ocupa el resto
            pnlLeft.Controls.Add(pnlCatalogSearch);   // Top — 2da fila
            pnlLeft.Controls.Add(_pnlClientCard);     // Top — entre búsquedas
            pnlLeft.Controls.Add(pnlClientSearch);    // Top — 1ra fila
            pnlLeft.Controls.Add(lblTituloMain);      // Top — Título

            // Índices de docking (0 = último en renderizar = inferior; mayor = superior)
            pnlLeft.Controls.SetChildIndex(lblTituloMain, 4);
            pnlLeft.Controls.SetChildIndex(pnlClientSearch, 3);
            pnlLeft.Controls.SetChildIndex(_pnlClientCard, 2);
            pnlLeft.Controls.SetChildIndex(pnlCatalogSearch, 1);
            pnlLeft.Controls.SetChildIndex(pnlCartArea, 0);

            // ── Búsqueda cliente ──────────────────────────────────────────────
            pnlClientSearch.Dock = DockStyle.Top;
            pnlClientSearch.Height = 50;
            pnlClientSearch.BackColor = Color.Transparent;
            pnlClientSearch.Controls.Add(txtBuscarCliente);
            pnlClientSearch.Controls.Add(btnLimpiarCliente);
            pnlClientSearch.Controls.Add(btnNuevoCliente);

            ConfigurarSearchBox(txtBuscarCliente, "Buscar cliente por nombre, teléfono o DNI...");

            btnLimpiarCliente.Text = "✕";
            btnLimpiarCliente.Font = new Font("Segoe UI", 10F);
            btnLimpiarCliente.Size = new Size(38, 38);
            btnLimpiarCliente.BorderRadius = 8;
            btnLimpiarCliente.BorderThickness = 1;
            btnLimpiarCliente.BorderColor = Color.FromArgb(209, 213, 219);
            btnLimpiarCliente.FillColor = Color.White;
            btnLimpiarCliente.ForeColor = Color.FromArgb(107, 114, 128);
            btnLimpiarCliente.HoverState.FillColor = Color.FromArgb(254, 226, 226);
            btnLimpiarCliente.HoverState.ForeColor = Color.FromArgb(185, 28, 28);
            btnLimpiarCliente.HoverState.BorderColor = Color.FromArgb(252, 165, 165);
            btnLimpiarCliente.Visible = false;

            btnNuevoCliente.Visible = false; // Sin uso en el flujo principal

            // ── Tarjeta cliente activo ────────────────────────────────────────
            _pnlClientCard.Dock = DockStyle.Top;
            _pnlClientCard.Height = 0;
            _pnlClientCard.BackColor = Color.FromArgb(249, 250, 251);
            _pnlClientCard.Visible = false;
            _pnlClientCard.Padding = new Padding(12, 8, 12, 8);

            // ── Búsqueda catálogo ─────────────────────────────────────────────
            pnlCatalogSearch.Dock = DockStyle.Top;
            pnlCatalogSearch.Height = 50;
            pnlCatalogSearch.BackColor = Color.Transparent;
            pnlCatalogSearch.Controls.Add(txtSearchCatalog);

            ConfigurarSearchBox(txtSearchCatalog, "Buscar servicio o producto...");

            btnTabInterno.Visible = false; // Funcionalidad interna opcional

            // ── Área del carrito ──────────────────────────────────────────────
            pnlCartArea.Dock = DockStyle.Fill;
            pnlCartArea.BackColor = Color.Transparent;

            // Header del carrito
            var pnlCartHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 36,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 8, 0, 0)
            };
            var lblCartTitle = MkSecTitle("CARRITO DE LA VISITA");
            lblCartTitle.Location = new Point(0, 8);
            var lblVaciar = new Label
            {
                Text = "Vaciar",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(185, 28, 28),
                AutoSize = true,
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(200, 8)
            };
            lblVaciar.Click += (s, e) =>
            {
                if (_carrito.Count == 0) return;
                if (MessageBox.Show("¿Vaciar el carrito?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    _carrito.Clear();
            };
            pnlCartHeader.Controls.AddRange(new Control[] { lblCartTitle, lblVaciar });
            pnlCartHeader.Resize += (s, e) => lblVaciar.Location = new Point(pnlCartHeader.Width - lblVaciar.Width, 8);

            // Separador bajo header
            var sepCart = new Panel { Dock = DockStyle.Top, Height = 1, BackColor = Color.FromArgb(229, 231, 235) };

            // Descuento al pie
            var pnlDescRow = new Panel { Dock = DockStyle.Bottom, Height = 44, BackColor = Color.Transparent };
            var sepDesc = new Panel { Dock = DockStyle.Top, Height = 1, BackColor = Color.FromArgb(229, 231, 235) };
            var lblDesc = MkRowLbl("Descuento");
            lblDesc.Location = new Point(0, 12);
            _txtDescuento.BorderRadius = 8;
            _txtDescuento.PlaceholderText = "0";
            _txtDescuento.Size = new Size(60, 30);
            _txtDescuento.TextAlign = HorizontalAlignment.Right;
            _txtDescuento.Font = new Font("Segoe UI", 9.5F);
            _txtDescuento.Location = new Point(84, 7);
            _txtDescuento.BackColor = Color.White;
            _txtDescuento.BorderColor = Color.FromArgb(209, 213, 219);
            var lblPct = MkRowLbl("%");
            lblPct.Font = new Font("Segoe UI", 9.5F);
            lblPct.Location = new Point(150, 7);
            lblPct.TextAlign = ContentAlignment.MiddleLeft;
            pnlDescRow.Controls.AddRange(new Control[] { sepDesc, lblDesc, _txtDescuento, lblPct });

            // FlowLayout items carrito
            flpCarrito.Dock = DockStyle.Fill;
            flpCarrito.AutoScroll = true;
            flpCarrito.BackColor = Color.Transparent;
            flpCarrito.Padding = new Padding(0, 8, 0, 0);
            flpCarrito.FlowDirection = FlowDirection.TopDown;
            flpCarrito.WrapContents = false;

            pnlCartArea.Controls.Add(flpCarrito);
            pnlCartArea.Controls.Add(pnlDescRow);
            pnlCartArea.Controls.Add(sepCart);
            pnlCartArea.Controls.Add(pnlCartHeader);

            // Ajustar ancho del textbox de búsqueda al resize
            pnlClientSearch.Resize += (s, e) => AjustarTxtWidth(pnlClientSearch, txtBuscarCliente, btnLimpiarCliente.Visible ? btnLimpiarCliente : null);
            pnlCatalogSearch.Resize += (s, e) => AjustarTxtWidth(pnlCatalogSearch, txtSearchCatalog, null);
        }

        /// <summary>Configura un Guna2TextBox como input de búsqueda anclado horizontal (cliente / catálogo).</summary>
        private static void ConfigurarSearchBox(Guna2TextBox txt, string placeholder)
        {
            txt.PlaceholderText            = placeholder;
            txt.Font                       = new Font("Segoe UI", 9.5F);
            txt.BorderRadius               = 8;
            txt.Height                     = 38;
            txt.BackColor                  = Color.White;
            txt.BorderColor                = Color.FromArgb(209, 213, 219);
            txt.FocusedState.BorderColor   = Color.FromArgb(107, 114, 128);
            txt.ForeColor                  = Color.FromArgb(17, 24, 39);
            txt.Dock                       = DockStyle.None;
            txt.Anchor                     = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
            txt.AutoCompleteMode           = AutoCompleteMode.None;
        }

        private static void AjustarTxtWidth(Panel parent, Guna2TextBox txt, Guna2Button? btnDer)
        {
            int y = (parent.Height - 38) / 2;
            int x = parent.Width;
            if (btnDer != null)
            {
                btnDer.Location = new Point(x - btnDer.Width, y);
                x = btnDer.Left - 6;
            }
            txt.Location = new Point(0, y);
            txt.Width = x;
        }

        // ═══════════════════════════════════════════════════════════════════════
        // Panel derecho — resumen + pagos + cobrar
        // ═══════════════════════════════════════════════════════════════════════
        private void ConfigurarPanelDerecho()
        {
            pnlRight.Dock = DockStyle.Right;
            pnlRight.Width = 420;
            pnlRight.BackColor = Color.White;
            pnlRight.Padding = new Padding(40, 40, 40, 40);

            // Divisor izquierdo
            var div = new Panel { Dock = DockStyle.Left, Width = 1, BackColor = Color.FromArgb(229, 231, 235) };

            // ── Sección Resumen ───────────────────────────────────────────────
            var lblResumenTitle = MkSecTitle("RESUMEN");

            var lblSubLbl = MkRowLbl("Subtotal");
            _lblSubtotal.Font = new Font("Segoe UI", 9F);
            _lblSubtotal.ForeColor = Color.FromArgb(107, 114, 128);
            _lblSubtotal.Text = "$0";
            _lblSubtotal.AutoSize = true;

            var lblDescLbl = MkRowLbl("Descuento");
            _lblDescuentoVal.Font = new Font("Segoe UI", 9F);
            _lblDescuentoVal.ForeColor = Color.FromArgb(107, 114, 128);
            _lblDescuentoVal.Text = "$0";
            _lblDescuentoVal.AutoSize = true;

            _lblDeudaLbl.Text = "Deuda anterior";
            _lblDeudaLbl.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblDeudaLbl.ForeColor = Color.FromArgb(180, 80, 0);
            _lblDeudaLbl.AutoSize = true;
            _lblDeudaLbl.Visible = false;

            _lblDeudaVal.Text = "$0";
            _lblDeudaVal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblDeudaVal.ForeColor = Color.FromArgb(180, 80, 0);
            _lblDeudaVal.AutoSize = true;
            _lblDeudaVal.Visible = false;

            var lblTotalLbl = new Label
            {
                Text = "Total",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(17, 24, 39),
                AutoSize = true
            };
            _lblTotal.Text = "$0";
            _lblTotal.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            _lblTotal.ForeColor = Color.FromArgb(17, 24, 39);
            _lblTotal.AutoSize = true;

            var sepResumen = new Panel { Height = 1, BackColor = Color.FromArgb(229, 231, 235) };

            // ── Sección Forma de pago ─────────────────────────────────────────
            var lblPagoTitle = MkSecTitle("FORMA DE PAGO");

            // Grid 2×2 TableLayoutPanel para botones de forma de pago
            pnlMetodos.ColumnCount = 2;
            pnlMetodos.RowCount = 2;
            pnlMetodos.BackColor = Color.Transparent;
            pnlMetodos.AutoSize = false;
            pnlMetodos.Height = 150;
            pnlMetodos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pnlMetodos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pnlMetodos.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            pnlMetodos.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));

            var payBtns = new[] { btnEfectivo, btnDebito, btnTransferencia, btnCredito };
            var payTxts = new[] { "Efectivo", "Débito", "Transf.", "Crédito" };
            for (int i = 0; i < 4; i++)
            {
                var b = payBtns[i];
                b.Text = payTxts[i];
                b.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                b.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.ToogleButton;
                b.BorderRadius = 10;
                b.BorderThickness = 1;
                b.BorderColor = Color.FromArgb(209, 213, 219);
                b.FillColor = Color.White;
                b.ForeColor = Color.FromArgb(55, 65, 81);
                b.CheckedState.FillColor = Color.FromArgb(17, 24, 39);
                b.CheckedState.ForeColor = Color.White;
                b.CheckedState.BorderColor = Color.FromArgb(17, 24, 39);
                b.HoverState.FillColor = Color.FromArgb(249, 250, 251);
                b.HoverState.ForeColor = Color.FromArgb(17, 24, 39);
                b.Dock = DockStyle.None;
                b.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
                b.Size = new Size(60, 60);
                pnlMetodos.Controls.Add(b, i % 2, i / 2);
            }

            // flpPagos (filas dinámicas de métodos seleccionados)
            flpPagos.FlowDirection = FlowDirection.TopDown;
            flpPagos.WrapContents = false;
            flpPagos.AutoScroll = false;
            flpPagos.BackColor = Color.Transparent;

            // Saldo bar — label simple con background coloreado
            _lblSaldoBar.TextAlign = ContentAlignment.MiddleLeft;
            _lblSaldoBar.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            _lblSaldoBar.ForeColor = Color.FromArgb(17, 24, 39);
            _lblSaldoBar.BackColor = Color.FromArgb(240, 253, 244); // Light green
            _lblSaldoBar.Height = 50;
            _lblSaldoBar.Padding = new Padding(12, 12, 12, 12);
            _lblSaldoBar.Visible = false;
            _lblSaldoBar.Margin = new Padding(0, 8, 0, 8);

            // Checkbox abono
            _chkAbono.Text = "Registrar como abono";
            _chkAbono.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _chkAbono.ForeColor = Color.FromArgb(55, 65, 81);
            _chkAbono.AutoSize = true;
            _chkAbono.Cursor = Cursors.Hand;

            // Advertencia abono — label simple con background coloreado
            _lblAbonoWarn.Text = "⚠ El saldo restante quedará como deuda del cliente.";
            _lblAbonoWarn.Font = new Font("Segoe UI", 9F);
            _lblAbonoWarn.ForeColor = Color.FromArgb(194, 65, 12);
            _lblAbonoWarn.BackColor = Color.FromArgb(254, 242, 242); // Light red/orange
            _lblAbonoWarn.Height = 44;
            _lblAbonoWarn.Padding = new Padding(12, 12, 12, 12);
            _lblAbonoWarn.Visible = false;
            _lblAbonoWarn.Margin = new Padding(0, 4, 0, 12);

            // Botón Cobrar
            btnCobrar.Text = "COBRAR · $0";
            btnCobrar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCobrar.BorderRadius = 8;
            btnCobrar.BorderThickness = 1;
            btnCobrar.BorderColor = Color.FromArgb(17, 24, 39);
            btnCobrar.FillColor = Color.White;
            btnCobrar.ForeColor = Color.FromArgb(17, 24, 39);
            btnCobrar.HoverState.FillColor = Color.FromArgb(249, 250, 251);
            btnCobrar.Height = 48;
            UiButtonStyles.Apply(btnCobrar, UiButtonKind.Primary);

            // Ocultar controles heredados no usados
            pnlAbono.Visible = false;
            txtMontoAbono.Visible = false;
            chkPagoParcial.Visible = false;

            // ── TableLayoutPanel para el panel derecho ────────────────────────
            var tbl = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                Padding = new Padding(0),
                AutoSize = false
            };
            _tblPagoLayout = tbl;
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));

            int row = 0;

            void AddRow(Control left, Control right, int h = 26)
            {
                left.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Bottom;
                right.Anchor = AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom;
                if (right is Label rl) rl.TextAlign = ContentAlignment.MiddleRight;
                tbl.Controls.Add(left, 0, row);
                tbl.Controls.Add(right, 1, row);
                tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, h));
                row++;
            }

            void AddFull(Control c, int h)
            {
                tbl.SetColumnSpan(c, 2);
                tbl.Controls.Add(c, 0, row);
                tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, h));
                row++;
            }

            AddFull(lblResumenTitle, 32);
            AddRow(lblSubLbl, _lblSubtotal, 26);
            AddRow(lblDescLbl, _lblDescuentoVal, 26);
            AddRow(_lblDeudaLbl, _lblDeudaVal, 26);
            AddFull(sepResumen, 16);
            AddRow(lblTotalLbl, _lblTotal, 36);
            AddFull(new Panel { BackColor = Color.Transparent }, 16);
            AddFull(lblPagoTitle, 28);
            AddFull(pnlMetodos, 150);
            _rowPagos = row;
            AddFull(flpPagos, 0);

            // Feedback bar (Faltante / Monto exacto / Vuelto) — alto controlado dinámicamente
            _rowSaldoBar = row;
            AddFull(_lblSaldoBar, 0);

            // Spacer flexible — empuja el bloque inferior (abono + warn + cobrar) al pie
            var spacerFlex = new Panel { BackColor = Color.Transparent };
            tbl.Controls.Add(spacerFlex, 0, row);
            tbl.SetColumnSpan(spacerFlex, 2);
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            row++;

            // Bloque fijo al pie
            AddFull(_chkAbono, 32);
            _rowAbonoWarn = row;
            AddFull(_lblAbonoWarn, 0);
            AddFull(btnCobrar, 48);

            pnlRight.Controls.Add(tbl);
            pnlRight.Controls.Add(div);

            // Ajuste dinámico de ancho de pnlRight (50/50)
            pnlMain.Resize += (s, e) => { if (pnlMain.Width > 0) pnlRight.Width = pnlMain.Width / 2; };

            // Ajuste de anchos internos al redimensionar
            pnlRight.Resize += (s, e) =>
            {
                int w = pnlRight.ClientSize.Width - 48;
                pnlMetodos.Width = w;
                flpPagos.Width = w;
                foreach (var b in new[] { btnEfectivo, btnDebito, btnTransferencia, btnCredito })
                    b.Width = (w - 6) / 2;
                if (_lblSaldoBar != null) _lblSaldoBar.Width = w;
                if (_lblAbonoWarn != null) _lblAbonoWarn.Width = w;
                btnCobrar.Width = w;
            };
        }

        // ── Helpers de construcción UI ─────────────────────────────────────────
        private static Label MkSecTitle(string text) => new Label
        {
            Text = text,
            Font = new Font("Segoe UI", 8F, FontStyle.Bold),
            ForeColor = Color.FromArgb(107, 114, 128),
            AutoSize = true
        };

        private static Label MkRowLbl(string text) => new Label
        {
            Text = text,
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.FromArgb(107, 114, 128),
            AutoSize = true
        };

        // ═══════════════════════════════════════════════════════════════════════
        // Declaración de campos — controles del Designer
        // ═══════════════════════════════════════════════════════════════════════

        // Paneles estructurales
        private Panel pnlMain;
        private Panel pnlLeft;
        private Label lblTituloMain;
        private Panel pnlClientSearch;
        private Panel pnlCatalogSearch;
        private Panel pnlCartArea;
        private Panel pnlRight;
        private Panel pnlAbono;
        private FlowLayoutPanel flpCarrito;
        private FlowLayoutPanel flpPagos;
        private TableLayoutPanel pnlMetodos;

        // Inputs de búsqueda
        private Guna2TextBox txtBuscarCliente;
        private Guna2TextBox txtSearchCatalog;
        private Guna2TextBox txtMontoAbono;

        // Botones
        private Guna2Button btnNuevoCliente;
        private Guna2Button btnLimpiarCliente;
        private Guna2Button btnTabInterno;
        private Guna2Button btnEfectivo;
        private Guna2Button btnDebito;
        private Guna2Button btnTransferencia;
        private Guna2Button btnCredito;
        private Guna2Button btnCobrar;

        // Otros controles del Designer original
        private Guna2ToggleSwitch chkPagoParcial;

        // Controles dinámicos (instanciados aquí, referenciados desde la lógica)
        private Panel _pnlClientCard;
        private Label _lblSubtotal;
        private Label _lblDescuentoVal;
        private Label _lblDeudaLbl;
        private Label _lblDeudaVal;
        private Label _lblTotal;
        private Label _lblSaldoBar;
        private Label _lblAbonoWarn;
        private CheckBox _chkAbono;
        private Guna2TextBox _txtDescuento;
        private TableLayoutPanel _tblPagoLayout;
        private int _rowPagos = -1;
        private int _rowSaldoBar = -1;
        private int _rowAbonoWarn = -1;
    }
}
