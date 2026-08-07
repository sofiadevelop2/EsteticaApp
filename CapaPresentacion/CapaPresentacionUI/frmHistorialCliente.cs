using CapaDeNegocio;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace CapaPresentacionUI
{
    public partial class frmHistorialCliente : Form

    {

        private readonly ClienteService     _clienteService;

        private readonly ReservationService _reservaService;

        private readonly VentaService       _ventaService;

        private readonly CapaDeNegocio.Services.ConsentimientoService _consentimientoService;

        private Guna2Button                 _btnDescargarConsentimiento = null!;



        private int    _clientId;

        private Client _clienteActual = null!;

        private int    _tabActiva     = 0;



        private Guna2DataGridView _dgvAtenciones  = null!;

        private Label             _lblDeudaBadge  = null!;

        private Label             _lblResumenDeuda = null!;

        private Panel             _pnlContentConsentimiento = null!;

        private Guna2TextBox      _txtAlergias = null!;

        private Guna2TextBox      _txtAntecedentes = null!;

        private Guna2TextBox      _txtFechaFirmaConsentimiento = null!;
        private Guna2TextBox      _txtNotasConsentimiento = null!;
        private Label             _lblFechaFirmaConsentimiento = null!;
        private Label             _lblNotasConsentimiento = null!;
        private Label             _lblComprobanteConsentimiento = null!;
        private Guna2Button       _btnGuardarConsentimiento = null!;
        private Guna2TextBox      _txtComprobanteConsentimiento = null!;
        private Guna2Button       _btnAdjuntarConsentimiento = null!;
        private Guna2Button       _btnVerConsentimiento = null!;
        private Guna2TextBox      _txtNuevaAlergia = null!;
        private Guna2TextBox      _txtNuevaCondicion = null!;
        private Label             _lblAlergiaBadge = null!;
        private Panel             _pnlFooter = null!;
        private Guna2Button       _btnFooterCancelar = null!;
        private Guna2Button       _btnFooterGuardar = null!;
        private Panel             _pnlFiltrosAtenciones = null!;
        private Label             _lblHintAlergias = null!;
        private Label             _lblHintCondiciones = null!;
        private Label             _lblContadorAntecedentes = null!;
        private Label             _lblContadorPreferencias = null!;
        private Panel?            _pnlDivisorFicha;
        private Guna2DateTimePicker _dtpDesdeAtenciones = null!;
        private Guna2DateTimePicker _dtpHastaAtenciones = null!;
        private Guna2Button       _chipTodos = null!;
        private Guna2Button       _chipPagadas = null!;
        private Guna2Button       _chipPendientes = null!;
        private string            _filtroEstado = "Todos";
        // Colores de severidad de alergias movidos a UiTheme.BadgeAllergy{Mild,Moderate,Severe}{Bg,Text}
        private static readonly Color ColorAlergiaBorder = Color.FromArgb(251, 146, 120);
        private static readonly Color ColorAlergiaClose  = Color.FromArgb(250, 232, 225);
        private static readonly Color ColorCondicionBg   = Color.FromArgb(239, 246, 255);
        private static readonly Color ColorCondicionText = Color.FromArgb(20, 83, 145);
        private static readonly Color ColorCondicionBorder = Color.FromArgb(147, 197, 253);
        private static readonly Color ColorCondicionClose  = Color.FromArgb(226, 239, 250);
        private static readonly CultureInfo _esAR = new("es-AR");
        public frmHistorialCliente(ClienteService cs, ReservationService rs, VentaService vs,
            CapaDeNegocio.Services.ConsentimientoService consentimientoService)
        {

            InitializeComponent();

            _clienteService = cs;

            _reservaService = rs;

            _ventaService   = vs;

            _consentimientoService = consentimientoService;



            btnCerrar.Click           += (_, _) => Close();

            btnGuardarFicha.Click     += BtnGuardarFicha_Click;

            btnAgregarAlergia.Click   += BtnAgregarAlergia_Click;

            btnAgregarCondicion.Click += BtnAgregarCondicion_Click;



            // 4-tab navigation

            btnTabActividad.Click    += (_, _) => CambiarTab(0); // Últimas atenciones

            btnTabHistorial.Click    += (_, _) => CambiarTab(1); // Pagos y deudas

            btnTabCuenta.Click       += (_, _) => CambiarTab(2); // Ficha médica

            btnTabFichaMedica.Click  += (_, _) => CambiarTab(3); // Consentimiento



            pnlHeader.MouseDown += (_, e) =>

            {

                if (e.Button == MouseButtons.Left)

                {

                    NativeMethods.ReleaseCapture();

                    NativeMethods.SendMessage(Handle, 0x112, 0xF012, 0);

                }

            };



            this.Paint += PaintFormBorder;

            AplicarDisenoReferencia();

            SeleccionarTabVisual(0);

        }



        // -- Layout setup ---------------------------------------------------------



        private void AplicarDisenoReferencia()

        {

            BackColor  = UiTheme.PageBackground;



            // -- Header " mismo diseño que modal de clientes --

            pnlHeader.FillColor   = UiTheme.CardWhite;

            pnlHeader.BorderColor = UiTheme.BorderLight;

            pnlHeader.BorderThickness = 1;



            lblNombreCliente.Font      = new Font(UiTheme.FontFamily, 16F, FontStyle.Bold);

            lblNombreCliente.ForeColor = UiTheme.TextPrimary;

            lblNombreCliente.Location  = new Point(28, 14);



            lblSubtitulo.Font      = new Font(UiTheme.FontFamily, 10F);

            lblSubtitulo.ForeColor = UiTheme.TextSecondary;

            lblSubtitulo.Location  = new Point(30, 64);



            // Badge deuda " rojo activo (paleta chips — estado activo permanente)

            _lblDeudaBadge = new Label

            {

                AutoSize  = false,

                Size      = new Size(168, 30),

                Font      = new Font(UiTheme.FontFamily, 9F, FontStyle.Bold),

                TextAlign = ContentAlignment.MiddleCenter,

                BackColor = UiTheme.ChipRedActive,

                ForeColor = Color.White,

                Visible   = false,

                Padding   = new Padding(8, 0, 8, 0)

            };

            // Visualmente eliminado: se mantiene la instancia para no tocar el flujo de deuda.



            // Badge alergias " amarillo activo (paleta chips — texto negro porque el fondo es claro)

            _lblAlergiaBadge = new Label

            {

                AutoSize  = false,

                Size      = new Size(130, 30),

                Font      = new Font(UiTheme.FontFamily, 9F, FontStyle.Bold),

                TextAlign = ContentAlignment.MiddleCenter,

                BackColor = UiTheme.ChipYellowActive,

                ForeColor = UiTheme.ChipBlackActive,

                Visible   = false,

                Text      = "Con Alergias",

                Padding   = new Padding(8, 0, 8, 0)

            };

            // Visualmente eliminado: se mantiene la instancia para no tocar el flujo de alergias.



            // Botón Cerrar original oculto " el cierre queda en el footer

            btnCerrar.Visible = false;



            // -- Tabs " mismo estilo que modal de clientes --

            pnlTabs.Height    = 54;

            pnlTabs.BackColor = UiTheme.CardWhite;

            pnlTabs.Padding   = new Padding(28, 0, 0, 0);



            btnTabActividad.Text   = "Últimas atenciones";

            btnTabHistorial.Text   = "Pagos y deudas";

            btnTabCuenta.Text      = "Ficha médica";

            btnTabFichaMedica.Text = "Consentimiento";

            btnTabFichaMedica.Visible = true;



            // Indicador de tab " línea inferior visible, se mueve por código

            pnlTabIndicator.BackColor = UiTheme.TextPrimary;

            pnlTabIndicator.Height    = 2;

            pnlTabIndicator.Visible   = true;

            pnlTabIndicator.BringToFront();



            // El contenido de actividad original queda oculto

            pnlContentActividad.Visible = false;



            // -- Tab 0: Últimas atenciones " DataGridView --

            flpHistorial.Visible = false;

            _dgvAtenciones = new Guna2DataGridView();

            ((System.ComponentModel.ISupportInitialize)_dgvAtenciones).BeginInit();

            _dgvAtenciones.Dock                = DockStyle.Fill;

            _dgvAtenciones.AutoGenerateColumns = false;

            _dgvAtenciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            DataGridViewStyler.ApplyModernStyle(_dgvAtenciones);

            _dgvAtenciones.Columns.Add(new DataGridViewTextBoxColumn

                { Name = "FechaAtencion", HeaderText = "FECHA",       DataPropertyName = "FechaAtencion", FillWeight = 90 });

            _dgvAtenciones.Columns.Add(new DataGridViewTextBoxColumn

                { Name = "Hora",          HeaderText = "HORA",        DataPropertyName = "Hora",          FillWeight = 60 });

            _dgvAtenciones.Columns.Add(new DataGridViewTextBoxColumn

                { Name = "Servicio",      HeaderText = "SERVICIO",    DataPropertyName = "Servicio",      FillWeight = 180 });

            _dgvAtenciones.Columns.Add(new DataGridViewTextBoxColumn

                { Name = "Profesional",   HeaderText = "PROFESIONAL", DataPropertyName = "Profesional",   FillWeight = 140 });

            _dgvAtenciones.Columns.Add(new DataGridViewTextBoxColumn

                { Name = "Duracion",      HeaderText = "Duracion",    DataPropertyName = "Duracion",      FillWeight = 80,

                  DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } });

            _dgvAtenciones.Columns.Add(new DataGridViewTextBoxColumn

                { Name = "Total",         HeaderText = "TOTAL",       DataPropertyName = "Total",         FillWeight = 90,

                  DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight } });

            _dgvAtenciones.Columns.Add(new DataGridViewTextBoxColumn

                { Name = "Estado",        HeaderText = "ESTADO",      DataPropertyName = "Estado",        FillWeight = 100,

                  DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } });

            _dgvAtenciones.CellFormatting += DgvAtenciones_CellFormatting;

            ((System.ComponentModel.ISupportInitialize)_dgvAtenciones).EndInit();

            pnlContentHistorial.Padding = new Padding(24, 16, 24, 16);

            CrearFiltrosAtenciones();

            pnlContentHistorial.Controls.Add(_dgvAtenciones);

            pnlContentHistorial.Controls.Add(_pnlFiltrosAtenciones);



            // -- Tab 1: Pagos y deudas " barra resumen --

            pnlSaldoCard.Visible      = true;

            pnlSaldoCard.Height       = 50;

            pnlSaldoCard.FillColor    = Color.FromArgb(249, 250, 251);

            pnlSaldoCard.BorderColor  = UiTheme.BorderLight;

            pnlSaldoCard.BorderRadius = 10;

            lblSaldoTitulo.Visible    = false;

            lblSaldoValor.Visible     = false;

            lblSaldoEstado.Visible    = false;

            _lblResumenDeuda = new Label

            {

                AutoSize  = true,

                Font      = new Font(UiTheme.FontFamily, 9.5F),

                ForeColor = UiTheme.TextSecondary,

                BackColor = Color.Transparent,

                Location  = new Point(16, 14)

            };

            pnlSaldoCard.Controls.Add(_lblResumenDeuda);



            dgvFinanciero.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;



            PrepararFichaMedicaReferencia();

            CrearPanelConsentimientoReferencia();

            CrearFooterAcciones();

            ReubicarFichaMedica();

            SizeChanged += (_, _) => ReubicarDisenoReferencia();

            // pnlHeader puede recibir su ancho real DESPUÉS del constructor — recolocar al resize evita
            // que los badges queden mal posicionados al abrir el modal por primera vez.
            pnlHeader.Resize += (_, _) => ReubicarDisenoReferencia();

            ReubicarDisenoReferencia();

        }



        /// <summary>

        /// Aplica aspecto de pill redondeado al label de badge dibujando

        /// el fondo con esquinas redondeadas mediante el evento Paint.

        /// </summary>

        private static void RenderizarBadgeRedondeado(Label lbl)

        {

            Color bg = lbl.BackColor;

            lbl.BackColor = Color.Transparent;

            lbl.Paint += (s, e) =>

            {

                using var path = new System.Drawing.Drawing2D.GraphicsPath();

                int r = 6;

                var rc = new Rectangle(0, 0, lbl.Width - 1, lbl.Height - 1);

                path.AddArc(rc.X, rc.Y, r * 2, r * 2, 180, 90);

                path.AddArc(rc.Right - r * 2, rc.Y, r * 2, r * 2, 270, 90);

                path.AddArc(rc.Right - r * 2, rc.Bottom - r * 2, r * 2, r * 2, 0, 90);

                path.AddArc(rc.X, rc.Bottom - r * 2, r * 2, r * 2, 90, 90);

                path.CloseFigure();

                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                using var brush = new SolidBrush(bg);

                e.Graphics.FillPath(brush, path);

                using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

                using var fnt = new Font(((Label)s!).Font, FontStyle.Bold);

                e.Graphics.DrawString(((Label)s).Text, fnt, new SolidBrush(((Label)s).ForeColor), new RectangleF(0, 0, ((Label)s).Width, ((Label)s).Height), sf);

            };

        }



        private void CrearFooterAcciones()

        {

            // -- Footer " mismo alto/estilo que modal de clientes --

            _pnlFooter = new Panel

            {

                Dock      = DockStyle.Bottom,

                Height    = 126,

                BackColor = UiTheme.GhostWhite,

                Padding   = new Padding(28, 27, 28, 27)

            };



            // Separador superior del footer

            // Sin línea divisoria — se quitó por pedido



            // Cancelar " outline ghost, texto secundario (igual al modal de clientes)

            _btnFooterCancelar = new Guna2Button

            {

                Text            = "Cancelar",

                Size            = new Size(180, 72),

                BorderRadius    = 10,

                BorderThickness = 1,

                BorderColor     = UiTheme.ButtonOutlineBorder,

                FillColor       = UiTheme.ButtonOutlineFill,

                HoverState      = { FillColor = Color.FromArgb(245, 246, 247) },

                ForeColor       = UiTheme.ButtonSecondaryFg,

                Font            = new Font(UiTheme.FontFamily, 11F, FontStyle.Bold),

                Cursor          = Cursors.Hand,

                Location        = new Point(28, 27)

            };

            _btnFooterCancelar.Click += (_, _) => Close();



            // Guardar " azul oscuro sólido, texto blanco (igual al modal de clientes)

            _btnFooterGuardar = new Guna2Button

            {

                Text            = "Guardar",

                Size            = new Size(265, 72),

                BorderRadius    = 10,

                BorderThickness = 0,

                FillColor       = Color.FromArgb(38, 49, 63),

                HoverState      = { FillColor = Color.FromArgb(20, 28, 40) },

                ForeColor       = Color.White,

                Font            = new Font(UiTheme.FontFamily, 11F, FontStyle.Bold),

                Cursor          = Cursors.Hand,

                Anchor          = AnchorStyles.Top | AnchorStyles.Right

            };

            _btnFooterGuardar.Click += BtnGuardarFicha_Click;



            _pnlFooter.Controls.Add(_btnFooterCancelar);

            _pnlFooter.Controls.Add(_btnFooterGuardar);



            // Reposicionar acciones como en el modal de clientes.

            void ReposicionarGuardar()

            {

                int guardarX = _pnlFooter.Width - _btnFooterGuardar.Width - 28;

                _btnFooterGuardar.Location = new Point(guardarX, 27);

                _btnFooterCancelar.Location = new Point(guardarX - _btnFooterCancelar.Width - 24, 27);

            }



            _pnlFooter.Resize += (_, _) => ReposicionarGuardar();

            ReposicionarGuardar();



            Controls.Add(_pnlFooter);

            Controls.SetChildIndex(_pnlFooter, 0);

        }



        private void ReubicarDisenoReferencia()

        {

            // -- Badges en header " ancla a la derecha --

            int rightEdge = pnlHeader.Width - 36;

            // Alineado con el título (y=20) para no superponerse con el subtítulo "Cliente desde..." (y=60).
            int badgeY    = 22;

            if (_lblAlergiaBadge != null && _lblAlergiaBadge.Visible)

            {

                _lblAlergiaBadge.Location = new Point(rightEdge - _lblAlergiaBadge.Width, badgeY);

                rightEdge = _lblAlergiaBadge.Left - 10;

            }

            if (_lblDeudaBadge != null && _lblDeudaBadge.Visible)

            {

                _lblDeudaBadge.Location = new Point(rightEdge - _lblDeudaBadge.Width, badgeY);

            }



            // -- Tabs " distribuidos con padding izquierdo --

            int tabH = pnlTabs.Height;

            btnTabActividad.SetBounds(28,                      0, 220, tabH - 2);

            btnTabHistorial.SetBounds(btnTabActividad.Right,   0, 180, tabH - 2);

            btnTabCuenta.SetBounds(btnTabHistorial.Right,      0, 160, tabH - 2);

            btnTabFichaMedica.SetBounds(btnTabCuenta.Right,    0, 190, tabH - 2);



            // Mover el indicador de tab (línea inferior) al tab activo

            ActualizarIndicadorTab();



            // -- Pagos y deudas --

            if (pnlContentCuenta.Width > 0)

            {

                int cw     = pnlContentCuenta.ClientSize.Width - 72;

                int dgvTop = 36 + 54 + 18;

                int dgvH   = pnlContentCuenta.ClientSize.Height - dgvTop - 16;

                pnlSaldoCard.SetBounds(36, 36, cw, 54);

                dgvFinanciero.SetBounds(36, dgvTop, cw, Math.Max(200, dgvH));

            }



            ReubicarFichaMedica();

            ReubicarConsentimientoReferencia();

        }



        /// <summary>Mueve el panel indicador (línea inferior) al tab activo.</summary>

        private void ActualizarIndicadorTab()

        {

            Label tabActivo = _tabActiva switch

            {

                0 => btnTabActividad,

                1 => btnTabHistorial,

                2 => btnTabCuenta,

                _ => btnTabFichaMedica

            };

            pnlTabIndicator.SetBounds(tabActivo.Left, pnlTabs.Height - 2, tabActivo.Width, 2);

        }



        private void ReubicarFichaMedica()

        {

            int availableW = Math.Max(360, pnlContentFichaMedica.ClientSize.Width - 72);

            int w = Math.Min(1080, availableW);

            int x = Math.Max(36, (pnlContentFichaMedica.ClientSize.Width - w) / 2);

            int y = 24;



            pnlContentFichaMedica.AutoScroll  = true;

            pnlContentFichaMedica.AutoSize    = false;



            lblAlergiasTitulo.Text = "ALERGIAS";

            lblCondicionesTitulo.Text = "CONDICIONES MÉDICAS";

            btnAgregarAlergia.Visible = false;

            btnAgregarCondicion.Visible = false;

            if (_pnlDivisorFicha != null)

                _pnlDivisorFicha.Visible = false;



            // 1. Alergias Title

            lblAlergiasTitulo.Location = new Point(x, y);

            y += 28;



            // 2. Alergias Input TextBox

            if (_txtNuevaAlergia != null)

            {

                _txtNuevaAlergia.SetBounds(x, y, w, 36);

                _txtNuevaAlergia.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

                y += 48;

            }



            // 3. Alergias FlowLayoutPanel (Tags)

            flpAlergias.SetBounds(x, y, w, 32);

            flpAlergias.AutoScroll = false;

            flpAlergias.WrapContents = true;

            flpAlergias.FlowDirection = FlowDirection.LeftToRight;

            flpAlergias.Padding = new Padding(0);

            flpAlergias.Margin = new Padding(0);

            flpAlergias.BackColor = Color.Transparent;

            flpAlergias.BorderStyle = BorderStyle.None;

            flpAlergias.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            flpAlergias.PerformLayout();

            int flpH = CalcularAltoFlow(flpAlergias, w);

            flpAlergias.Height = flpH;

            y += flpH + 6;



            // 4. Alergias Hint Label

            if (_lblHintAlergias != null)

            {

                _lblHintAlergias.Visible = true;

                _lblHintAlergias.Location = new Point(x, y);

                _lblHintAlergias.Anchor = AnchorStyles.Top | AnchorStyles.Left;

                y += 28;

            }



            // 5. Condiciones Title

            lblCondicionesTitulo.Location = new Point(x, y);

            lblCondicionesTitulo.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            y += 28;



            // 6. Condiciones Input TextBox

            if (_txtNuevaCondicion != null)

            {

                _txtNuevaCondicion.SetBounds(x, y, w, 36);

                _txtNuevaCondicion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

                y += 48;

            }



            // 7. Condiciones FlowLayoutPanel (Tags)

            flpCondiciones.SetBounds(x, y, w, 32);

            flpCondiciones.AutoScroll = false;

            flpCondiciones.WrapContents = true;

            flpCondiciones.FlowDirection = FlowDirection.LeftToRight;

            flpCondiciones.Padding = new Padding(0);

            flpCondiciones.Margin = new Padding(0);

            flpCondiciones.BackColor = Color.Transparent;

            flpCondiciones.BorderStyle = BorderStyle.None;

            flpCondiciones.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            flpCondiciones.PerformLayout();

            int flpCondH = CalcularAltoFlow(flpCondiciones, w);

            flpCondiciones.Height = flpCondH;

            y += flpCondH + 6;



            // 8. Condiciones Hint Label

            if (_lblHintCondiciones != null)

            {

                _lblHintCondiciones.Visible = true;

                _lblHintCondiciones.Location = new Point(x, y);

                _lblHintCondiciones.Anchor = AnchorStyles.Top | AnchorStyles.Left;

                y += 28;

            }



            // 9. Preferencias Title

            lblPreferencias.Location = new Point(x, y);

            lblPreferencias.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            y += 28;



            // 10. Preferencias TextBox

            txtPreferencias.SetBounds(x, y, w, 132);

            txtPreferencias.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            txtPreferencias.ScrollBars = ScrollBars.None;

            if (_lblContadorPreferencias != null)

            {

                _lblContadorPreferencias.Location = new Point(x + w - 64, y + txtPreferencias.Height + 4);

                _lblContadorPreferencias.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            }

            y += txtPreferencias.Height + 30;



            // 11. Antecedentes Title

            lblNotas.Location = new Point(x, y);

            lblNotas.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            y += 28;



            // 12. Antecedentes TextBox

            if (_txtAntecedentes != null)

            {

                _txtAntecedentes.SetBounds(x, y, w, 164);

                _txtAntecedentes.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

                _txtAntecedentes.ScrollBars = ScrollBars.None;

                if (_lblContadorAntecedentes != null)

                {

                    _lblContadorAntecedentes.Location = new Point(x + w - 64, y + _txtAntecedentes.Height + 4);

                    _lblContadorAntecedentes.Anchor = AnchorStyles.Top | AnchorStyles.Right;

                }

            }



            btnGuardarFicha.Visible = false;

            pnlContentFichaMedica.AutoScrollMinSize = new Size(0, y + 72);

        }

        private static int CalcularAltoFlow(FlowLayoutPanel panel, int width)
        {
            if (panel.Controls.Count == 0) return 32;

            int totalHeight = 0;
            int rowWidth = 0;
            int rowHeight = 0;
            int maxWidth = Math.Max(80, width);

            foreach (Control ctrl in panel.Controls)
            {
                if (!ctrl.Visible) continue;

                int itemWidth = ctrl.Width + ctrl.Margin.Left + ctrl.Margin.Right;
                int itemHeight = ctrl.Height + ctrl.Margin.Top + ctrl.Margin.Bottom;

                if (rowWidth > 0 && rowWidth + itemWidth > maxWidth)
                {
                    totalHeight += rowHeight;
                    rowWidth = 0;
                    rowHeight = 0;
                }

                rowWidth += itemWidth;
                rowHeight = Math.Max(rowHeight, itemHeight);
            }

            totalHeight += rowHeight;
            return Math.Max(32, totalHeight);
        }



        private void ReubicarConsentimientoReferencia()

        {

            if (_pnlContentConsentimiento == null) return;



            int availableW = Math.Max(360, _pnlContentConsentimiento.ClientSize.Width - 72);

            int w = Math.Min(1080, availableW);

            int x = Math.Max(36, (_pnlContentConsentimiento.ClientSize.Width - w) / 2);

            int y = 24;

            // Banner verde "Consentimiento al día"
            pnlConsentimiento.Visible = true;
            pnlConsentimiento.SetBounds(x, y, w, 52);
            lblConsentimiento.Location = new Point(44, 15);
            y += 84;

            // Checkbox separado del banner
            chkConsentimiento.Location = new Point(x, y);
            y += 72;

            // Fecha de firma con más espacio
            if (_lblFechaFirmaConsentimiento != null)
                _lblFechaFirmaConsentimiento.Location = new Point(x, y);
            y += 26;
            _txtFechaFirmaConsentimiento?.SetBounds(x, y, 170, 44);
            y += 78;

            // Notas adicionales separado
            if (_lblNotasConsentimiento != null)
                _lblNotasConsentimiento.Location = new Point(x, y);
            y += 26;
            _txtNotasConsentimiento?.SetBounds(x, y, w, 118);
            y += 150;

            if (_lblComprobanteConsentimiento != null)
                _lblComprobanteConsentimiento.Location = new Point(x, y);
            y += 26;

            int botonW = 118;
            int gap = 12;
            int txtW = Math.Max(240, w - botonW * 2 - gap * 2);
            _txtComprobanteConsentimiento?.SetBounds(x, y, txtW, 44);
            _btnAdjuntarConsentimiento?.SetBounds(x + txtW + gap, y, botonW, 44);
            _btnVerConsentimiento?.SetBounds(x + txtW + gap + botonW + gap, y, botonW, 44);

            // "Descargar formulario" — segunda fila para no achicar txt/Adjuntar/Ver.
            // Ancho mayor porque el texto es más largo que "Adjuntar"/"Ver".
            y += 56;
            _btnDescargarConsentimiento?.SetBounds(x, y, 220, 44);
            y += 76;

            if (_btnGuardarConsentimiento != null)

            {

                _btnGuardarConsentimiento.Size = new Size(132, 44);

                _btnGuardarConsentimiento.Location = new Point(x + w - _btnGuardarConsentimiento.Width, y);

            }

        }



        private void PrepararFichaMedicaReferencia()

        {

            pnlContentFichaMedica.BackColor = UiTheme.CardWhite;

            pnlContentFichaMedica.Controls.Remove(pnlConsentimiento);

            pnlContentFichaMedica.Controls.Remove(chkConsentimiento);



            _txtAlergias = CrearTextBoxReferencia("(oculto)", false);

            _txtAlergias.Visible = false;

            _txtAntecedentes = CrearTextBoxReferencia("Paciente con historial de rosacea tratada con productos suaves. Cirugias previas, tratamientos actuales...", true);

            pnlContentFichaMedica.Controls.Add(_txtAlergias);

            pnlContentFichaMedica.Controls.Add(_txtAntecedentes);



            txtCondiciones.Visible = false;

            ConfigurarTextBoxReferencia(txtPreferencias, "Temperatura ambiente baja. Musica suave. Productos sin parabenos ni sulfatos...", true);



            ConfigurarEntradaTagAlergia();

            ConfigurarEntradaTagCondicion();



            pnlContentFichaMedica.Controls.Add(_txtNuevaAlergia);

            pnlContentFichaMedica.Controls.Add(_txtNuevaCondicion);



            _lblHintAlergias = new Label

            {

                Text      = "Escribí y presioná Enter · Máx. 8",

                Font      = new Font(UiTheme.FontFamily, 8.5F),

                ForeColor = Color.FromArgb(150, 150, 160),

                AutoSize  = true

            };

            _lblHintCondiciones = new Label

            {

                Text      = "Sin severidad — solo la condición · Máx. 8",

                Font      = new Font(UiTheme.FontFamily, 8.5F),

                ForeColor = Color.FromArgb(150, 150, 160),

                AutoSize  = true

            };

            pnlContentFichaMedica.Controls.Add(_lblHintAlergias);

            pnlContentFichaMedica.Controls.Add(_lblHintCondiciones);



            // Límite de caracteres y contadores

            _txtAntecedentes.MaxLength = 150;

            txtPreferencias.MaxLength  = 150;



            _lblContadorAntecedentes = new Label

            {

                Font      = new Font(UiTheme.FontFamily, 8.5F),

                ForeColor = Color.FromArgb(150, 150, 160),

                AutoSize  = true,

                Anchor    = AnchorStyles.Top | AnchorStyles.Right

            };

            _lblContadorPreferencias = new Label

            {

                Font      = new Font(UiTheme.FontFamily, 8.5F),

                ForeColor = Color.FromArgb(150, 150, 160),

                AutoSize  = true,

                Anchor    = AnchorStyles.Top | AnchorStyles.Right

            };

            pnlContentFichaMedica.Controls.Add(_lblContadorAntecedentes);

            pnlContentFichaMedica.Controls.Add(_lblContadorPreferencias);



            _txtAntecedentes.TextChanged += (s, e) => { _lblContadorAntecedentes.Text = $"{_txtAntecedentes.Text.Length}/150"; };

            txtPreferencias.TextChanged  += (s, e) => { _lblContadorPreferencias.Text = $"{txtPreferencias.Text.Length}/150"; };

            _lblContadorAntecedentes.Text = "0/150";

            _lblContadorPreferencias.Text = "0/150";



            lblAlergiasTitulo.Text = "ALERGIAS";

            lblCondicionesTitulo.Text = "CONDICIONES MÉDICAS";

            lblNotas.Text = "ANTECEDENTES Y OBSERVACIONES CLÍNICAS";

            lblPreferencias.Text = "PREFERENCIAS DE ATENCIÓN";

            foreach (var lbl in new[] { lblAlergiasTitulo, lblCondicionesTitulo, lblNotas, lblPreferencias })

            {

                lbl.Font = new Font(UiTheme.FontFamily, 9F, FontStyle.Bold);

                lbl.ForeColor = Color.FromArgb(107, 114, 128);

            }



            btnGuardarFicha.Visible = false;

        }



        private void CrearPanelConsentimientoReferencia()

        {

            _pnlContentConsentimiento = new Panel

            {

                BackColor = UiTheme.CardWhite,

                Dock = DockStyle.Fill,

                Visible = false

            };



            Controls.Add(_pnlContentConsentimiento);

            Controls.SetChildIndex(_pnlContentConsentimiento, 0);

            _pnlContentConsentimiento.Controls.Add(chkConsentimiento);

            _pnlContentConsentimiento.Controls.Add(pnlConsentimiento);



            _lblFechaFirmaConsentimiento = CrearEtiquetaFormulario("FECHA DE FIRMA", new Point(36, 190));

            _lblNotasConsentimiento = CrearEtiquetaFormulario("NOTAS ADICIONALES", new Point(36, 300));
            _lblComprobanteConsentimiento = CrearEtiquetaFormulario("COMPROBANTE FIRMADO", new Point(36, 458));

            _txtFechaFirmaConsentimiento = CrearTextBoxReferencia("05/05/2026", false);
            _txtFechaFirmaConsentimiento.ReadOnly = true;

            _txtNotasConsentimiento = CrearTextBoxReferencia("Observaciones sobre el consentimiento si aplica...", true);
            _txtComprobanteConsentimiento = CrearTextBoxReferencia("Sin comprobante adjunto", false);
            _txtComprobanteConsentimiento.ReadOnly = true;

            _btnGuardarConsentimiento = CrearBotonGuardar("Guardar");
            _btnAdjuntarConsentimiento = CrearBotonGuardar("Adjuntar");
            _btnVerConsentimiento = CrearBotonGuardar("Ver");
            _btnDescargarConsentimiento = CrearBotonGuardar("Descargar formulario");

            _btnGuardarConsentimiento.Click += BtnGuardarFicha_Click;
            _btnAdjuntarConsentimiento.Click += BtnAdjuntarConsentimiento_Click;
            _btnVerConsentimiento.Click += BtnVerConsentimiento_Click;
            _btnDescargarConsentimiento.Click += BtnDescargarConsentimiento_Click;



            _pnlContentConsentimiento.Controls.Add(_lblFechaFirmaConsentimiento);

            _pnlContentConsentimiento.Controls.Add(_txtFechaFirmaConsentimiento);

            _pnlContentConsentimiento.Controls.Add(_lblNotasConsentimiento);

            _pnlContentConsentimiento.Controls.Add(_txtNotasConsentimiento);
            _pnlContentConsentimiento.Controls.Add(_lblComprobanteConsentimiento);
            _pnlContentConsentimiento.Controls.Add(_txtComprobanteConsentimiento);
            _pnlContentConsentimiento.Controls.Add(_btnAdjuntarConsentimiento);
            _pnlContentConsentimiento.Controls.Add(_btnVerConsentimiento);
            _pnlContentConsentimiento.Controls.Add(_btnDescargarConsentimiento);

            _btnGuardarConsentimiento.Visible = true;



            chkConsentimiento.Font = new Font(UiTheme.FontFamily, 12F);

            chkConsentimiento.ForeColor = UiTheme.TextPrimary;

        }



        private static Label CrearEtiquetaFormulario(string texto, Point location) =>

            new Label

            {

                AutoSize = true,

                Text = texto,

                Location = location,

                Font = new Font(UiTheme.FontFamily, 9F, FontStyle.Bold),

                ForeColor = Color.FromArgb(107, 114, 128)

            };



        private static Guna2TextBox CrearTextBoxReferencia(string placeholder, bool multiline)

        {

            var txt = new Guna2TextBox();

            ConfigurarTextBoxReferencia(txt, placeholder, multiline);

            return txt;

        }



        private static void ConfigurarTextBoxReferencia(Guna2TextBox txt, string placeholder, bool multiline)

        {

            txt.BorderColor = UiTheme.BorderLight;

            txt.BorderRadius = 8;

            txt.FillColor = UiTheme.CardWhite;

            txt.FocusedState.BorderColor = UiTheme.FocusBorder;

            txt.Font = new Font(UiTheme.FontFamily, 10F);

            txt.ForeColor = UiTheme.TextPrimary;

            txt.PlaceholderForeColor = UiTheme.TextInactive;

            txt.PlaceholderText = placeholder;

            txt.Multiline = multiline;

            txt.Margin = new Padding(0);

        }



        private static Guna2Button CrearBotonGuardar(string texto) =>

            new Guna2Button

            {

                Text = texto,

                BorderRadius = 10,

                BorderThickness = 1,

                BorderColor = UiTheme.BorderLight,

                FillColor = UiTheme.ButtonOutlineFill,

                ForeColor = UiTheme.TextPrimary,

                Font = new Font(UiTheme.FontFamily, 12F, FontStyle.Bold),

                Cursor = Cursors.Hand

            };



        private static void ConfigurarPanelAreaTexto(FlowLayoutPanel panel, string placeholder)

        {

            panel.BorderStyle = BorderStyle.FixedSingle;

            panel.Padding = new Padding(16, 12, 16, 12);

            panel.Controls.Clear();

            panel.Controls.Add(new Label

            {

                AutoSize = true,

                Text = placeholder,

                Font = new Font(UiTheme.FontFamily, 10F),

                ForeColor = UiTheme.TextInactive

            });

        }



        private void PaintFormBorder(object? sender, PaintEventArgs e)

        {

            using var pen = new Pen(Color.FromArgb(229, 231, 235), 1);

            e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);

        }



        // -- Tab switching ---------------------------------------------------------



        private void CambiarTab(int idx)

        {

            SeleccionarTabVisual(idx);

            if (_clienteActual == null) return;



            if (idx == 0) CargarAtenciones();

            if (idx == 1) CargarCuenta();

            if (idx == 2) CargarFichaMedica();

            if (idx == 3) CargarConsentimiento();

        }



        private void SeleccionarTabVisual(int idx)

        {

            _tabActiva = idx;

            pnlContentActividad.Visible   = false;

            pnlContentHistorial.Visible   = idx == 0;

            pnlContentCuenta.Visible      = idx == 1;

            pnlContentFichaMedica.Visible = idx == 2;

            if (_pnlContentConsentimiento != null)

                _pnlContentConsentimiento.Visible = idx == 3;



            EstilarBotonTab(btnTabActividad,  idx == 0);

            EstilarBotonTab(btnTabHistorial,  idx == 1);

            EstilarBotonTab(btnTabCuenta,     idx == 2);

            EstilarBotonTab(btnTabFichaMedica, idx == 3);



            ReubicarDisenoReferencia();

        }



        private void EstilarBotonTab(Label btn, bool activo)

        {

            btn.Font      = new Font(UiTheme.FontFamily, 10F, activo ? FontStyle.Bold : FontStyle.Regular);

            btn.ForeColor = activo ? UiTheme.TextPrimary : Color.FromArgb(156, 163, 175);

            btn.BackColor = UiTheme.CardWhite;   // fondo siempre blanco " el indicador es la línea inferior

            btn.BorderStyle = BorderStyle.None;

            btn.Padding   = new Padding(0, 0, 0, 0);

            btn.TextAlign = ContentAlignment.MiddleCenter;

        }



        // -- Public entry point ----------------------------------------------------



        public void CargarDatos(int clientId)

        {

            _clientId      = clientId;

            _clienteActual = _clienteService.ObtenerPorId(_clientId);



            if (_clienteActual == null)

            {

                MessageBox.Show("Cliente no encontrado.");

                Close();

                return;

            }



            lblNombreCliente.Text = _clienteActual.FullName;

            lblSubtitulo.Text     = $"Cliente desde {_clienteActual.CreatedAt?.ToString("dd/MM/yyyy", _esAR) ?? "-"}";



            var (condiciones, antecedentes) = SepararTextoClinico(_clienteActual.Conditions);

            _txtAlergias.Text          = _clienteActual.Allergies;

            txtCondiciones.Text       = condiciones;

            _txtAntecedentes.Text      = antecedentes;

            txtPreferencias.Text      = _clienteActual.ClientPreferences;

            chkConsentimiento.Checked = _clienteActual.InformedConsentSigned;

            _txtFechaFirmaConsentimiento.Text = _clienteActual.ConsentSignedAt?.ToString("dd/MM/yyyy", _esAR) ?? "";
            ActualizarComprobanteConsentimiento();



            ActualizarBarraConsentimiento();

            ActualizarBadgeDeuda();



            CambiarTab(0);

        }



        private void ActualizarBarraConsentimiento()

        {

            // Banner de estado del consentimiento.
            pnlConsentimiento.Visible = true;

            if (_clienteActual.InformedConsentSigned)

            {

                lblConsentimiento.Text      = "✔  Consentimiento informado: al día";

                lblConsentimiento.ForeColor = Color.FromArgb(6, 95, 70);

                pnlConsentimiento.FillColor = Color.FromArgb(209, 250, 229);

            }

            else

            {

                lblConsentimiento.Text      = "⚠  Consentimiento informado: pendiente";

                lblConsentimiento.ForeColor = Color.FromArgb(146, 64, 14);

                pnlConsentimiento.FillColor = Color.FromArgb(254, 243, 199);

            }

            lblConsentimiento.Font      = new Font(UiTheme.FontFamily, 10.5F, FontStyle.Bold);

            lblConsentimiento.BackColor = Color.Transparent;

            lblConsentimiento.Visible   = true;

            lblConsentimiento.AutoSize  = true;

            lblConsentimiento.Location  = new Point(44, 15);

        }



        private void ActualizarBadgeDeuda()

        {

            if (_clientId == 0 || _clienteService == null) return;

            try

            {

                var deuda = _clienteService.ObtenerDeudaDetallada(_clientId);

                decimal pendienteAbonos = deuda.PendienteAbonos;

                decimal reservasSinPago = deuda.ReservasSinPago;

                decimal deudaTotal      = deuda.Total;



                _lblDeudaBadge.Text    = $"Con Deuda ${deudaTotal:N0}";

                _lblDeudaBadge.Visible = false;



                bool tieneAlergias = !string.IsNullOrWhiteSpace(_clienteActual?.Allergies);

                if (_lblAlergiaBadge != null) _lblAlergiaBadge.Visible = false;



                if (_lblResumenDeuda != null)

                    _lblResumenDeuda.Text =

                        $"Deuda total ${deudaTotal:N0}  ·  Pendiente abonos ${pendienteAbonos:N0}  ·  Reservas sin pago ${reservasSinPago:N0}";



                ReubicarDisenoReferencia();

            }

            catch { }

        }



        // â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•

        // ALERGIAS

        // â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•



        private void CargarAlergias()

        {

            flpAlergias.Controls.Clear();



            List<string> alergias = string.IsNullOrWhiteSpace(_clienteActual.Allergies)
                ? new List<string>()
                : _clienteActual.Allergies
                    .Split(new[] { ',', ';', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim()).Where(x => x.Length > 0)
                    .Distinct(StringComparer.OrdinalIgnoreCase).ToList();



            if (!alergias.Any())

            {

                flpAlergias.Controls.Add(CrearPanelVacio("Sin alergias registradas"));

            }

            else

            {

                foreach (var a in alergias)

                    flpAlergias.Controls.Add(CrearTarjetaAlergia(a));

            }

            ReubicarFichaMedica();

        }



        private void CargarCondicionesMedicas()

        {

            flpCondiciones.Controls.Clear();



            var condiciones = ObtenerItems(txtCondiciones.Text);

            if (!condiciones.Any())

            {

                flpCondiciones.Controls.Add(CrearPanelVacio("Sin condiciones médicas registradas"));

            }

            else

            {

                foreach (var c in condiciones)

                    flpCondiciones.Controls.Add(CrearTarjetaCondicion(c));

            }

            ReubicarFichaMedica();

        }



        private static Control CrearPanelVacio(string texto) =>

            new Label

            {

                Text      = texto,

                Font      = new Font(UiTheme.FontFamily, 10F),

                ForeColor = UiTheme.TextInactive,

                BackColor = Color.Transparent,

                AutoSize  = true,

                Padding   = new Padding(8, 10, 8, 8),

                Margin    = new Padding(0, 0, 8, 8)

            };



        private Control CrearTarjetaAlergia(string nombre)

        {

            return CrearChip(nombre, UiTheme.BadgeAllergyMildBg, UiTheme.BadgeAllergyMildText,

                ColorAlergiaBorder, ColorAlergiaClose, BtnEliminarAlergia_Click);

        }



        private void BtnAgregarAlergia_Click(object? sender, EventArgs e)

        {

            using var dlg = new frmAlergiaDlg();

            if (ModalHelper.ShowDimmed(this, dlg) != DialogResult.OK) return;



            AgregarAlergiaTexto(dlg.NombreAlergeno);

        }



        private void BtnEliminarAlergia_Click(object? sender, EventArgs e)

        {

            if (sender is not Control ctrl || ctrl.Tag is not string alergia) return;



            if (MessageBox.Show("¿Eliminar este alergeno?", "Confirmar",

                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;



            var items = ObtenerItems(_clienteActual.Allergies)

                .Where(x => !string.Equals(x, alergia, StringComparison.OrdinalIgnoreCase))

                .ToList();

            _clienteActual.Allergies = string.Join("; ", items);

            _txtAlergias.Text = _clienteActual.Allergies;

            CargarAlergias();

            ActualizarBadgeDeuda();

        }



        private void BtnAgregarCondicion_Click(object? sender, EventArgs e)

        {

            string nuevo = Microsoft.VisualBasic.Interaction.InputBox(

                "Escribí la condición médica:",

                "Agregar condición",

                "");



            if (string.IsNullOrWhiteSpace(nuevo)) return;

            var items = ObtenerItems(txtCondiciones.Text);

            if (!items.Any(x => string.Equals(x, nuevo.Trim(), StringComparison.OrdinalIgnoreCase)))

                items.Add(nuevo.Trim());



            txtCondiciones.Text = string.Join("; ", items);

            _clienteActual.Conditions = txtCondiciones.Text;

            CargarCondicionesMedicas();

        }



        private Control CrearTarjetaCondicion(string condicion)

        {

            return CrearChip(condicion, ColorCondicionBg, ColorCondicionText, ColorCondicionBorder,

                ColorCondicionClose, BtnEliminarCondicion_Click);

        }



        private Control CrearChip(string texto, Color fill, Color fore, Color border, Color closeFill, EventHandler onRemove)

        {

            int textW = TextRenderer.MeasureText(texto, new Font(UiTheme.FontFamily, 9F, FontStyle.Bold)).Width;

            var chip = new Guna2Panel

            {

                AutoSize = false,

                Size = new Size(textW + 44, 32),

                BorderRadius = 16,

                BorderThickness = 1,

                BorderColor = border,

                FillColor = fill,

                Margin = new Padding(0, 0, 8, 8),

                Tag = texto

            };



            var lbl = new Label

            {

                AutoSize = false,

                Text = texto,

                Font = new Font(UiTheme.FontFamily, 9F, FontStyle.Bold),

                ForeColor = fore,

                BackColor = Color.Transparent,

                TextAlign = ContentAlignment.MiddleLeft,

                Location = new Point(12, 0),

                Size = new Size(textW, 32)

            };



            var btn = new Guna2Button

            {

                Text = "×",

                Font = new Font(UiTheme.FontFamily, 10F, FontStyle.Bold),

                ForeColor = fore,

                FillColor = Color.Transparent,

                HoverState = { FillColor = Color.FromArgb(30, fore) },

                Size = new Size(20, 20),

                Location = new Point(chip.Width - 26, 6),

                Cursor = Cursors.Hand,

                Tag = texto,

                BorderRadius = 10

            };

            btn.Click += onRemove;



            chip.Controls.Add(lbl);

            chip.Controls.Add(btn);

            return chip;

        }



        private void BtnEliminarCondicion_Click(object? sender, EventArgs e)

        {

            if (sender is not Control ctrl || ctrl.Tag is not string condicion) return;

            if (MessageBox.Show("¿Eliminar esta condición?", "Confirmar",

                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;



            var items = ObtenerItems(txtCondiciones.Text)

                .Where(x => !string.Equals(x, condicion, StringComparison.OrdinalIgnoreCase))

                .ToList();

            txtCondiciones.Text = string.Join("; ", items);

            _clienteActual.Conditions = txtCondiciones.Text;

            CargarCondicionesMedicas();

        }



        private void ConfigurarEntradaTagAlergia()

        {

            _txtNuevaAlergia = new Guna2TextBox

            {

                BorderRadius = 8,

                BorderColor = UiTheme.BorderLight,

                FillColor = UiTheme.CardWhite,

                Font = new Font(UiTheme.FontFamily, 10F),

                ForeColor = UiTheme.TextPrimary,

                PlaceholderForeColor = UiTheme.TextInactive,

                PlaceholderText = "Escribí y Enter para agregar...",

                Size = new Size(220, 36),

                Margin = new Padding(0, 0, 0, 8)

            };

            _txtNuevaAlergia.KeyDown += TxtNuevaAlergia_KeyDown;

        }



        private void ConfigurarEntradaTagCondicion()

        {

            _txtNuevaCondicion = new Guna2TextBox

            {

                BorderRadius = 8,

                BorderColor = UiTheme.BorderLight,

                FillColor = UiTheme.CardWhite,

                Font = new Font(UiTheme.FontFamily, 10F),

                ForeColor = UiTheme.TextPrimary,

                PlaceholderForeColor = UiTheme.TextInactive,

                PlaceholderText = "Escribí y Enter para agregar...",

                Size = new Size(220, 36),

                Margin = new Padding(0, 0, 0, 8)

            };

            _txtNuevaCondicion.KeyDown += TxtNuevaCondicion_KeyDown;

        }



        private void TxtNuevaAlergia_KeyDown(object? sender, KeyEventArgs e)

        {

            if (e.KeyCode != Keys.Enter) return;

            e.SuppressKeyPress = true;

            string texto = _txtNuevaAlergia.Text.Trim();

            if (string.IsNullOrWhiteSpace(texto)) return;



            var items = ObtenerItems(_clienteActual.Allergies);

            if (items.Count >= 8 && !items.Any(x => string.Equals(x, texto, StringComparison.OrdinalIgnoreCase)))

            {

                MessageBox.Show("Se permite un máximo de 8 alergias.", "Límite alcanzado", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;

            }



            AgregarAlergiaTexto(texto);

            _txtNuevaAlergia.Text = "";

        }



        private void AgregarAlergiaTexto(string alergia)

        {

            var items = ObtenerItems(_clienteActual.Allergies);

            if (items.Count >= 8 && !items.Any(x => string.Equals(x, alergia, StringComparison.OrdinalIgnoreCase)))

            {

                MessageBox.Show("Se permite un máximo de 8 alergias.", "Límite alcanzado", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;

            }

            if (!items.Any(x => string.Equals(x, alergia, StringComparison.OrdinalIgnoreCase)))

                items.Add(alergia.Trim());



            _clienteActual.Allergies = string.Join("; ", items);

            _txtAlergias.Text = _clienteActual.Allergies;

            CargarAlergias();

            ActualizarBadgeDeuda();

        }



        private void TxtNuevaCondicion_KeyDown(object? sender, KeyEventArgs e)

        {

            if (e.KeyCode != Keys.Enter) return;

            e.SuppressKeyPress = true;

            string nuevo = _txtNuevaCondicion.Text.Trim();

            if (string.IsNullOrWhiteSpace(nuevo)) return;



            var items = ObtenerItems(txtCondiciones.Text);

            if (items.Count >= 8 && !items.Any(x => string.Equals(x, nuevo, StringComparison.OrdinalIgnoreCase)))

            {

                MessageBox.Show("Se permite un máximo de 8 condiciones médicas.", "Límite alcanzado", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;

            }



            if (!items.Any(x => string.Equals(x, nuevo, StringComparison.OrdinalIgnoreCase)))

                items.Add(nuevo);



            txtCondiciones.Text = string.Join("; ", items);

            _clienteActual.Conditions = txtCondiciones.Text;

            _txtNuevaCondicion.Text = "";

            CargarCondicionesMedicas();

        }






        // â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•

        // TAB 0 " ÚLTIMAS ATENCIONES

        // â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•



        private void CrearFiltrosAtenciones()

        {

            const int rowH  = 40;
            const int padX  = 32;
            const int labelY = 4;
            const int pickerY = 32;
            const int chipY = 90;
            const int gapS  = 12;
            const int gapM  = 20;

            int totalH = 140;

            _pnlFiltrosAtenciones = new Panel

            {

                Dock      = DockStyle.Top,

                Height    = totalH,

                BackColor = UiTheme.CardWhite,

                Padding   = new Padding(0)

            };



            // ── Fila 1: Desde / Hasta ──────────────────────────────────────────────

            var lblDesde = new Label
            {
                Text      = "Desde",
                AutoSize  = true,
                Font      = new Font(UiTheme.FontFamily, 9F, FontStyle.Bold),
                ForeColor = UiTheme.TextSecondary,
                Location  = new Point(padX, labelY),
                Height    = 16
            };

            int desdePickerX = padX;

            _dtpDesdeAtenciones = new Guna2DateTimePicker

            {

                Location = new Point(desdePickerX, pickerY),

                Size     = new Size(140, rowH),

                Format   = DateTimePickerFormat.Custom,

                CustomFormat = "dd/MM/yyyy",

                BorderRadius = 8,

                BorderColor = UiTheme.BorderLight,

                BorderThickness = 1,

                FillColor = Color.White,

                ForeColor = UiTheme.TextPrimary,

                Font     = new Font(UiTheme.FontFamily, 9.5F),

                Value    = DateTime.Today.AddMonths(-1)

            };

            _dtpDesdeAtenciones.ValueChanged += (_, _) => CargarAtenciones();



            int hastaLabelX = _dtpDesdeAtenciones.Right + gapM;

            var lblHasta = new Label
            {
                Text      = "Hasta",
                AutoSize  = true,
                Font      = new Font(UiTheme.FontFamily, 9F, FontStyle.Bold),
                ForeColor = UiTheme.TextSecondary,
                Location  = new Point(hastaLabelX, labelY),
                Height    = 16
            };

            int hastaPickerX = hastaLabelX;

            _dtpHastaAtenciones = new Guna2DateTimePicker

            {

                Location = new Point(hastaPickerX, pickerY),

                Size     = new Size(140, rowH),

                Format   = DateTimePickerFormat.Custom,

                CustomFormat = "dd/MM/yyyy",

                BorderRadius = 8,

                BorderColor = UiTheme.BorderLight,

                BorderThickness = 1,

                FillColor = Color.White,

                ForeColor = UiTheme.TextPrimary,

                Font     = new Font(UiTheme.FontFamily, 9.5F),

                Value    = DateTime.Today

            };

            _dtpHastaAtenciones.ValueChanged += (_, _) => CargarAtenciones();



            // ── Fila 2: chips Todos / Pagadas / Pendientes ─────────────────────────

            int chipsX = padX;

            _chipTodos      = CrearChipEstado("Todos",      chipsX);

            _chipPagadas    = CrearChipEstado("Pagadas",    _chipTodos.Right + gapS);

            _chipPendientes = CrearChipEstado("Pendientes", _chipPagadas.Right + gapS);

            _chipTodos.Top = chipY;

            _chipPagadas.Top = chipY;

            _chipPendientes.Top = chipY;

            _chipTodos.Click      += (_, _) => SetFiltroEstado("Todos");

            _chipPagadas.Click    += (_, _) => SetFiltroEstado("Pagadas");

            _chipPendientes.Click += (_, _) => SetFiltroEstado("Pendientes");

            SetFiltroEstado("Todos");



            _pnlFiltrosAtenciones.Controls.Add(lblDesde);

            _pnlFiltrosAtenciones.Controls.Add(_dtpDesdeAtenciones);

            _pnlFiltrosAtenciones.Controls.Add(lblHasta);

            _pnlFiltrosAtenciones.Controls.Add(_dtpHastaAtenciones);

            _pnlFiltrosAtenciones.Controls.Add(_chipTodos);

            _pnlFiltrosAtenciones.Controls.Add(_chipPagadas);

            _pnlFiltrosAtenciones.Controls.Add(_chipPendientes);

        }



        private Guna2Button CrearChipEstado(string texto, int x)
        {
            Color border, fore, fillChecked, foreChecked;
            switch (texto)
            {
                case "Pagadas":
                    border = UiTheme.ChipGreenBorder;
                    fore = UiTheme.ChipGreenActive;
                    fillChecked = UiTheme.ChipGreenActive;
                    foreChecked = Color.White;
                    break;
                case "Pendientes":
                    border = UiTheme.ChipYellowBorder;
                    fore = UiTheme.ChipYellowActive;
                    fillChecked = UiTheme.ChipYellowActive;
                    foreChecked = UiTheme.ChipBlackActive;
                    break;
                default:
                    border = UiTheme.ChipBlackBorder;
                    fore = UiTheme.ChipBlackActive;
                    fillChecked = UiTheme.ChipBlackActive;
                    foreChecked = Color.White;
                    break;
            }
            var font = UiTheme.ChipFont();
            int textW = TextRenderer.MeasureText(texto, font).Width;
            var btn = new Guna2Button
            {
                Text = texto,
                Location = new Point(x, 0),
                Size = new Size(textW + 36, 36),
                BorderRadius = 18,
                BorderThickness = 1,
                BorderColor = border,
                FillColor = Color.White,
                ForeColor = fore,
                Font = font,
                Cursor = Cursors.Hand,
                ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton
            };
            btn.CheckedState.FillColor = fillChecked;
            btn.CheckedState.ForeColor = foreChecked;
            btn.CheckedState.BorderColor = border;
            return btn;
        }

        private void SetFiltroEstado(string filtro)

        {

            _filtroEstado = filtro;

            EstilarChipEstado(_chipTodos,      filtro == "Todos");

            EstilarChipEstado(_chipPagadas,    filtro == "Pagadas");

            EstilarChipEstado(_chipPendientes, filtro == "Pendientes");

            CargarAtenciones();

        }



        private void EstilarChipEstado(Guna2Button btn, bool activo)

        {
            btn.Checked = activo;

            var (border, fore, fillChecked, foreChecked) = ObtenerColoresChipEstado(btn.Text);

            if (activo)

            {

                btn.FillColor = fillChecked;

                btn.ForeColor = foreChecked;

                btn.BorderThickness = 1;

                btn.BorderColor = border;

            }

            else

            {

                btn.FillColor = Color.White;

                btn.ForeColor = fore;

                btn.BorderThickness = 1;

                btn.BorderColor = border;

            }

        }

        private static (Color border, Color fore, Color fillChecked, Color foreChecked) ObtenerColoresChipEstado(string texto)
        {
            return texto switch
            {
                "Pagadas"    => (UiTheme.ChipGreenBorder, UiTheme.ChipGreenActive, UiTheme.ChipGreenActive, Color.White),
                "Pendientes" => (UiTheme.ChipYellowBorder, UiTheme.ChipYellowActive, UiTheme.ChipYellowActive, UiTheme.ChipBlackActive),
                _            => (UiTheme.ChipBlackBorder, UiTheme.ChipBlackActive, UiTheme.ChipBlackActive, Color.White)
            };
        }



        private static string FormatearDuracion(int? minutos)

        {

            if (!minutos.HasValue || minutos.Value <= 0) return "";

            int h = minutos.Value / 60;

            int m = minutos.Value % 60;

            if (h == 0) return $"{m}m";

            if (m == 0) return $"{h}h";

            return $"{h}h {m}m";

        }



        private void CargarAtenciones()

        {

            if (_dgvAtenciones == null) return;

            List<Reservation> reservas;

            try { reservas = _reservaService.ObtenerHistorialCliente(_clientId) ?? new List<Reservation>(); }

            catch { reservas = new List<Reservation>(); }



            DateTime desde = _dtpDesdeAtenciones?.Value.Date ?? DateTime.MinValue;

            DateTime hasta = (_dtpHastaAtenciones?.Value.Date ?? DateTime.MaxValue).AddDays(1).AddSeconds(-1);



            var filtradas = reservas.Where(r => r.Date >= desde && r.Date <= hasta);



            if (_filtroEstado == "Pagadas")

                filtradas = filtradas.Where(r => r.Status != null && r.Status.Contains("Complet", StringComparison.OrdinalIgnoreCase));

            else if (_filtroEstado == "Pendientes")

                filtradas = filtradas.Where(r => r.Status != null && (r.Status.Contains("Pendiente", StringComparison.OrdinalIgnoreCase) || r.Status.Contains("Reservad", StringComparison.OrdinalIgnoreCase) || r.Status.Contains("Confirmad", StringComparison.OrdinalIgnoreCase)));



            var filas = filtradas

                .OrderByDescending(r => r.Date)

                .Select(r => new

                {

                    FechaAtencion = r.Date.ToString("dd/MM/yyyy", _esAR),

                    Hora          = r.Date.ToString("HH:mm", _esAR),

                    Servicio      = r.Service?.Name ?? "Servicio",

                    Profesional   = r.Professional != null ? $"{r.Professional.FirstName} {r.Professional.LastName}" : "-",

                    Duracion      = FormatearDuracion(r.Service?.DurationMinutes),

                    Total         = r.AgreedPrice > 0 ? $"${r.AgreedPrice:N0}" : "",

                    Estado        = r.Status ?? ReservationStatus.Pendiente

                })

                .ToList();



            _dgvAtenciones.DataSource = filas.Count > 0 ? (object)filas : new List<object>();

        }



        private void DgvAtenciones_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            // Columna Estado sin colores especiales (queda como texto normal)
        }



        // â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•

        // TAB 1 " PAGOS Y DEUDAS

        // â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•



        private void CargarCuenta()

        {

            List<Sale> ventas;

            try { ventas = _ventaService.ObtenerPorCliente(_clientId) ?? new List<Sale>(); }

            catch { ventas = new List<Sale>(); }



            if (dgvFinanciero.Columns.Count == 0)

                ConfigurarGrillaFinanciero();



            var filas = ventas

                .OrderByDescending(v => v.SaleDate)

                .Select(v => new

                {

                    Fecha     = v.SaleDate.HasValue ? v.SaleDate.Value.ToString("dd/MM/yyyy", _esAR) : "-",

                    Tipo      = ObtenerResumenVenta(v),

                    Monto     = v.TotalAmount,

                    Pagado    = v.AmountPaid ?? 0m,

                    Pendiente = Math.Max(0m, v.TotalAmount - (v.AmountPaid ?? 0m)),

                    Estado    = v.Status == SaleStatus.Pagado ? "Pagada" : "Pendiente"

                })

                .ToList();



            dgvFinanciero.DataSource = filas.Count > 0 ? (object)filas : new List<object>();

        }



        private void ConfigurarGrillaFinanciero()

        {

            dgvFinanciero.Columns.Clear();

            dgvFinanciero.AutoGenerateColumns = false;

            dgvFinanciero.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            DataGridViewStyler.ApplyModernStyle(dgvFinanciero);



            dgvFinanciero.Columns.Add(new DataGridViewTextBoxColumn

                { Name = "Fecha",     HeaderText = "FECHA",    DataPropertyName = "Fecha",     FillWeight = 110,

                  DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleLeft } });

            dgvFinanciero.Columns.Add(new DataGridViewTextBoxColumn

                { Name = "Tipo",      HeaderText = "SERVICIO", DataPropertyName = "Tipo",      FillWeight = 200,

                  DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleLeft } });

            dgvFinanciero.Columns.Add(new DataGridViewTextBoxColumn

                { Name = "Monto",     HeaderText = "TOTAL",    DataPropertyName = "Monto",     FillWeight = 90,

                  DefaultCellStyle = { Format = "C0", Alignment = DataGridViewContentAlignment.MiddleRight } });

            dgvFinanciero.Columns.Add(new DataGridViewTextBoxColumn

                { Name = "Pagado",    HeaderText = "PAGADO",   DataPropertyName = "Pagado",    FillWeight = 90,

                  DefaultCellStyle = { Format = "C0", Alignment = DataGridViewContentAlignment.MiddleRight } });

            dgvFinanciero.Columns.Add(new DataGridViewTextBoxColumn

                { Name = "Pendiente", HeaderText = "PENDIENTE",DataPropertyName = "Pendiente", FillWeight = 90,

                  DefaultCellStyle = { Format = "C0", Alignment = DataGridViewContentAlignment.MiddleRight } });

            dgvFinanciero.Columns.Add(new DataGridViewTextBoxColumn

                { Name = "Estado",    HeaderText = "ESTADO",   DataPropertyName = "Estado",    FillWeight = 100,

                  DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } });



            dgvFinanciero.CellFormatting += DgvFinanciero_CellFormatting;

        }



        private void DgvFinanciero_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)

        {

            if (e.RowIndex < 0 || dgvFinanciero.Rows[e.RowIndex].DataBoundItem == null) return;



            decimal pendiente;

            string  estado;

            try

            {

                dynamic row = dgvFinanciero.Rows[e.RowIndex].DataBoundItem;

                pendiente = (decimal)row.Pendiente;

                estado    = (string)row.Estado;

            }

            catch { return; }



            string col = dgvFinanciero.Columns[e.ColumnIndex].Name;



            if (pendiente > 0)

            {

                dgvFinanciero.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 250, 235);



                if (col == "Pendiente")

                {

                    e.CellStyle.ForeColor = Color.FromArgb(146, 64, 14);

                    e.CellStyle.Font = new Font(dgvFinanciero.DefaultCellStyle.Font ?? DefaultFont, FontStyle.Bold);

                }

                else if (col == "Pagado")

                    e.CellStyle.ForeColor = Color.FromArgb(6, 95, 70);

                else if (col == "Estado")

                {

                    e.CellStyle.BackColor = Color.FromArgb(254, 243, 199);

                    e.CellStyle.ForeColor = Color.FromArgb(146, 64, 14);

                    e.CellStyle.Font = new Font(dgvFinanciero.DefaultCellStyle.Font ?? DefaultFont, FontStyle.Bold);

                }

            }

            else

            {

                if (col == "Pagado")

                    e.CellStyle.ForeColor = Color.FromArgb(6, 95, 70);

                if (col == "Pendiente")

                    e.CellStyle.ForeColor = Color.FromArgb(180, 180, 180);

                if (col == "Estado")

                {

                    e.CellStyle.BackColor = Color.FromArgb(209, 250, 229);

                    e.CellStyle.ForeColor = Color.FromArgb(6, 95, 70);

                    e.CellStyle.Font = new Font(dgvFinanciero.DefaultCellStyle.Font ?? DefaultFont, FontStyle.Bold);

                }

            }

        }



        // â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•

        // TAB 2 " FICHA MÁ‰DICA

        // â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•



        private void CargarFichaMedica()

        {

            CargarAlergias();

            CargarCondicionesMedicas();

        }



        private void CargarConsentimiento()

        {

            ActualizarBarraConsentimiento();

            _txtFechaFirmaConsentimiento.Text =

                _clienteActual.InformedConsentSigned

                    ? (_clienteActual.ConsentSignedAt?.ToString("dd/MM/yyyy", _esAR) ?? "")

                    : "";
            ActualizarComprobanteConsentimiento();

            ReubicarConsentimientoReferencia();

        }



        private void BtnGuardarFicha_Click(object? sender, EventArgs e)

        {
            GuardarHistorialCliente();
        }



        private void GuardarHistorialCliente()

        {

            try

            {

                _clienteActual.Allergies             = NormalizarLista(_clienteActual.Allergies);

                _clienteActual.Conditions            = ComponerTextoClinico(txtCondiciones.Text, _txtAntecedentes.Text);

                _clienteActual.ClientPreferences     = txtPreferencias.Text;

                _clienteActual.InformedConsentSigned = chkConsentimiento.Checked;

                _clienteActual.ConsentStatus         = chkConsentimiento.Checked ? "Firmado" : null;
                if (chkConsentimiento.Checked && _clienteActual.ConsentSignedAt == null)
                    _clienteActual.ConsentSignedAt = DateTime.Now;
                if (!chkConsentimiento.Checked)
                {
                    _clienteActual.ConsentSignedAt = null;
                    _clienteActual.ConsentDocumentPath = null;
                }



                _clienteService.GuardarCliente(_clienteActual,

                    SesionActual.Usuario.UserId, SesionActual.Usuario.Username);



                ActualizarBarraConsentimiento();
                CargarConsentimiento();
                ToastHelper.ShowSuccess(this, "Historial guardado");

            }

            catch (Exception ex)

            {

                MessageBox.Show("Error al guardar historial:\n" + ex.Message,

                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }

        }



        // â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•

        // HELPERS

        // â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•



        private void ActualizarComprobanteConsentimiento()
        {
            string? path = _clienteActual.ConsentDocumentPath;
            bool existe = !string.IsNullOrWhiteSpace(path) && File.Exists(path);

            _txtComprobanteConsentimiento.Text = existe
                ? Path.GetFileName(path)
                : "Sin comprobante adjunto";
            _btnVerConsentimiento.Enabled = existe;
        }



        private void BtnAdjuntarConsentimiento_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Seleccionar comprobante de consentimiento",
                Filter = "Comprobantes (*.jpg;*.jpeg;*.png;*.pdf)|*.jpg;*.jpeg;*.png;*.pdf",
                CheckFileExists = true,
                Multiselect = false
            };

            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                _clienteActual = _clienteService.AdjuntarComprobanteConsentimiento(
                    _clienteActual.ClientId,
                    dialog.FileName,
                    SesionActual.Usuario.UserId,
                    SesionActual.Usuario.Username);

                chkConsentimiento.Checked = true;
                CargarConsentimiento();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al adjuntar comprobante:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }



        private void BtnVerConsentimiento_Click(object? sender, EventArgs e)
        {
            string? path = _clienteActual.ConsentDocumentPath;
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                MessageBox.Show("No hay un comprobante disponible para abrir.",
                    "Consentimiento", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ActualizarComprobanteConsentimiento();
                return;
            }

            Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
        }

        /// <summary>
        /// Genera el PDF genérico de consentimiento (sin datos del cliente precargados)
        /// y lo abre con el visor predeterminado del sistema para imprimir o guardar.
        /// El nombre del negocio se toma dinámicamente de Configuración.
        /// </summary>
        private void BtnDescargarConsentimiento_Click(object? sender, EventArgs e)
        {
            try
            {
                string rutaPdf = _consentimientoService.GenerarConsentimientoPDF();
                Process.Start(new ProcessStartInfo(rutaPdf) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo generar el formulario de consentimiento.\n\nDetalle: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private static string ObtenerResumenVenta(Sale venta)

        {

            var item = venta.SaleDetails?.FirstOrDefault()?.ItemName;

            return string.IsNullOrWhiteSpace(item) ? "Venta" : item!;

        }



        private static List<string> ObtenerItems(string? texto)

        {

            if (string.IsNullOrWhiteSpace(texto)) return new List<string>();

            return texto

                .Split(new[] { ';', ',', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)

                .Select(x => x.Trim())

                .Where(x => x.Length > 0)

                .Distinct(StringComparer.OrdinalIgnoreCase)

                .ToList();

        }



        private static string ComponerTextoClinico(string? condiciones, string? antecedentes)

        {

            var partes = new[] { condiciones, antecedentes }

                .Where(x => !string.IsNullOrWhiteSpace(x))

                .Select(x => x!.Trim());



            return string.Join(Environment.NewLine, partes);

        }



        private static string NormalizarLista(string? texto) =>

            string.Join("; ", ObtenerItems(texto));



        private static (string condiciones, string antecedentes) SepararTextoClinico(string? texto)

        {

            if (string.IsNullOrWhiteSpace(texto)) return ("", "");



            var lineas = texto

                .Split(new[] { "\r\n", "\n" }, StringSplitOptions.None)

                .Select(x => x.Trim())

                .Where(x => x.Length > 0)

                .ToList();



            if (lineas.Count <= 1) return (texto.Trim(), "");

            return (lineas[0], string.Join(Environment.NewLine, lineas.Skip(1)));

        }



        private int ContarVisitasCliente()

        {

            try

            {

                return (_reservaService.ObtenerHistorialCliente(_clientId) ?? new List<Reservation>()).Count;

            }

            catch

            {

                return 0;

            }

        }

    }



    // â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•

    // Native methods for draggable form header

    // â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•

    internal static class NativeMethods

    {

        [System.Runtime.InteropServices.DllImport("user32.dll")]

        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);



        [System.Runtime.InteropServices.DllImport("user32.dll")]

        public static extern bool ReleaseCapture();

    }



    // â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•

    // DIÁLOGO INLINE: Agregar alergia

    // â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•â•

    internal class frmAlergiaDlg : Form

    {

        public string NombreAlergeno { get; private set; } = "";



        public frmAlergiaDlg()

        {

            Text            = "Agregar alergia";

            ClientSize      = new Size(580, 170);

            FormBorderStyle = FormBorderStyle.FixedDialog;

            ControlBox      = false;

            MaximizeBox     = false;

            MinimizeBox     = false;

            StartPosition   = FormStartPosition.CenterParent;

            BackColor       = Color.White;



            var lblNombre = new Label  { Text = "Alergeno *",             Location = new Point(24, 24),  AutoSize = true, Font = new Font(UiTheme.FontFamily, 9F, FontStyle.Bold) };

            var txtNombre = new TextBox { Location = new Point(24, 48),   Size = new Size(530, 28), Font = new Font(UiTheme.FontFamily, 10F), BorderStyle = BorderStyle.FixedSingle };



            var btnOk = new Button

            {

                Text = "Guardar", DialogResult = DialogResult.OK,

                Location = new Point(384, 100), Size = new Size(100, 40),

                BackColor = UiTheme.AccentPurple, ForeColor = Color.White,

                FlatStyle = FlatStyle.Flat, Font = new Font(UiTheme.FontFamily, 10F, FontStyle.Bold)

            };

            btnOk.FlatAppearance.BorderSize = 0;

            var btnCancel = new Button

            {

                Text = "Cancelar", DialogResult = DialogResult.Cancel,

                Location = new Point(500, 100), Size = new Size(100, 40),

                BackColor = Color.FromArgb(243, 244, 246), ForeColor = Color.FromArgb(75, 85, 99),

                FlatStyle = FlatStyle.Flat, Font = new Font(UiTheme.FontFamily, 10F, FontStyle.Bold)

            };

            btnCancel.FlatAppearance.BorderSize = 0;



            AcceptButton = btnOk;

            CancelButton = btnCancel;



            btnOk.Click += (_, _) =>

            {

                if (string.IsNullOrWhiteSpace(txtNombre.Text))

                {

                    MessageBox.Show("El nombre del alergeno es obligatorio.", "Validación",

                        MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    DialogResult = DialogResult.None;

                    return;

                }

                NombreAlergeno = txtNombre.Text.Trim();

            };



            Controls.AddRange(new Control[] { lblNombre, txtNombre, btnOk, btnCancel });

        }

    }

}



