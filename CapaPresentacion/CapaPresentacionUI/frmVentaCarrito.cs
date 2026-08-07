using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CapaDeNegocio;
using CapaDeNegocio.Services;
using CapaEntidad;
using CapaEntidad.Config;
using CapaEntidad.Entities;
using CapaEntidad.Enums;
using CapaPresentacionUI.Base;
using Guna.UI2.WinForms;
using QRCoder;

namespace CapaPresentacionUI
{
    public partial class frmVentaCarrito : SecureForm
    {
        // ── Services ──────────────────────────────────────────────────────────
        private readonly VentaService _ventaService;
        private readonly ClienteService _clienteService;
        private readonly ReservationService _reservaService;
        private readonly TicketService _ticketService;
        private readonly CashRegisterService _cashRegisterService;

        // ── State ─────────────────────────────────────────────────────────────
        private readonly BindingList<ItemCarritoViewModel> _carrito = new();
        private Client? _clienteSeleccionado;
        private decimal _deudaAnterior = 0m;
        private readonly int _userId;
        private bool _esVentaInterna = false;
        private int? _reservaId = null;
        private bool _settingCliente = false;
        private Guna.UI2.WinForms.Guna2Panel? _pnlAlertaAlergia;
        private System.Windows.Forms.Label? _lblAlertaAlergia;

        // ── Dynamic UI (declarados en Designer.cs) ────────────────────────────
        // _pnlClientCard, _lblSubtotal, _lblDescuentoVal, _lblDeudaLbl,
        // _lblDeudaVal, _lblTotal, _lblSaldoBar, _lblAbonoWarn, _chkAbono,
        // _txtDescuento, _tblPagoLayout, _rowPagos, _rowSaldoBar, _rowAbonoWarn

        // ── Payment inputs ────────────────────────────────────────────────────
        private readonly Dictionary<string, Guna2TextBox> _txtPorMetodo = new();
        private readonly Dictionary<string, Guna2ComboBox> _cuotasPorMetodo = new();
        private readonly Dictionary<string, Guna2TextBox> _entidadBancariaPorMetodo = new();
        private readonly Dictionary<string, Guna2TextBox> _nroTransaccionPorMetodo = new();
        private readonly Dictionary<string, Guna2TextBox> _refTransferPorMetodo = new();
        private readonly Dictionary<string, Label> _lblCuotaUnitariaPorMetodo = new();

        // ── Autocomplete popups ───────────────────────────────────────────────
        private ListBox? _lbClientes;
        private List<Client> _clientesResultados = new();
        private ListBox? _lbProductos;
        private List<ItemVentaDTO> _lbProductosDatos = new();

        // ── Colors ────────────────────────────────────────────────────────────
        private static readonly Color _primary = UiTheme.BtnPrimaryBg;
        private static readonly Color _primaryHov = UiTheme.BtnPrimaryBg;
        private static readonly Color _primaryLight = UiTheme.BtnInfoBg;
        private static readonly Color _amberDark = UiTheme.BtnWarningFore;
        private static readonly Color _amberBg = UiTheme.BtnWarningBg;
        private static readonly Color _green = UiTheme.BtnSuccessFore;
        private static readonly Color _greenBg = UiTheme.BtnSuccessBg;
        private static readonly Color _red = UiTheme.BtnDangerFore;
        private static readonly Color _redBg = UiTheme.BtnDangerBg;
        private static readonly Color _deudaFg = Color.FromArgb(180, 80, 0);
        private static readonly Color _deudaBg = Color.FromArgb(255, 247, 237);

        // ═════════════════════════════════════════════════════════════════════
        // Constructor
        // ═════════════════════════════════════════════════════════════════════

        public frmVentaCarrito(
            VentaService ventaService,
            ClienteService clienteService,
            ReservationService reservaService,
            TicketService ticketService,
            CashRegisterService cashRegisterService,
            PermissionService permissionService)
            : base(permissionService)
        {
            InitializeComponent();
            _ventaService = ventaService;
            _clienteService = clienteService;
            _reservaService = reservaService;
            _ticketService = ticketService;
            _cashRegisterService = cashRegisterService;
            _userId = SesionActual.Usuario.UserId;

            _carrito.ListChanged += (s, e) => RedibujarCarrito();
            this.Load += OnLoad;
        }

        // ═════════════════════════════════════════════════════════════════════
        // Load
        // ═════════════════════════════════════════════════════════════════════

        private void OnLoad(object? sender, EventArgs e)
        {
            this.Dock = DockStyle.Fill;
            ValidarCajaAbierta();
            // UI ya construida en Designer.cs → InitializeComponent()
            this.Shown += (s, _) =>
            {
                AjustarTxtWidth(pnlClientSearch, txtBuscarCliente, null);
                AjustarTxtWidth(pnlCatalogSearch, txtSearchCatalog, null);
            };
            _chkAbono!.CheckedChanged += (s, _) => { _lblAbonoWarn!.Visible = false; ActualizarBtnCobrar(); };
            _txtDescuento!.TextChanged += (s, _) => ActualizarResumen();
            ConstruirPopups();
            ConfigurarEventos();
            RedibujarCarrito();
        }

        // ─────────────────────────────────────────────────────────────────────
        // Estilos base
        // ─────────────────────────────────────────────────────────────────────

        private void AplicarEstilosBase()
        {
            this.BackColor = Color.White;
            pnlMain.BackColor = Color.White;

            // Panel izquierdo
            pnlLeft.BackColor = Color.White;
            pnlLeft.Padding = new Padding(20, 16, 12, 16);
            pnlClientSearch.BackColor = Color.White;
            pnlCatalogSearch.BackColor = Color.White;
            pnlCartArea.BackColor = Color.White;

            // Búsqueda cliente
            txtBuscarCliente.BackColor = UiTheme.InputFill;
            txtBuscarCliente.BorderColor = UiTheme.BorderLight;
            txtBuscarCliente.FocusedState.BorderColor = UiTheme.FocusBorder;
            txtBuscarCliente.ForeColor = UiTheme.TextPrimary;
            txtBuscarCliente.Dock = DockStyle.None;
            txtBuscarCliente.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;

            // Botón nuevo cliente
            btnNuevoCliente.Visible = false;
            btnNuevoCliente.FillColor = UiTheme.ButtonPrimary;
            btnNuevoCliente.ForeColor = Color.White;
            btnNuevoCliente.BorderThickness = 0;
            btnNuevoCliente.HoverState.FillColor = UiTheme.AccentPrimaryHover;

            // Botón limpiar cliente (X)
            btnLimpiarCliente.Visible = false;
            btnLimpiarCliente.FillColor = Color.White;
            btnLimpiarCliente.ForeColor = UiTheme.TextSecondary;
            btnLimpiarCliente.BorderColor = UiTheme.BorderLight;
            btnLimpiarCliente.BorderThickness = 1;
            btnLimpiarCliente.HoverState.FillColor = UiTheme.ButtonDangerBg;
            btnLimpiarCliente.HoverState.ForeColor = UiTheme.ButtonDangerFg;

            // Búsqueda catálogo
            txtSearchCatalog.BackColor = UiTheme.InputFill;
            txtSearchCatalog.BorderColor = UiTheme.BorderLight;
            txtSearchCatalog.FocusedState.BorderColor = UiTheme.FocusBorder;
            txtSearchCatalog.ForeColor = UiTheme.TextPrimary;
            txtSearchCatalog.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;

            btnTabInterno.Visible = false;

            flpCarrito.BackColor = Color.White;

            // Panel derecho
            pnlRight.BackColor = Color.White;
            pnlRight.Padding = new Padding(30, 30, 30, 30);

            // Botones de pago 2×2
            pnlMetodos.BackColor = Color.Transparent;
            btnEfectivo.Text = "Efectivo";
            btnDebito.Text = "Débito";
            btnTransferencia.Text = "Transf.";
            btnCredito.Text = "Crédito";

            foreach (var btn in new[] { btnEfectivo, btnDebito, btnTransferencia, btnCredito })
            {
                btn.FillColor = Color.White;
                btn.ForeColor = UiTheme.TextSecondary;
                btn.BorderColor = UiTheme.BorderLight;
                btn.BorderThickness = 1;
                btn.CheckedState.FillColor = Color.FromArgb(250, 250, 250);
                btn.CheckedState.ForeColor = UiTheme.TextPrimary;
                btn.CheckedState.BorderColor = Color.Black;
                btn.HoverState.FillColor = Color.FromArgb(250, 250, 250);
                btn.HoverState.ForeColor = UiTheme.TextPrimary;
                btn.Font = new Font("Segoe UI", 9.5F);
            }

            flpPagos.BackColor = Color.Transparent;
            pnlAbono.Visible = false;
            txtMontoAbono.Visible = false;
            chkPagoParcial.Visible = false;

            UiButtonStyles.Apply(btnCobrar, UiButtonKind.Primary);
            btnCobrar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        }

        // ─────────────────────────────────────────────────────────────────────
        // Panel izquierdo
        // ─────────────────────────────────────────────────────────────────────

        private void ConstruirPanelIzquierdo()
        {
            pnlClientSearch.Height = 52;
            pnlCatalogSearch.Height = 52;

            // Tarjeta cliente (se inserta entre búsqueda cliente y catálogo)
            _pnlClientCard = new Guna2Panel
            {
                Dock = DockStyle.Top,
                Height = 0,
                BackColor = Color.Transparent,
                FillColor = Color.FromArgb(249, 250, 251),
                BorderRadius = 8,
                BorderThickness = 1,
                BorderColor = UiTheme.BorderLight,
                Visible = false,
                Padding = new Padding(12, 10, 12, 10),
                Margin = new Padding(0, 0, 0, 12)
            };
            pnlLeft.Controls.Add(_pnlClientCard);

            _pnlAlertaAlergia = new Guna.UI2.WinForms.Guna2Panel
            {
                Dock = DockStyle.Top,
                Height = 0,
                BackColor = Color.Transparent,
                FillColor = Color.FromArgb(254, 243, 199),
                BorderRadius = 8,
                BorderThickness = 1,
                BorderColor = Color.FromArgb(252, 211, 77),
                Visible = false,
                Padding = new Padding(12, 8, 12, 8),
                Margin = new Padding(0, 0, 0, 12)
            };
            _lblAlertaAlergia = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                Font = new Font(UiTheme.FontFamily, 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(146, 64, 14),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 32, 0)
            };
            var btnCerrarAlerta = new Label
            {
                Text = "✕",
                Font = new Font(UiTheme.FontFamily, 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(146, 64, 14),
                AutoSize = true,
                Cursor = Cursors.Hand,
                Dock = DockStyle.Right,
                Padding = new Padding(8, 6, 8, 0)
            };
            btnCerrarAlerta.Click += (s, e) => OcultarAlertaAlergia();
            _pnlAlertaAlergia.Controls.Add(_lblAlertaAlergia);
            _pnlAlertaAlergia.Controls.Add(btnCerrarAlerta);
            pnlLeft.Controls.Add(_pnlAlertaAlergia);

            // Reorder docking correctly: index 0 is bottom-most in Docking (Fill), highest index is top-most (Top edge)
            pnlLeft.Controls.SetChildIndex(pnlClientSearch, 4);
            pnlLeft.Controls.SetChildIndex(_pnlClientCard, 3);
            pnlLeft.Controls.SetChildIndex(_pnlAlertaAlergia, 2);
            pnlLeft.Controls.SetChildIndex(pnlCatalogSearch, 1);
            pnlLeft.Controls.SetChildIndex(pnlCartArea, 0);

            // Posicionamiento dinámico en filas de búsqueda
            pnlClientSearch.Resize += (s, e) => PosicionarFila(
                pnlClientSearch, txtBuscarCliente, null,
                btnLimpiarCliente.Visible ? btnLimpiarCliente : null);
            pnlCatalogSearch.Resize += (s, e) => PosicionarFila(
                pnlCatalogSearch, txtSearchCatalog, null, null);

            // Posicionamiento inicial (ejecutar después de que el form es visible)
            this.Shown += (s, e) =>
            {
                PosicionarFila(pnlClientSearch, txtBuscarCliente,
                    null, btnLimpiarCliente.Visible ? btnLimpiarCliente : null);
                PosicionarFila(pnlCatalogSearch, txtSearchCatalog, null, null);
            };

            // Encabezado carrito (título + vaciar)
            var pnlCartHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 32,
                BackColor = UiTheme.PageBackground
            };
            var lblCartTitle = new Label
            {
                Text = "Carrito de la visita",
                Font = new Font(UiTheme.FontFamily, 10F, FontStyle.Bold),
                ForeColor = UiTheme.TextPrimary,
                AutoSize = true,
                Location = new Point(0, 6)
            };
            var btnVaciar = new Label
            {
                Text = "🗑 Vaciar",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(185, 60, 60),
                AutoSize = true,
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnVaciar.Click += (s, e) =>
            {
                if (_carrito.Count == 0) return;
                if (MessageBox.Show("¿Vaciar el carrito?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    _carrito.Clear();
            };
            pnlCartHeader.Controls.AddRange(new Control[] { lblCartTitle, btnVaciar });
            pnlCartHeader.Resize += (s, e) => btnVaciar.Location = new Point(pnlCartHeader.Width - btnVaciar.Width - 4, 6);
            pnlCartArea.Controls.Add(pnlCartHeader);

            // Descuento al pie del carrito
            var pnlDescRow = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 40,
                BackColor = UiTheme.PageBackground
            };
            var lblDesc = new Label
            {
                Text = "Descuento",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = UiTheme.TextSecondary,
                AutoSize = true,
                Location = new Point(0, 10)
            };
            _txtDescuento = new Guna2TextBox
            {
                BorderRadius = 8,
                PlaceholderText = "0",
                Size = new Size(64, 32),
                TextAlign = HorizontalAlignment.Right,
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(90, 8)
            };
            _txtDescuento.TextChanged += (s, e) => ActualizarResumen();
            var lblPct = new Label
            {
                Text = "%",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = UiTheme.TextSecondary,
                AutoSize = true,
                Location = new Point(160, 10)
            };
            pnlDescRow.Controls.AddRange(new Control[] { lblDesc, _txtDescuento, lblPct });
            pnlCartArea.Controls.Add(pnlDescRow);

            // Separador
            pnlCartArea.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 1, BackColor = UiTheme.BorderLight });

            // Split 50/50
            void AjustarAncho() { if (pnlMain.Width > 0) pnlRight.Width = pnlMain.Width / 2; }
            this.Shown += (s, e) => AjustarAncho();
            pnlMain.Resize += (s, e) => AjustarAncho();
        }

        private static void PosicionarFila(Panel parent, Guna2TextBox txt, Guna2Button? btnR1, Control? btnR2)
        {
            int pad = parent.Padding.Top;
            int h = parent.Height - pad - 4;
            int x = parent.Width;

            if (btnR2 != null) { btnR2.Size = new Size(btnR2.Width, h); btnR2.Location = new Point(x - btnR2.Width - 4, pad); x = btnR2.Left - 6; }
            if (btnR1 != null) { btnR1.Size = new Size(btnR1.Width, h); btnR1.Location = new Point(x - btnR1.Width - 4, pad); x = btnR1.Left - 6; }
            txt.Size = new Size(x, h);
            txt.Location = new Point(0, pad);
        }

        // ─────────────────────────────────────────────────────────────────────
        // Panel derecho: resumen + pagos + cobrar
        // ─────────────────────────────────────────────────────────────────────

        private void ConstruirPanelDerecho()
        {
            pnlRight.Controls.Clear();

            var div = new Panel { Dock = DockStyle.Left, Width = 1, BackColor = UiTheme.BorderLight };
            pnlRight.Controls.Add(div);

            // ── Resumen ───────────────────────────────────────────────────────
            var lblResumenTitle = MkLbl("RESUMEN", 8.5F, FontStyle.Bold, UiTheme.TextSecondary);
            var lblSubLbl = MkLbl("Subtotal", 9.5F, FontStyle.Regular, UiTheme.TextSecondary);
            _lblSubtotal = MkLbl("$0", 9.5F, FontStyle.Regular, UiTheme.TextSecondary);
            var lblDescLbl = MkLbl("Descuento", 9.5F, FontStyle.Regular, UiTheme.TextSecondary);
            _lblDescuentoVal = MkLbl("$0", 9.5F, FontStyle.Regular, UiTheme.TextSecondary);
            _lblDeudaLbl = MkLbl("Deuda anterior", 9.5F, FontStyle.Bold, _deudaFg);
            _lblDeudaVal = MkLbl("$0", 9.5F, FontStyle.Bold, _deudaFg);
            var lblTotalLbl = MkLbl("Total", 13F, FontStyle.Bold, UiTheme.TextPrimary);
            _lblTotal = MkLbl("$0", 13F, FontStyle.Bold, Color.Black);

            _lblDeudaLbl.Visible = false;
            _lblDeudaVal.Visible = false;

            var sepResumen = new Panel { Height = 1, BackColor = UiTheme.BorderLight };

            // ── Forma de pago ─────────────────────────────────────────────────
            var lblPagoTitle = MkLbl("FORMA DE PAGO", 8.5F, FontStyle.Bold, UiTheme.TextSecondary);

            // ── Saldo bar (monto exacto / faltante / vuelto) ──────────────────
            _lblSaldoBar = new Label
            {
                Size = new Size(pnlRight.Width - 40, 32),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Visible = false
            };

            // ── Registrar como abono ──────────────────────────────────────────
            _chkAbono = new CheckBox
            {
                Text = "Registrar como abono",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = UiTheme.TextSecondary,
                AutoSize = true,
                Margin = new Padding(0, -6, 0, 0)
            };
            _chkAbono.CheckedChanged += (s, e) =>
            {
                if (_lblAbonoWarn != null) _lblAbonoWarn.Visible = false;
                ActualizarBtnCobrar();
            };

            // ── Advertencia abono ─────────────────────────────────────────────
            _lblAbonoWarn = new Label
            {
                Text = "⚠ El saldo restante quedará como deuda del cliente.",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = _amberDark,
                BackColor = _amberBg,
                Size = new Size(pnlRight.Width - 40, 32),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0),
                Visible = false
            };

            // ── Cobrar ────────────────────────────────────────────────────────
            btnCobrar.Height = 52;
            btnCobrar.Dock = DockStyle.Fill;

            // ── Layout vertical con TableLayoutPanel ──────────────────────────
            var tbl = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 20,
                Padding = new Padding(0)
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

            void AddFull(Control c, int h = 26)
            {
                tbl.SetColumnSpan(c, 2);
                tbl.Controls.Add(c, 0, row);
                tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, h));
                row++;
            }

            AddFull(lblResumenTitle, 28);
            AddRow(lblSubLbl, _lblSubtotal, 26);
            AddRow(lblDescLbl, _lblDescuentoVal, 26);
            AddRow(_lblDeudaLbl, _lblDeudaVal, 26);
            AddFull(sepResumen, 12);
            AddRow(lblTotalLbl, _lblTotal, 32);
            AddFull(new Panel { Height = 10, BackColor = Color.Transparent }, 10);
            AddFull(lblPagoTitle, 26);
            AddFull(pnlMetodos, 88);
            _rowPagos = row;
            AddFull(flpPagos, 0);
            _rowSaldoBar = row;
            AddFull(_lblSaldoBar, 0);
            AddFull(_chkAbono, 32);
            _rowAbonoWarn = row;
            AddFull(_lblAbonoWarn, 0);
            AddFull(btnCobrar, 56);
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            pnlRight.Controls.Add(tbl);

            // Ajuste dinámico de anchos
            pnlRight.Resize += (s, e) =>
            {
                int w = pnlRight.ClientSize.Width - 40;
                pnlMetodos.Width = w;
                flpPagos.Width = w;
                if (_lblSaldoBar != null) _lblSaldoBar.Width = w;
                if (_lblAbonoWarn != null) _lblAbonoWarn.Width = w;
                btnCobrar.Width = w;
            };
        }

        private static Label MkLbl(string text, float size, FontStyle style, Color color) =>
            new Label { Text = text, Font = new Font("Segoe UI", size, style), ForeColor = color, AutoSize = true };

        // ─────────────────────────────────────────────────────────────────────
        // Popups flotantes
        // ─────────────────────────────────────────────────────────────────────

        private void ConstruirPopups()
        {
            _lbClientes = new ListBox
            {
                Font = new Font("Segoe UI", 10F),
                ItemHeight = 50,
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false,
                DrawMode = DrawMode.OwnerDrawFixed
            };
            _lbClientes.DrawItem += LbClientes_DrawItem;
            // MouseDown: fires BEFORE focus leaves txtBuscarCliente → selection is reliable
            _lbClientes.MouseDown += (s, e) =>
            {
                int idx = _lbClientes!.IndexFromPoint(e.Location);
                if (idx >= 0) { _lbClientes.SelectedIndex = idx; SeleccionarCliente(); }
            };
            _lbClientes.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) SeleccionarCliente();
                if (e.KeyCode == Keys.Escape) OcultarPopupClientes();
            };
            this.Controls.Add(_lbClientes);
            _lbClientes.BringToFront();

            _lbProductos = new ListBox
            {
                Font = new Font("Segoe UI", 10F),
                ItemHeight = 52,
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false,
                DrawMode = DrawMode.OwnerDrawFixed
            };
            _lbProductos.DrawItem += LbProductos_DrawItem;
            // MouseDown: fires BEFORE focus leaves txtSearchCatalog → selection is reliable
            _lbProductos.MouseDown += (s, e) =>
            {
                int idx = _lbProductos!.IndexFromPoint(e.Location);
                if (idx >= 0) { _lbProductos.SelectedIndex = idx; SeleccionarProducto(); }
            };
            _lbProductos.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) SeleccionarProducto();
                if (e.KeyCode == Keys.Escape) OcultarPopupProductos();
            };
            this.Controls.Add(_lbProductos);
            _lbProductos.BringToFront();
        }

        private void LbClientes_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= _clientesResultados.Count) return;
            var c = _clientesResultados[e.Index];
            bool sel = (e.State & DrawItemState.Selected) != 0;

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            e.Graphics.FillRectangle(new SolidBrush(sel ? _primaryLight : Color.White), e.Bounds);

            // Círculo iniciales
            string ini = "";
            if (c.FirstName?.Length > 0) ini += c.FirstName[0];
            if (c.LastName?.Length > 0) ini += c.LastName[0];
            ini = ini.ToUpper();

            int cx = e.Bounds.X + 8;
            int cy = e.Bounds.Y + (e.Bounds.Height - 26) / 2;
            // Avatar removed from the customer dropdown.
            using var fIni = new Font("Segoe UI", 8F, FontStyle.Bold);
            var iniSz = e.Graphics.MeasureString(ini, fIni);
            e.Graphics.DrawString(ini, fIni, Brushes.White, cx + (26 - iniSz.Width) / 2f, cy + (26 - iniSz.Height) / 2f);

            // Nombre y teléfono - separados con más espacio
            int tx = e.Bounds.X + 44; // Más espacio a la derecha del avatar
            int ty = e.Bounds.Y + 6;
            using var fN = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            using var fS = new Font("Segoe UI", 8.5F);
            e.Graphics.DrawString($"{c.FirstName} {c.LastName}", fN, new SolidBrush(UiTheme.TextPrimary), tx, ty);
            e.Graphics.DrawString(c.PhoneNumber ?? "", fS, new SolidBrush(Color.Gray), tx, ty + 18);
        }

        private void LbProductos_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= _lbProductosDatos.Count) return;
            var item = _lbProductosDatos[e.Index];
            bool sel = (e.State & DrawItemState.Selected) != 0;

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            e.Graphics.FillRectangle(new SolidBrush(sel ? _primaryLight : Color.White), e.Bounds);

            using var fBold = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            using var fNormal = new Font("Segoe UI", 8.5F);

            int x = e.Bounds.X + 12;
            int yT = e.Bounds.Y + 6;
            int yS = yT + 20;

            e.Graphics.DrawString(item.Name, fBold, new SolidBrush(UiTheme.TextPrimary), x, yT);

            string sub = _esVentaInterna
                ? $"{item.Category}  ·  Stock: {item.Stock}"
                : item.Category ?? item.Type;
            e.Graphics.DrawString(sub, fNormal, new SolidBrush(Color.Gray), x, yS);

            string precioTxt = _esVentaInterna ? $"Stock: {item.Stock}" : $"${item.Price:N0}";
            using var fP = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            var psz = e.Graphics.MeasureString(precioTxt, fP);
            e.Graphics.DrawString(precioTxt, fP, new SolidBrush(_primary),
                e.Bounds.Right - psz.Width - 12, yT);
        }

        // ═════════════════════════════════════════════════════════════════════
        // Eventos
        // ═════════════════════════════════════════════════════════════════════

        private void ConfigurarEventos()
        {
            btnTabInterno.Click += (s, e) =>
            {
                btnTabInterno.Checked = !btnTabInterno.Checked;
                _esVentaInterna = btnTabInterno.Checked;
                txtSearchCatalog.Clear();
                OcultarPopupProductos();
                ActualizarBtnCobrar();
            };

            txtSearchCatalog.TextChanged += BusquedaCatalogo_Changed;
            txtSearchCatalog.KeyDown += (s, e) =>
            {
                if (_lbProductos == null || !_lbProductos.Visible) return;
                if (e.KeyCode == Keys.Down) { _lbProductos.Focus(); if (_lbProductos.Items.Count > 0) _lbProductos.SelectedIndex = 0; e.Handled = true; }
                if (e.KeyCode == Keys.Escape) OcultarPopupProductos();
                if (e.KeyCode == Keys.Enter) SeleccionarProducto();
            };
            txtSearchCatalog.Leave += (s, e) => DelayHide(OcultarPopupProductos);

            txtBuscarCliente.TextChanged += BusquedaCliente_Changed;
            txtBuscarCliente.KeyDown += (s, e) =>
            {
                if (_lbClientes == null || !_lbClientes.Visible) return;
                if (e.KeyCode == Keys.Down) { _lbClientes.Focus(); if (_lbClientes.Items.Count > 0) _lbClientes.SelectedIndex = 0; e.Handled = true; }
                if (e.KeyCode == Keys.Escape) OcultarPopupClientes();
            };
            txtBuscarCliente.Leave += (s, e) => DelayHide(OcultarPopupClientes);

            btnNuevoCliente.Click += BtnNuevoCliente_Click;
            btnLimpiarCliente.Click += BtnLimpiarCliente_Click;

            foreach (var btn in new[] { btnEfectivo, btnDebito, btnTransferencia, btnCredito })
                btn.Click += (s, e) => ActualizarPanelPagos();

            btnCobrar.Click += BtnCobrar_Click;
        }

        private static void DelayHide(Action hide)
        {
            var t = new System.Windows.Forms.Timer { Interval = 180 };
            t.Tick += (_, __) => { t.Stop(); hide(); };
            t.Start();
        }

        // ═════════════════════════════════════════════════════════════════════
        // Sección 1 — Búsqueda y selección de cliente
        // ═════════════════════════════════════════════════════════════════════

        private void BusquedaCliente_Changed(object? sender, EventArgs e)
        {
            // Guard: ignore TextChanged fired by setting text programmatically
            if (_settingCliente) return;

            string q = txtBuscarCliente.Text.Trim();
            if (q.Length < 1) { OcultarPopupClientes(); return; }

            try
            {
                _clientesResultados = _clienteService.BuscarClientes(q, false);
                if (_clientesResultados.Count == 0) { OcultarPopupClientes(); return; }

                _lbClientes!.Items.Clear();
                foreach (var c in _clientesResultados) _lbClientes.Items.Add(c);

                MostrarPopup(_lbClientes, txtBuscarCliente,
                    Math.Min(_clientesResultados.Count, 6) * 50 + 4,
                    pnlClientSearch.Width);
            }
            catch { OcultarPopupClientes(); }
        }

        private void SeleccionarCliente()
        {
            if (_lbClientes == null || _lbClientes.SelectedIndex < 0) return;
            EstablecerCliente(_clientesResultados[_lbClientes.SelectedIndex]);
            OcultarPopupClientes();
        }

        private void EstablecerCliente(Client c)
        {
            _clienteSeleccionado = c;
            _settingCliente = true;
            txtBuscarCliente.Text = $"{c.FirstName} {c.LastName}";
            _settingCliente = false;
            OcultarPopupClientes();

            // Mostrar botón limpiar; ajustar ancho del textbox
            btnLimpiarCliente.Visible = true;
            PosicionarFila(pnlClientSearch, txtBuscarCliente, null, btnLimpiarCliente);

            _deudaAnterior = ObtenerDeudaCliente(c.ClientId);
            CargarReservasEnCarrito(c);

            // Si las reservas se cargaron al carrito, restamos su valor de la DeudaAnterior
            // para no duplicar el monto en el Total (ya que se cobrarán como ítems del carrito).

            decimal deudaReservasCargadas = _carrito
                .Where(x => x.ReservaOrigenId.HasValue)
                .Sum(x => x.PrecioUnitario);


            _deudaAnterior -= deudaReservasCargadas;
            if (_deudaAnterior < 0) _deudaAnterior = 0;

            ActualizarClienteCard();
            ActualizarResumen();
            ActualizarAlertaAlergia(c);
        }

        private void ActualizarAlertaAlergia(Client c)
        {
            if (_pnlAlertaAlergia == null || _lblAlertaAlergia == null) return;

            List<string> alergenos = string.IsNullOrWhiteSpace(c.Allergies)
                ? new List<string>()
                : c.Allergies
                    .Split(new[] { ',', ';', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim()).Where(x => x.Length > 0)
                    .ToList();

            if (!alergenos.Any())
            {
                OcultarAlertaAlergia();
                return;
            }

            _lblAlertaAlergia.Text = "⚠  Este cliente tiene alergias registradas: " + string.Join(", ", alergenos);
            _pnlAlertaAlergia.Height = 44;
            _pnlAlertaAlergia.Visible = true;
        }

        private void OcultarAlertaAlergia()
        {
            if (_pnlAlertaAlergia == null) return;
            _pnlAlertaAlergia.Visible = false;
            _pnlAlertaAlergia.Height = 0;
        }

        private void ActualizarClienteCard()
        {
            if (_pnlClientCard == null) return;

            if (_clienteSeleccionado == null)
            {
                _pnlClientCard.Visible = false;
                _pnlClientCard.Height = 0;
                return;
            }

            _pnlClientCard.Controls.Clear();

            string fi = _clienteSeleccionado.FirstName?.Length > 0 ? _clienteSeleccionado.FirstName[0].ToString() : "";
            string li = _clienteSeleccionado.LastName?.Length > 0 ? _clienteSeleccionado.LastName[0].ToString() : "";

            var lblNombre = new Label
            {
                Text = $"{_clienteSeleccionado.FirstName} {_clienteSeleccionado.LastName}",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = UiTheme.TextPrimary,
                AutoSize = true,
                Location = new Point(10, 8)
            };

            // Calcular posición del teléfono después del nombre
            int telefonoX = 10 + lblNombre.Width + 12;
            var lblTelefono = new Label
            {
                Text = _clienteSeleccionado.PhoneNumber ?? "",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(telefonoX, 8)
            };

            int badgeX = telefonoX + lblTelefono.Width + 12;
            if (_deudaAnterior > 0)
            {
                var bDeuda = MkBadge($"Deuda ${_deudaAnterior:N0}", _amberBg, _amberDark);
                bDeuda.Location = new Point(badgeX, 8);
                _pnlClientCard.Controls.Add(bDeuda);
                badgeX += bDeuda.Width + 6;
            }

            int resHoy = _carrito.Count(x => x.ReservaOrigenId.HasValue);
            if (resHoy > 0)
            {
                var bRes = MkBadge($"✓ {resHoy} reserva{(resHoy != 1 ? "s" : "")}", _greenBg, _green);
                bRes.Location = new Point(badgeX, 8);
                _pnlClientCard.Controls.Add(bRes);
            }

            _pnlClientCard.Controls.Add(lblNombre);
            _pnlClientCard.Controls.Add(lblTelefono);
            _pnlClientCard.Height = 44;
            _pnlClientCard.Visible = true;
        }

        private static Label MkBadge(string text, Color bg, Color fg) =>
            new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                BackColor = bg,
                ForeColor = fg,
                AutoSize = true,
                Padding = new Padding(6, 2, 6, 2)
            };

        private void BtnNuevoCliente_Click(object? sender, EventArgs e)
        {
            using var frm = new frmCargaCliente(_clienteService, _permissionService);
            if (ModalHelper.ShowDimmed(this, frm) == DialogResult.OK && frm.ClienteCreado != null)
                EstablecerCliente(frm.ClienteCreado);
        }

        private void BtnLimpiarCliente_Click(object? sender, EventArgs e)
        {
            _clienteSeleccionado = null;
            _deudaAnterior = 0m;
            _settingCliente = true;
            txtBuscarCliente.Text = "";
            _settingCliente = false;

            // Ocultar botón limpiar y restaurar ancho del textbox
            btnLimpiarCliente.Visible = false;
            PosicionarFila(pnlClientSearch, txtBuscarCliente, null, null);

            var reservas = _carrito.Where(x => x.ReservaOrigenId.HasValue).ToList();
            foreach (var r in reservas) _carrito.Remove(r);
            ActualizarClienteCard();
            ActualizarResumen();
            OcultarAlertaAlergia();
        }

        private void OcultarPopupClientes() { if (_lbClientes != null) _lbClientes.Visible = false; }

        // ═════════════════════════════════════════════════════════════════════
        // Sección 2 — Búsqueda y agregado de servicios / productos
        // ═════════════════════════════════════════════════════════════════════

        private void BusquedaCatalogo_Changed(object? sender, EventArgs e)
        {
            string q = txtSearchCatalog.Text.Trim();
            if (q.Length < 1) { OcultarPopupProductos(); return; }

            try
            {
                var resultados = _ventaService.BuscarProductosYServicios(q)
                    .Where(x => _esVentaInterna ? x.Type == "Producto" : true)
                    .Where(x => x.Name.ToLower().Contains(q.ToLower())
                             || (x.Category?.ToLower().Contains(q.ToLower()) == true))
                    .ToList();

                if (resultados.Count == 0) { OcultarPopupProductos(); return; }

                _lbProductosDatos = resultados;
                _lbProductos!.Items.Clear();
                foreach (var it in resultados) _lbProductos.Items.Add(it);

                MostrarPopup(_lbProductos, txtSearchCatalog,
                    Math.Min(resultados.Count * 52 + 4, 320),
                    txtSearchCatalog.Width + btnTabInterno.Width + 8);
            }
            catch { OcultarPopupProductos(); }
        }

        private void SeleccionarProducto()
        {
            if (_lbProductos == null || _lbProductos.SelectedIndex < 0) return;
            if (_lbProductos.SelectedIndex < _lbProductosDatos.Count)
                AgregarAlCarrito(_lbProductosDatos[_lbProductos.SelectedIndex]);
            OcultarPopupProductos();
            txtSearchCatalog.Clear();
            txtSearchCatalog.Focus();
        }

        private void OcultarPopupProductos() { if (_lbProductos != null) _lbProductos.Visible = false; }

        private void MostrarPopup(ListBox lb, Control anchor, int height, int width)
        {
            var pos = anchor.PointToScreen(new Point(0, anchor.Height + 2));
            var fp = this.PointToClient(pos);
            lb.Location = fp;
            lb.Size = new Size(width, height);
            lb.Visible = true;
            lb.BringToFront();
        }

        private void AgregarAlCarrito(ItemVentaDTO item)
        {
            // Reglas de negocio: solo aplican a productos (servicios y reservas no tienen stock/vencimiento)
            if (item.Type == "Producto")
            {
                // Regla 3: producto vencido → bloquear (más grave, va primero)
                if (item.ExpiryDate.HasValue && item.ExpiryDate.Value.Date < DateTime.Today)
                {
                    MessageBox.Show($"'{item.Name}' está vencido desde {item.ExpiryDate.Value:dd/MM/yyyy}.",
                        "Producto vencido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Regla 1: stock = 0 o negativo → bloquear
                if (item.Stock <= 0)
                {
                    MessageBox.Show($"'{item.Name}' no tiene stock disponible.",
                        "Sin stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Regla 2: stock por debajo del mínimo → advertir con Sí/No
                if (item.Stock < item.MinStock)
                {
                    var resp = MessageBox.Show(
                        $"'{item.Name}' está por debajo del stock mínimo ({item.Stock} unidades, mínimo {item.MinStock}). ¿Querés agregarlo igual?",
                        "Stock bajo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (resp != DialogResult.Yes) return;
                }
            }

            // Si ya existe (mismo id y tipo, sin reserva origen), incrementar qty
            var ex = _carrito.FirstOrDefault(x => x.Id == item.Id && x.Tipo == item.Type && !x.ReservaOrigenId.HasValue);
            if (ex != null) { ex.Cantidad++; _carrito.ResetBindings(); }
            else
            {
                _carrito.Add(new ItemCarritoViewModel
                {
                    Id = item.Id,
                    Tipo = item.Type,
                    Descripcion = item.Name,
                    PrecioUnitario = item.Price,
                    Cantidad = 1,
                    ProductId = item.Type == "Producto" ? item.Id : (int?)null,
                    ServiceId = item.Type == "Servicio" ? item.Id : (int?)null,
                    StockMaximo = item.Stock
                });
            }
        }

        private void CargarReservasEnCarrito(Client c)
        {
            var anteriores = _carrito.Where(x => x.ReservaOrigenId.HasValue).ToList();
            foreach (var a in anteriores) _carrito.Remove(a);

            try
            {
                var hoy = _reservaService.ObtenerHistorialCliente(c.ClientId)
                    .Where(r => r.Date.Date <= DateTime.Today.Date
                             && !r.IsBlock
                             && r.Status != ReservationStatus.Cancelado
                             && r.Status != ReservationStatus.Completado)
                    .ToList();

                foreach (var r in hoy)
                {
                    _carrito.Add(new ItemCarritoViewModel
                    {
                        Id = r.ReservationId,
                        Tipo = "Servicio",
                        Descripcion = $"{r.Service?.Name ?? "Servicio"}  ·  Reserva {r.Date:dd/MM}",
                        PrecioUnitario = r.AgreedPrice,
                        Cantidad = 1,
                        ServiceId = r.ServiceId,
                        ReservaOrigenId = r.ReservationId,
                        StockMaximo = 9999
                    });
                }
            }
            catch { }
        }

        private void RedibujarCarrito()
        {
            flpCarrito.SuspendLayout();
            flpCarrito.Controls.Clear();

            // Fila "Deuda anterior" — advertencia plana, no card
            if (_deudaAnterior > 0)
            {
                var fila = new Guna2Panel
                {
                    Width = Math.Max(flpCarrito.ClientSize.Width - 4, 200),
                    Height = 44,
                    BackColor = _deudaBg,
                    FillColor = _deudaBg,
                    BorderRadius = 4,
                    Margin = new Padding(0, 0, 0, 8)
                };
                var lbl = new Label
                {
                    Text = "Deuda anterior",
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    ForeColor = _deudaFg,
                    Location = new Point(14, 13),
                    AutoSize = true
                };
                var monto = new Label
                {
                    Text = $"${_deudaAnterior:N0}",
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    ForeColor = _deudaFg,
                    Location = new Point(fila.Width - 114, 13),
                    Size = new Size(100, 20),
                    TextAlign = ContentAlignment.MiddleRight,
                    Anchor = AnchorStyles.Top | AnchorStyles.Right
                };
                fila.Controls.AddRange([lbl, monto]);
                flpCarrito.Controls.Add(fila);
            }

            if (_carrito.Count == 0 && _deudaAnterior == 0)
            {
                flpCarrito.Controls.Add(new Label
                {
                    Text = "Sin items. Buscá servicios o productos arriba.",
                    Font = new Font("Segoe UI", 9F),
                    ForeColor = Color.Gray,
                    AutoSize = true,
                    Margin = new Padding(0, 10, 0, 0)
                });
                flpCarrito.ResumeLayout();
                ActualizarResumen();
                return;
            }

            const int filaH = 64;
            const int colQtyW = 90;
            const int colPriceW = 100;
            const int colDelW = 36;
            const int badgeW = 76;

            foreach (var item in _carrito)
            {
                int ancho = Math.Max(flpCarrito.ClientSize.Width - 4, 360);
                int delX = ancho - colDelW - 8;
                int priceX = delX - 8 - colPriceW;
                int qtyX = priceX - 12 - colQtyW;

                var fila = new Guna2Panel
                {
                    Width = ancho,
                    Height = filaH,
                    BackColor = Color.White,
                    FillColor = Color.White,
                    BorderRadius = 8,
                    BorderThickness = 1,
                    BorderColor = UiTheme.BorderLight,
                    Margin = new Padding(0, 0, 0, 8)
                };

                // Determinar badge (Reserva > Servicio > Producto)
                string badgeTxt;
                Color badgeBg, badgeFg;
                if (item.ReservaOrigenId.HasValue)
                {
                    badgeTxt = "Reserva";
                    badgeBg = Color.FromArgb(237, 233, 254); // lavanda suave
                    badgeFg = Color.FromArgb(91, 33, 182);   // violeta oscuro
                }
                else if (item.Tipo == "Producto")
                {
                    badgeTxt = "Producto";
                    badgeBg = Color.FromArgb(219, 234, 254);
                    badgeFg = Color.FromArgb(30, 64, 175);
                }
                else
                {
                    badgeTxt = "Servicio";
                    badgeBg = Color.FromArgb(209, 250, 229);
                    badgeFg = Color.FromArgb(6, 95, 70);
                }

                // Badge inline (izquierda, centrado vertical)
                var badge = new Guna2Panel
                {
                    BorderRadius = 10,
                    FillColor = badgeBg,
                    Size = new Size(badgeW, 24),
                    Location = new Point(14, (filaH - 24) / 2)
                };
                var badgeLbl = new Label
                {
                    Text = badgeTxt,
                    Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                    ForeColor = badgeFg,
                    BackColor = Color.Transparent,
                    Size = new Size(badgeW, 24),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                badge.Controls.Add(badgeLbl);

                // Nombre — una sola línea con AutoEllipsis
                int nameX = badge.Right + 10;
                int nameW = Math.Max(80, qtyX - nameX - 8);
                var lblNombre = new Label
                {
                    Text = item.Descripcion,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    ForeColor = UiTheme.TextPrimary,
                    Location = new Point(nameX, (filaH - 24) / 2),
                    Size = new Size(nameW, 24),
                    AutoEllipsis = true,
                    TextAlign = ContentAlignment.MiddleLeft
                };

                // Controles de cantidad
                var pnlQty = new Guna2Panel
                {
                    Size = new Size(colQtyW, 36),
                    Location = new Point(qtyX, (filaH - 36) / 2),
                    BorderRadius = 8,
                    BorderThickness = 1,
                    BorderColor = UiTheme.BorderLight,
                    FillColor = Color.White
                };
                var btnM = MkQtyBtn("−"); btnM.Location = new Point(8, 8);
                var lblQ = new Label
                {
                    Text = item.Cantidad.ToString(),
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    ForeColor = UiTheme.TextPrimary,
                    Size = new Size(40, 20),
                    Location = new Point((colQtyW - 40) / 2, 8),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                var btnP = MkQtyBtn("+"); btnP.Location = new Point(colQtyW - 24, 8);
                pnlQty.Controls.AddRange([btnM, lblQ, btnP]);

                var ci = item;
                btnM.Click += (s, e) => { if (ci.Cantidad > 1) { ci.Cantidad--; _carrito.ResetBindings(); } else _carrito.Remove(ci); };
                btnP.Click += (s, e) => { ci.Cantidad++; _carrito.ResetBindings(); };

                // Precio (subtotal)
                var lblPrecio = new Label
                {
                    Text = $"${item.Subtotal:N0}",
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = UiTheme.TextPrimary,
                    Location = new Point(priceX, (filaH - 24) / 2),
                    Size = new Size(colPriceW, 24),
                    TextAlign = ContentAlignment.MiddleRight,
                    Anchor = AnchorStyles.Top | AnchorStyles.Right
                };

                // Botón eliminar (× rojo)
                var btnDel = new Guna2Button
                {
                    Text = "×",
                    Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                    FillColor = Color.White,
                    ForeColor = Color.FromArgb(220, 38, 38),
                    Size = new Size(colDelW, 36),
                    Location = new Point(delX, (filaH - 36) / 2),
                    BorderRadius = 6,
                    BorderThickness = 1,
                    BorderColor = Color.FromArgb(252, 165, 165),
                    Cursor = Cursors.Hand,
                    Anchor = AnchorStyles.Top | AnchorStyles.Right
                };
                btnDel.HoverState.FillColor = Color.FromArgb(254, 226, 226);
                btnDel.HoverState.ForeColor = Color.FromArgb(185, 28, 28);
                btnDel.HoverState.BorderColor = Color.FromArgb(252, 165, 165);
                btnDel.Click += (s, e) => _carrito.Remove(ci);

                fila.Controls.AddRange([badge, lblNombre, pnlQty, lblPrecio, btnDel]);
                flpCarrito.Controls.Add(fila);
            }

            flpCarrito.ResumeLayout();
            ActualizarResumen();
        }

        private static Label MkQtyBtn(string text) => new Label
        {
            Text = text,
            Font = new Font("Segoe UI", 12F),
            ForeColor = Color.Gray,
            AutoSize = true,
            Cursor = Cursors.Hand,
            Padding = new Padding(0)
        };

        // ═════════════════════════════════════════════════════════════════════
        // Sección 3 — Lógica de pago
        // ═════════════════════════════════════════════════════════════════════

        private decimal GetSubtotal() => _carrito.Sum(x => x.Subtotal);
        private decimal GetDescPct() => decimal.TryParse(_txtDescuento?.Text, out decimal d) ? Math.Min(Math.Max(d, 0), 100) : 0m;
        private decimal GetTotal() => Math.Round(GetSubtotal() * (1 - GetDescPct() / 100m) + _deudaAnterior);
        private decimal GetPagado() => _txtPorMetodo.Values.Sum(t => decimal.TryParse(t.Text.Trim(), out decimal m) ? m : 0);

        private void ActualizarResumen()
        {
            if (_lblSubtotal == null) return;

            decimal sub = GetSubtotal();
            decimal pct = GetDescPct();
            decimal total = GetTotal();

            _lblSubtotal.Text = $"${sub:N0}";
            _lblDescuentoVal!.Text = pct > 0 ? $"-{pct:N0}%" : "$0";

            bool tieneDeuda = _deudaAnterior > 0;
            _lblDeudaLbl!.Visible = tieneDeuda;
            _lblDeudaVal!.Visible = tieneDeuda;
            if (tieneDeuda) _lblDeudaVal.Text = $"${_deudaAnterior:N0}";

            _lblTotal!.Text = $"${total:N0}";

            ActualizarPanelPagos();
        }

        private void ActualizarPanelPagos()
        {
            flpPagos.Controls.Clear();
            _txtPorMetodo.Clear();
            _cuotasPorMetodo.Clear();
            _entidadBancariaPorMetodo.Clear();
            _nroTransaccionPorMetodo.Clear();
            _refTransferPorMetodo.Clear();
            _lblCuotaUnitariaPorMetodo.Clear();

            var activos = MetodosSeleccionados();
            int altoPagos = activos.Sum(a => AltoPanelMetodo(a.Key));
            flpPagos.Height = altoPagos;
            if (_tblPagoLayout != null && _rowPagos >= 0)
                _tblPagoLayout.RowStyles[_rowPagos].Height = altoPagos;
            if (activos.Count == 0) { ActualizarBtnCobrar(); return; }

            decimal total = GetTotal();
            decimal yaCargado = 0;

            foreach (var (metodo, _) in activos)
            {
                decimal sugerido = activos.Count == 1 ? total : Math.Max(0, total - yaCargado);

                Panel fila = metodo switch
                {
                    SalePaymentMethod.Efectivo => BuildPanelEfectivo(metodo, sugerido),
                    SalePaymentMethod.TarjetaDebito => BuildPanelTarjeta(metodo, sugerido),
                    SalePaymentMethod.Transferencia => BuildPanelTransferencia(metodo, sugerido),
                    SalePaymentMethod.TarjetaCredito => BuildPanelTarjeta(metodo, sugerido),
                    _ => BuildPanelEfectivo(metodo, sugerido)
                };

                if (_txtPorMetodo.TryGetValue(metodo, out var txt))
                    yaCargado += decimal.TryParse(txt.Text.Trim(), out decimal mv) ? mv : 0;

                flpPagos.Controls.Add(fila);
            }

            // Foco automático cuando hay un solo método activo (caso feliz)
            if (activos.Count == 1 && _txtPorMetodo.Count == 1)
            {
                var t = _txtPorMetodo.Values.First();
                t.Focus();
                t.SelectAll();
            }

            ActualizarBtnCobrar();
        }

        private static int AltoPanelMetodo(string metodo) => metodo switch
        {
            SalePaymentMethod.Efectivo => 72,
            SalePaymentMethod.TarjetaDebito => 260,
            SalePaymentMethod.Transferencia => 284,
            SalePaymentMethod.TarjetaCredito => 260,
            _ => 72
        };

        // Display label en title case para mostrar bonito en los paneles
        private static string MetodoDisplay(string metodo) => metodo switch
        {
            SalePaymentMethod.Efectivo => "Efectivo",
            SalePaymentMethod.TarjetaDebito => "Débito",
            SalePaymentMethod.Transferencia => "Transferencia",
            SalePaymentMethod.TarjetaCredito => "Crédito",
            _ => metodo
        };

        // Helper compartido — botón × para cerrar/quitar un método
        private Guna2Button MkBtnCerrar(string metodo, int filaW)
        {
            var btnX = new Guna2Button
            {
                Text = "×",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.Black,
                FillColor = Color.White,
                BorderColor = UiTheme.BorderLight,
                BorderThickness = 1,
                BorderRadius = 10,
                Size = new Size(50, 42),
                Location = new Point(filaW - 62, 10),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            string cap = metodo;
            btnX.Click += (_, __) => { MetodosButtons()[cap].Checked = false; ActualizarPanelPagos(); };
            return btnX;
        }

        // ── Builder: Efectivo (simple — solo monto) ─────────────────────────
        private Panel BuildPanelEfectivo(string metodo, decimal sugerido)
        {
            int filaW = flpPagos.ClientSize.Width;
            var fila = new Panel
            {
                Height = 72,
                Width = filaW,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 0, 0, 6)
            };
            var box = new Guna2Panel
            {
                Size = new Size(filaW, 62),
                Location = new Point(0, 0),
                FillColor = Color.FromArgb(250, 249, 244),
                BorderColor = UiTheme.BorderLight,
                BorderThickness = 1,
                BorderRadius = 10
            };
            var lblM = new Label
            {
                Text = MetodoDisplay(metodo),
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = UiTheme.TextSecondary,
                Location = new Point(16, 20),
                AutoSize = true
            };
            var txtM = new Guna2TextBox
            {
                Size = new Size(Math.Max(120, filaW - 190), 42),
                BorderRadius = 8,
                TextAlign = HorizontalAlignment.Right,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Location = new Point(104, 10),
                Text = sugerido.ToString("F0")
            };
            txtM.TextChanged += (_, __) => ActualizarBtnCobrar();

            var btnX = MkBtnCerrar(metodo, filaW);

            _txtPorMetodo[metodo] = txtM;
            box.Controls.AddRange([lblM, txtM, btnX]);
            fila.Controls.Add(box);
            return fila;
        }

        // ── Builder: Tarjeta (Débito o Crédito) ────────────────────────────
        // Layout: monto arriba, luego cuotas, entidad bancaria y número de transacción.
        // Estos 3 datos vienen del ticket de la posnet y se guardan en SalePayment.
        private Panel BuildPanelTarjeta(string metodo, decimal sugerido)
        {
            int filaW = flpPagos.ClientSize.Width;
            var fila = new Panel
            {
                Height = 260,
                Width = filaW,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 0, 0, 6)
            };
            var box = new Guna2Panel
            {
                Size = new Size(filaW, 250),
                Location = new Point(0, 0),
                FillColor = Color.FromArgb(250, 249, 244),
                BorderColor = UiTheme.BorderLight,
                BorderThickness = 1,
                BorderRadius = 10
            };

            // Header: label + monto + ×
            var lblM = new Label
            {
                Text = MetodoDisplay(metodo),
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = UiTheme.TextSecondary,
                Location = new Point(16, 20),
                AutoSize = true
            };
            var txtM = new Guna2TextBox
            {
                Size = new Size(Math.Max(120, filaW - 190), 42),
                BorderRadius = 8,
                TextAlign = HorizontalAlignment.Right,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Location = new Point(104, 10),
                Text = sugerido.ToString("F0")
            };
            var btnX = MkBtnCerrar(metodo, filaW);

            // Sección cuotas
            var lblCuotasTitle = new Label
            {
                Text = "Cuotas",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = UiTheme.TextSecondary,
                Location = new Point(16, 72),
                AutoSize = true
            };
            var cmbCuotas = new Guna2ComboBox
            {
                Size = new Size(120, 32),
                Location = new Point(80, 64),
                BorderRadius = 8,
                Font = new Font("Segoe UI", 9F),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbCuotas.Items.AddRange(new object[] { "1 cuota", "3 cuotas", "6 cuotas", "9 cuotas", "12 cuotas", "18 cuotas" });
            cmbCuotas.SelectedIndex = 0;

            var lblCuotaUnit = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = UiTheme.TextPrimary,
                Location = new Point(212, 72),
                AutoSize = true,
                Visible = false
            };

            void RefrescarCuotaLabel()
            {
                string sel = cmbCuotas.SelectedItem?.ToString() ?? "1 cuota";
                int cuotas = int.TryParse(sel.Split(' ')[0], out int c) ? c : 1;
                decimal monto = decimal.TryParse(txtM.Text.Trim(), out decimal m) ? m : 0;
                if (cuotas <= 1 || monto <= 0)
                {
                    lblCuotaUnit.Visible = false;
                }
                else
                {
                    decimal porCuota = Math.Round(monto / cuotas);
                    lblCuotaUnit.Text = $"${porCuota:N0}/cuota";
                    lblCuotaUnit.Visible = true;
                }
            }

            txtM.TextChanged += (_, __) => { RefrescarCuotaLabel(); ActualizarBtnCobrar(); };
            cmbCuotas.SelectedIndexChanged += (_, __) => RefrescarCuotaLabel();

            // Sección entidad bancaria
            var lblEntidad = new Label
            {
                Text = "Entidad bancaria",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = UiTheme.TextSecondary,
                Location = new Point(16, 116),
                AutoSize = true
            };
            var txtEntidad = new Guna2TextBox
            {
                Size = new Size(Math.Max(120, filaW - 32), 36),
                BorderRadius = 8,
                Font = new Font("Segoe UI", 10F),
                Location = new Point(16, 136),
                MaxLength = 150,
                PlaceholderText = "Ej: Banco Galicia"
            };

            // Sección número de transacción
            var lblNroTrans = new Label
            {
                Text = "N° de transacción",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = UiTheme.TextSecondary,
                Location = new Point(16, 180),
                AutoSize = true
            };
            var txtNroTrans = new Guna2TextBox
            {
                Size = new Size(Math.Max(120, filaW - 32), 36),
                BorderRadius = 8,
                Font = new Font("Segoe UI", 10F),
                Location = new Point(16, 200),
                MaxLength = 100,
                PlaceholderText = "Ticket de la posnet"
            };

            _txtPorMetodo[metodo] = txtM;
            _cuotasPorMetodo[metodo] = cmbCuotas;
            _lblCuotaUnitariaPorMetodo[metodo] = lblCuotaUnit;
            _entidadBancariaPorMetodo[metodo] = txtEntidad;
            _nroTransaccionPorMetodo[metodo] = txtNroTrans;

            box.Controls.AddRange([lblM, txtM, btnX,
                                   lblCuotasTitle, cmbCuotas, lblCuotaUnit,
                                   lblEntidad, txtEntidad,
                                   lblNroTrans, txtNroTrans]);
            fila.Controls.Add(box);
            return fila;
        }

        // ── Builder: Transferencia (monto + datos del salón + QR) ───────────
        private Panel BuildPanelTransferencia(string metodo, decimal sugerido)
        {
            int filaW = flpPagos.ClientSize.Width;
            var fila = new Panel
            {
                Height = 284,
                Width = filaW,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 0, 0, 6)
            };
            var box = new Guna2Panel
            {
                Size = new Size(filaW, 274),
                Location = new Point(0, 0),
                FillColor = Color.FromArgb(250, 249, 244),
                BorderColor = UiTheme.BorderLight,
                BorderThickness = 1,
                BorderRadius = 10
            };

            // Header: label + monto + ×
            var lblM = new Label
            {
                Text = MetodoDisplay(metodo),
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = UiTheme.TextSecondary,
                Location = new Point(16, 20),
                AutoSize = true
            };
            var txtM = new Guna2TextBox
            {
                Size = new Size(Math.Max(120, filaW - 240), 42),
                BorderRadius = 8,
                TextAlign = HorizontalAlignment.Right,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Location = new Point(160, 10),
                Text = sugerido.ToString("F0")
            };
            txtM.TextChanged += (_, __) => ActualizarBtnCobrar();
            var btnX = MkBtnCerrar(metodo, filaW);

            _txtPorMetodo[metodo] = txtM;
            box.Controls.AddRange([lblM, txtM, btnX]);

            // Leer config del salón
            var cfg = ConfigManager.Load();
            bool hayConfig = !string.IsNullOrWhiteSpace(cfg.TransferTitular)
                          || !string.IsNullOrWhiteSpace(cfg.TransferAlias)
                          || !string.IsNullOrWhiteSpace(cfg.TransferCBU);

            if (!hayConfig)
            {
                // Warning único centrado
                var lblWarn = new Label
                {
                    Text = "⚠ Configurá los datos de transferencia en Ajustes.",
                    Font = new Font("Segoe UI", 9.5F),
                    ForeColor = Color.FromArgb(180, 80, 0),
                    Location = new Point(16, 100),
                    AutoSize = true
                };
                box.Controls.Add(lblWarn);
            }
            else
            {
                // Sección datos (izquierda) + QR (derecha)
                int dataX = 16;

                var lblTitTit = new Label { Text = "TITULAR", Font = new Font("Segoe UI", 7.5F, FontStyle.Bold), ForeColor = UiTheme.TextSecondary, Location = new Point(dataX, 70), AutoSize = true };
                var lblTitVal = new Label { Text = cfg.TransferTitular, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = UiTheme.TextPrimary, Location = new Point(dataX, 86), AutoSize = true };

                var lblAliTit = new Label { Text = "ALIAS", Font = new Font("Segoe UI", 7.5F, FontStyle.Bold), ForeColor = UiTheme.TextSecondary, Location = new Point(dataX, 114), AutoSize = true };
                var lblAliVal = new Label { Text = cfg.TransferAlias, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = UiTheme.TextPrimary, Location = new Point(dataX, 130), AutoSize = true };

                var lblCbuTit = new Label { Text = "CBU", Font = new Font("Segoe UI", 7.5F, FontStyle.Bold), ForeColor = UiTheme.TextSecondary, Location = new Point(dataX, 158), AutoSize = true };
                var lblCbuVal = new Label { Text = cfg.TransferCBU, Font = new Font("Consolas", 9.5F, FontStyle.Bold), ForeColor = UiTheme.TextPrimary, Location = new Point(dataX, 174), AutoSize = true };

                // QR dinámico (derecha) — codifica alias + monto en texto plano
                int qrSize = 80;
                int qrX = filaW - qrSize - 16;
                var lblQrTit = new Label
                {
                    Text = "QR",
                    Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                    ForeColor = UiTheme.TextSecondary,
                    Location = new Point(qrX, 70),
                    AutoSize = true
                };
                var picQr = new PictureBox
                {
                    Size = new Size(qrSize, qrSize),
                    Location = new Point(qrX, 86),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BorderStyle = BorderStyle.FixedSingle,
                    BackColor = Color.White
                };

                void RegenerarQr()
                {
                    decimal monto = decimal.TryParse(txtM.Text.Trim(), out decimal mv) ? mv : 0m;
                    var nueva = GenerarQrTransferencia(cfg.TransferAlias, monto);
                    var anterior = picQr.Image;
                    picQr.Image = nueva;
                    anterior?.Dispose();
                }

                txtM.TextChanged += (_, __) => RegenerarQr();
                RegenerarQr();

                box.Controls.AddRange([lblTitTit, lblTitVal, lblAliTit, lblAliVal, lblCbuTit, lblCbuVal, lblQrTit, picQr]);
            }

            fila.Controls.Add(box);
            return fila;
        }

        // ── Captura de extras al cobrar (Installments / EntidadBancaria / NumeroTransaccion / TransferReference) ─
        private SalePayment BuildSalePayment(string metodo, decimal monto)
        {
            var sp = new SalePayment
            {
                PaymentDate = DateTime.Now,
                Amount = monto,
                PaymentMethod = metodo
            };

            // Installments (Débito y Crédito, solo si > 1)
            if (_cuotasPorMetodo.TryGetValue(metodo, out var cmbCuo))
            {
                string sel = cmbCuo.SelectedItem?.ToString() ?? "1 cuota";
                if (int.TryParse(sel.Split(' ')[0], out int cuotas) && cuotas > 1)
                    sp.Installments = cuotas;
            }

            // EntidadBancaria (Débito y Crédito)
            if (_entidadBancariaPorMetodo.TryGetValue(metodo, out var txtEnt))
            {
                string ent = txtEnt.Text?.Trim() ?? "";
                if (ent.Length > 0) sp.EntidadBancaria = ent;
            }

            // NumeroTransaccion (Débito y Crédito)
            if (_nroTransaccionPorMetodo.TryGetValue(metodo, out var txtNro))
            {
                string nro = txtNro.Text?.Trim() ?? "";
                if (nro.Length > 0) sp.NumeroTransaccion = nro;
            }

            // TransferReference (Transferencia — actualmente sin input, queda null)
            if (_refTransferPorMetodo.TryGetValue(metodo, out var txtRef))
            {
                string r = txtRef.Text?.Trim() ?? "";
                if (r.Length > 0) sp.TransferReference = r;
            }

            return sp;
        }

        // Genera un QR con texto plano: "Alias: X" (+ "Monto: $Y" si monto > 0)
        private static Bitmap GenerarQrTransferencia(string alias, decimal monto)
        {
            string contenido = $"Alias: {alias}";
            if (monto > 0) contenido += $"\nMonto: ${monto:N0}";

            using var qrGen = new QRCodeGenerator();
            using var qrData = qrGen.CreateQrCode(contenido, QRCodeGenerator.ECCLevel.Q);
            using var qr = new QRCode(qrData);
            return qr.GetGraphic(4);
        }

        private void ActualizarBtnCobrar()
        {
            decimal total = GetTotal();
            decimal pagado = GetPagado();
            decimal diff = pagado - total;
            bool esAbono = _chkAbono?.Checked == true;
            bool hayPagos = _txtPorMetodo.Count > 0;

            // Helper para botón blanco con texto oscuro
            void SetBtnPrimary(string txt)
            {
                btnCobrar.Text = txt;
                UiButtonStyles.Apply(btnCobrar, UiButtonKind.Primary);
            }

            // Consumo interno
            if (_esVentaInterna)
            {
                SetBtnPrimary("REGISTRAR USO INTERNO");
                OcultarSaldoBar();
                MostrarAbonoWarn(false);
                return;
            }

            // Sin métodos de pago seleccionados
            if (!hayPagos)
            {
                SetBtnPrimary($"COBRAR · ${total:N0}");
                if (total == 0) UiButtonStyles.ApplyDisabled(btnCobrar);
                OcultarSaldoBar();
                MostrarAbonoWarn(false);
                return;
            }

            // Abono parcial: pagado < total y checkbox activo
            if (esAbono && pagado > 0 && pagado < total)
            {
                MostrarSaldoBar($"Abono parcial", $"${pagado:N0}", Color.FromArgb(254, 242, 242), Color.FromArgb(194, 65, 12), Color.FromArgb(253, 186, 116));
                btnCobrar.Text = $"REGISTRAR ABONO · ${pagado:N0}";
                UiButtonStyles.Apply(btnCobrar, UiButtonKind.Success);
                MostrarAbonoWarn(true);
                return;
            }

            // Monto exacto (diff en ±0.01)
            if (Math.Abs(diff) <= 0.01m)
            {
                MostrarSaldoBar("✓ Monto exacto — pago completo", $"${total:N0}", Color.FromArgb(240, 253, 244), Color.FromArgb(21, 128, 61), Color.FromArgb(134, 239, 172));
                SetBtnPrimary($"COBRAR · ${total:N0}");
                MostrarAbonoWarn(false);
                return;
            }

            // Excedente (vuelto)
            if (diff > 0.01m)
            {
                MostrarSaldoBar($"Vuelto a entregar", $"${diff:N0}", Color.FromArgb(240, 253, 244), Color.FromArgb(21, 128, 61), Color.FromArgb(134, 239, 172));
                SetBtnPrimary($"COBRAR · ${total:N0}");
                MostrarAbonoWarn(false);
                return;
            }

            // Faltante (diff < 0)
            MostrarSaldoBar($"Faltante", $"${Math.Abs(diff):N0}", Color.FromArgb(254, 242, 242), Color.FromArgb(194, 65, 12), Color.FromArgb(253, 186, 116));
            SetBtnPrimary($"COBRAR · ${total:N0}");
            UiButtonStyles.ApplyDisabled(btnCobrar);
            MostrarAbonoWarn(false);
        }

        private void MostrarSaldoBar(string textLeft, string textRight, Color bg, Color fg, Color borderColor)
        {
            if (_lblSaldoBar == null) return;
            _lblSaldoBar.Text = $"{textLeft}     {textRight}";
            _lblSaldoBar.BackColor = bg;
            _lblSaldoBar.ForeColor = fg;
            _lblSaldoBar.Visible = true;
            if (_tblPagoLayout != null && _rowSaldoBar >= 0)
                _tblPagoLayout.RowStyles[_rowSaldoBar].Height = 70;
        }

        private void OcultarSaldoBar()
        {
            if (_lblSaldoBar != null) _lblSaldoBar.Visible = false;
            if (_tblPagoLayout != null && _rowSaldoBar >= 0)
                _tblPagoLayout.RowStyles[_rowSaldoBar].Height = 0;
        }

        private void MostrarAbonoWarn(bool visible)
        {
            if (_lblAbonoWarn != null) _lblAbonoWarn.Visible = visible;
            if (_tblPagoLayout != null && _rowAbonoWarn >= 0)
                _tblPagoLayout.RowStyles[_rowAbonoWarn].Height = visible ? 70 : 0;
        }

        private List<KeyValuePair<string, Guna2Button>> MetodosSeleccionados() =>
            MetodosButtons().Where(kv => kv.Value.Checked).ToList();

        private Dictionary<string, Guna2Button> MetodosButtons() => new()
        {
            [SalePaymentMethod.Efectivo] = btnEfectivo,
            [SalePaymentMethod.TarjetaDebito] = btnDebito,
            [SalePaymentMethod.Transferencia] = btnTransferencia,
            [SalePaymentMethod.TarjetaCredito] = btnCredito
        };

        // ═════════════════════════════════════════════════════════════════════
        // Sección 4 — Cobro final
        // ═════════════════════════════════════════════════════════════════════

        private async void BtnCobrar_Click(object? sender, EventArgs e)
        {
            if (_carrito.Count == 0 && _deudaAnterior == 0)
            { MessageBox.Show("El carrito está vacío.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            decimal total = GetTotal();
            decimal pagado = GetPagado();
            bool esAbono = _chkAbono?.Checked == true;

            // ── Validar cliente ───────────────────────────────────────────────
            // Regla: los SERVICIOS requieren cliente identificado (se prestan a alguien).
            // Los PRODUCTOS pueden venderse sin cliente (venta al mostrador / consumidor final).
            if (_clienteSeleccionado == null && total > 0)
            {
                bool tieneServicios = _carrito.Any(c => c.ServiceId.HasValue && c.ServiceId.Value > 0);
                if (tieneServicios)
                {
                    MessageBox.Show("Los servicios requieren un cliente. Seleccioná uno antes de cobrar.",
                        "Cliente requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtBuscarCliente.Focus();
                    return;
                }
                // Solo productos → se permite venta sin cliente (queda como "Consumidor Final").
            }

            // ── Consumo interno ───────────────────────────────────────────────
            if (_esVentaInterna)
            {
                btnCobrar.Enabled = false;
                try
                {
                    // Status lo determina ProcesarVentaAsync (calcula PAGADO/PENDIENTE al final); no lo seteamos acá.
                    var saleInt = new Sale { ClientId = null, SaleDate = DateTime.Now, TotalAmount = 0, UserId = _userId, AmountPaid = 0, IsInternalSale = true, PaymentMethod = "INTERNO" };
                    var detailsInt = _carrito.Select(c => new SaleDetail { ProductId = c.ProductId, ServiceId = c.ServiceId, Quantity = c.Cantidad, UnitPrice = c.PrecioUnitario, SubTotal = c.Subtotal, ItemName = c.Descripcion }).ToList();
                    await _ventaService.ProcesarVentaAsync(saleInt, detailsInt, new(), new(), esAdmin: SesionActual.Usuario.RoleId == RolIds.AdministradorGeneral);
                    MessageBox.Show("✓ Consumo interno registrado. Stock actualizado.", "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarFormulario();
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                finally { btnCobrar.Enabled = true; }
                return;
            }

            // ── Construir lista de pagos ──────────────────────────────────────
            var payments = new List<SalePayment>();
            if (_txtPorMetodo.Count > 0)
            {
                foreach (var (metodo, txt) in _txtPorMetodo)
                {
                    if (!decimal.TryParse(txt.Text.Trim(), out decimal m) || m <= 0)
                    { MessageBox.Show($"Monto inválido para '{metodo}'.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                    payments.Add(BuildSalePayment(metodo, m));
                }
            }
            else
            {
                payments.Add(new SalePayment { PaymentDate = DateTime.Now, Amount = total, PaymentMethod = SalePaymentMethod.Efectivo });
                pagado = total;
            }

            decimal montoPagado = payments.Sum(p => p.Amount);

            // Faltante sin abono → bloquear
            if (!esAbono && montoPagado < total - 0.01m && _txtPorMetodo.Count > 0)
            { MessageBox.Show("El monto ingresado es menor al total. Completá el pago o activá 'Registrar como abono'.", "Pago incompleto", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            // ── Límite de compras del cliente ─────────────────────────────────
            // Solo bloquea si esta venta deja SALDO pendiente y (deuda actual + saldo)
            // supera el CreditLimit del cliente. Si paga el 100%, no aplica.
            if (_clienteSeleccionado != null && _clienteSeleccionado.CreditLimit.HasValue)
            {
                decimal saldoNuevaVenta = Math.Max(0m, total - montoPagado);
                if (saldoNuevaVenta > 0.01m)
                {
                    decimal deudaProyectada = _deudaAnterior + saldoNuevaVenta;
                    decimal limite = _clienteSeleccionado.CreditLimit.Value;
                    if (deudaProyectada > limite)
                    {
                        MessageBox.Show(
                            $"Esta venta supera el límite de compras del cliente " +
                            $"(deuda actual: ${_deudaAnterior:N0}, límite: ${limite:N0}). " +
                            $"El cliente debe abonar antes de continuar.",
                            "Límite de compras excedido",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }

            // ── Auto-abono a deudas viejas ────────────────────────────────────
            // Si el usuario paga el 100% del total (incluida la deuda anterior) y hay
            // ventas pendientes del cliente, distribuir el excedente sobre esas ventas
            // (FIFO). La lógica de aplicar el pago vive en VentaService.ProcesarVentaAsync
            // (busca SaleDetail con OriginalSaleId y registra un SalePayment en la venta
            // vieja). Restricción de seguridad contable: SOLO si paga el 100% — con abono
            // parcial no se distribuye para no registrar más dinero que el cobrado.
            var abonosDeuda = new List<SaleDetail>();
            decimal totalDeudaDistribuida = 0m;
            decimal deudaNoDistribuible = 0m;
            bool pagaTodoElTotal = montoPagado >= total - 0.01m;

            if (_clienteSeleccionado != null && _deudaAnterior > 0.01m && pagaTodoElTotal)
            {
                var ventasPendientes = _ventaService.ObtenerPorCliente(_clienteSeleccionado.ClientId)
                    .Where(v => !string.Equals(v.Status, SaleStatus.Pagado, StringComparison.OrdinalIgnoreCase)
                             && !string.Equals(v.Status, SaleStatus.Anulada, StringComparison.OrdinalIgnoreCase))
                    .Where(v => v.SaleDate.HasValue)
                    .OrderBy(v => v.SaleDate)
                    .ToList();

                decimal disponible = _deudaAnterior;
                foreach (var vieja in ventasPendientes)
                {
                    if (disponible <= 0.01m) break;
                    decimal saldo = vieja.TotalAmount - (vieja.AmountPaid ?? 0m);
                    if (saldo <= 0.01m) continue;
                    decimal aplicar = Math.Min(disponible, saldo);
                    abonosDeuda.Add(new SaleDetail
                    {
                        OriginalSaleId = vieja.SaleId,
                        ItemName = $"Pago deuda venta {vieja.NumeroVenta ?? $"#{vieja.SaleId}"}",
                        Quantity = 1,
                        UnitPrice = aplicar,
                        SubTotal = aplicar
                    });
                    totalDeudaDistribuida += aplicar;
                    disponible -= aplicar;
                }
                deudaNoDistribuible = disponible; // reservas u otros que no se pueden abonar

                // Confirmación visible antes de cobrar (resguardo contable pedido por negocio)
                if (abonosDeuda.Count > 0)
                {
                    string msg = $"Se van a saldar {abonosDeuda.Count} venta(s) anterior(es) por ${totalDeudaDistribuida:N0}.\n" +
                                 $"Total a cobrar hoy: ${montoPagado:N0}.\n";
                    if (deudaNoDistribuible > 0.01m)
                    {
                        msg += $"\nAtención: ${deudaNoDistribuible:N0} corresponden a reservas pendientes que deben cobrarse por separado (no se saldan con este cobro).\n";
                    }
                    msg += "\n¿Confirmar?";

                    var res = MessageBox.Show(msg, "Confirmar auto-abono a deudas",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (res != DialogResult.Yes) return;
                }
            }

            btnCobrar.Enabled = false;
            try
            {
                decimal sub = GetSubtotal();
                decimal pct = GetDescPct();
                decimal totalSinDeuda = Math.Round(sub * (1 - pct / 100m));
                string primerMetodo = payments.FirstOrDefault()?.PaymentMethod ?? "EFECTIVO";

                // TotalAmount de la venta nueva = carrito + abonos distribuidos.
                // Los pagos (SalePayment) del cliente cubren este total. El service
                // registrará por separado los SalePayment sobre las ventas viejas
                // según los SaleDetail con OriginalSaleId.
                decimal totalVenta = totalSinDeuda + totalDeudaDistribuida;

                var sale = new Sale
                {
                    ClientId = _clienteSeleccionado?.ClientId,
                    SaleDate = DateTime.Now,
                    TotalAmount = totalVenta,
                    UserId = _userId,
                    AmountPaid = montoPagado,
                    // Status lo determina ProcesarVentaAsync (PAGADO/PENDIENTE); no lo seteamos acá
                    // (antes escribía "Pagado"/"Pago Parcial", valores no canónicos que se pisaban igual).
                    PaymentMethod = primerMetodo
                };

                var details = _carrito.Select(c => new SaleDetail
                {
                    ProductId = c.ProductId,
                    ServiceId = c.ServiceId,
                    Quantity = c.Cantidad,
                    UnitPrice = c.PrecioUnitario,
                    SubTotal = c.Subtotal,
                    ItemName = c.Descripcion
                }).Concat(abonosDeuda).ToList();

                var reservasIds = _carrito
                    .Where(x => x.ReservaOrigenId.HasValue)
                    .Select(x => x.ReservaOrigenId!.Value)
                    .Concat(_reservaId.HasValue ? new[] { _reservaId.Value } : Array.Empty<int>())
                    .Distinct().ToList();

                await _ventaService.ProcesarVentaAsync(sale, details, payments, reservasIds,
                    esAdmin: SesionActual.Usuario.RoleId == RolIds.AdministradorGeneral);

                string? rutaTicket = null;
                try
                {
                    var venta = _ventaService.ObtenerVentaPorId(sale.SaleId);
                    if (venta != null)
                    {
                        rutaTicket = _ticketService.GenerarTicketPDF(venta);
                        _ventaService.ActualizarRutaTicket(sale.SaleId, rutaTicket);
                    }
                }
                catch { }

                string msg = montoPagado >= total
                    ? "✓ Venta registrada."
                    : $"✓ Abono registrado. Saldo pendiente: ${total - montoPagado:N0}";

                var ok = MessageBox.Show(msg + "\n\n¿Imprimir comprobante?", "Cobro exitoso",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (ok == DialogResult.Yes && rutaTicket != null)
                    try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = rutaTicket, UseShellExecute = true }); } catch { }

                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al procesar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCobrar.Enabled = true;
            }
        }

        // ═════════════════════════════════════════════════════════════════════
        // Helpers
        // ═════════════════════════════════════════════════════════════════════

        private void LimpiarFormulario()
        {
            _reservaId = null;
            _esVentaInterna = false;
            _clienteSeleccionado = null;
            _deudaAnterior = 0m;
            _carrito.Clear();
            txtBuscarCliente.Text = "";
            if (_txtDescuento != null) _txtDescuento.Text = "";
            ActualizarClienteCard();
            flpPagos.Controls.Clear();
            _txtPorMetodo.Clear();
            btnEfectivo.Checked = false;
            btnDebito.Checked = false;
            btnTransferencia.Checked = false;
            btnCredito.Checked = false;
            btnTabInterno.Checked = false;
            if (_chkAbono != null) _chkAbono.Checked = false;
            ActualizarResumen();
        }

        private decimal ObtenerDeudaCliente(int clientId)
        {
            try
            {
                // Fuente única de deuda: cálculo real (ventas pendientes + reservas vencidas
                // sin pagar). La deuda se calcula del ledger, no de una columna almacenada
                // (que quedaría desincronizada).
                return _clienteService.ObtenerDeudaCliente(clientId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ObtenerDeudaCliente] Error clientId={clientId}: {ex.Message}");
                return 0;
            }
        }

        private async void ValidarCajaAbierta()
        {
            try
            {
                if (_userRole == UserRole.Profesional) return; // consumo interno no requiere caja
                var config = ConfigManager.Load();
                if (!config.RequiereCajaAbierta) return;

                // Busca caja del usuario, si no hay busca cualquiera del sistema
                var sesion = await _cashRegisterService.GetOpenSessionAsync(_userId)
                          ?? await _cashRegisterService.GetAnyOpenSessionAsync();

                // Hay caja abierta (propia o del sistema) — puede continuar
                if (sesion != null) return;

                // No hay ninguna caja abierta en el sistema
                var r = MessageBox.Show(
                    "Para vender necesitás la caja abierta.\n\n¿Abrirla ahora?",
                    "Caja cerrada", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (r == DialogResult.Yes)
                {
                    using var frmAbrirCaja = new frmAbrirCaja(_cashRegisterService, _userId);
                    if (ModalHelper.ShowDimmed(this, frmAbrirCaja) != DialogResult.OK)
                    {
                        MessageBox.Show("No se puede continuar con la caja cerrada.", "Cancelado",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        this.Close();
                    }
                }
                else
                {
                    MessageBox.Show("No se puede continuar con la caja cerrada.", "Cancelado",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al validar caja: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ═════════════════════════════════════════════════════════════════════
        // API pública — llamado desde agenda
        // ═════════════════════════════════════════════════════════════════════

        public void CargarDesdeReserva(Reservation reserva)
        {
            _reservaId = reserva.ReservationId > 0 ? reserva.ReservationId : (int?)null;
            _carrito.Clear();

            if (reserva.ServiceId.HasValue)
            {
                var todos = _ventaService.BuscarProductosYServicios("");
                var item = todos.FirstOrDefault(x => x.Type == "Servicio" && x.Id == reserva.ServiceId.Value);
                if (item != null)
                {
                    _carrito.Add(new ItemCarritoViewModel
                    {
                        Id = reserva.ReservationId,
                        Tipo = "Servicio",
                        Descripcion = item.Name,
                        PrecioUnitario = reserva.AgreedPrice > 0 ? reserva.AgreedPrice : item.Price,
                        Cantidad = 1,
                        ServiceId = reserva.ServiceId,
                        ReservaOrigenId = reserva.ReservationId,
                        StockMaximo = 9999
                    });
                }
            }

            if (reserva.ClientId.HasValue)
            {
                try
                {
                    var c = _clienteService.ObtenerPorId(reserva.ClientId.Value);
                    if (c != null)
                    {
                        _clienteSeleccionado = c;
                        _settingCliente = true;
                        txtBuscarCliente.Text = $"{c.FirstName} {c.LastName}";
                        _settingCliente = false;
                        btnLimpiarCliente.Visible = true;
                        PosicionarFila(pnlClientSearch, txtBuscarCliente, null, btnLimpiarCliente);
                        _deudaAnterior = ObtenerDeudaCliente(c.ClientId);

                        ActualizarClienteCard();
                    }
                }
                catch { }
            }

            ActualizarResumen();
        }

        protected override Module GetCurrentModule() => Module.Ventas;

        protected override void ConfigureUIByPermissions()
        {
            base.ConfigureUIByPermissions();
            if (_userRole != UserRole.Profesional) return;

            // Profesional: solo puede registrar consumo interno (precio cero, sin cobro).
            _esVentaInterna = true;
            btnTabInterno.Checked = true;

            // Ocultar todo lo de cobro/pago.
            pnlMetodos.Visible = false;
            if (_chkAbono != null) _chkAbono.Visible = false;
            if (_txtDescuento != null) _txtDescuento.Visible = false;

            ActualizarResumen();
            ActualizarBtnCobrar();
        }
    }
}
