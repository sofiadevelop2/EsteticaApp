using System.Drawing;
using System.Windows.Forms;

namespace CapaPresentacionUI
{
    partial class frmHistorialCliente
    {
        // ── Colores específicos del módulo (no en UiTheme — chip rosa de tabs/pills) ──
        private static readonly Color PinkChipBorder = Color.FromArgb(246, 174, 192);
        private static readonly Color PinkChipFill   = Color.FromArgb(255, 240, 245);
        private static readonly Color PinkChipFore   = Color.FromArgb(200, 100, 120);

        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlHeader              = new Guna.UI2.WinForms.Guna2Panel();
            btnCerrar              = new Guna.UI2.WinForms.Guna2Button();
            lblNombreCliente       = new Label();
            lblSubtitulo           = new Label();
            pnlTabs                = new Panel();
            btnTabActividad        = ConfigurarTabLabel("❤ Actividad",   new Point(0,   0), new Size(225, 36), isActive: true);
            btnTabHistorial        = ConfigurarTabLabel("◷ Historial",   new Point(225, 0), new Size(225, 44));
            btnTabCuenta           = ConfigurarTabLabel("◯ Cuenta",       new Point(450, 0), new Size(225, 44));
            btnTabFichaMedica      = ConfigurarTabLabel("✚ Ficha Médica", new Point(675, 0), new Size(225, 44));
            pnlTabIndicator        = new Panel();
            pnlContentActividad    = new Panel();
            pnlActividadFilter     = new Panel();
            lblFilterLabel         = new Label();
            dtpFechaDesde          = new DateTimePicker();
            dtpFechaHasta          = new DateTimePicker();
            lblFechaDesde          = ConfigurarRangoDateLabel("a", new Point(260, 12));
            lblFechaHasta          = ConfigurarRangoDateLabel("",  new Point(410, 12));
            btnAplicarFiltro       = ConfigurarPinkChipButton("Aplicar",   new Point(430, 6),  new Size(100, 30));
            pnlActividadSubTabs    = new Panel();
            btnSubTabReservas      = ConfigurarSubTabButton("Reservas", new Point(20,  6), isActive: true);
            btnSubTabVentas        = ConfigurarSubTabButton("Ventas",   new Point(130, 6));
            btnSubTabPagos         = ConfigurarSubTabButton("Pagos",    new Point(240, 6));
            pnlActividadSubContent = new Panel();
            pnlReservasContent     = ConfigurarSubContentPanel(tabIndex: 0, visible: true);
            flpReservas            = ConfigurarFlpVertical();
            pnlVentasContent       = ConfigurarSubContentPanel(tabIndex: 1, visible: false);
            flpVentas              = ConfigurarFlpVertical();
            pnlPagosContent        = ConfigurarSubContentPanel(tabIndex: 2, visible: false);
            flpPagos               = ConfigurarFlpVertical();
            pnlContentHistorial    = new Panel();
            flpHistorial           = ConfigurarFlpVertical();
            pnlContentCuenta       = new Panel();
            pnlSaldoCard           = new Guna.UI2.WinForms.Guna2Panel();
            lblSaldoTitulo         = new Label();
            lblSaldoValor          = new Label();
            lblSaldoEstado         = new Label();
            dgvFinanciero          = new Guna.UI2.WinForms.Guna2DataGridView();
            pnlContentFichaMedica  = new Panel();
            lblAlergiasTitulo      = ConfigurarTituloSeccion("Alergias",             new Point(20, 16));
            btnAgregarAlergia      = ConfigurarPinkChipButton("+ Agregar", new Point(750, 14),  new Size(130, 30));
            flpAlergias            = new FlowLayoutPanel();
            lblCondicionesTitulo   = ConfigurarTituloSeccion("Condiciones médicas", new Point(20, 142));
            btnAgregarCondicion    = ConfigurarPinkChipButton("+ Agregar", new Point(750, 140), new Size(130, 30));
            flpCondiciones         = new FlowLayoutPanel();
            pnlConsentimiento      = new Guna.UI2.WinForms.Guna2Panel();
            lblConsentimiento      = new Label();
            chkConsentimiento      = new Guna.UI2.WinForms.Guna2CheckBox();
            btnGuardarFicha        = new Guna.UI2.WinForms.Guna2Button();
            lblNotas               = new Label();
            txtCondiciones         = new Guna.UI2.WinForms.Guna2TextBox();
            lblPreferencias        = new Label();
            txtPreferencias        = new Guna.UI2.WinForms.Guna2TextBox();

            pnlHeader.SuspendLayout();
            pnlTabs.SuspendLayout();
            pnlContentActividad.SuspendLayout();
            pnlActividadFilter.SuspendLayout();
            pnlActividadSubTabs.SuspendLayout();
            pnlActividadSubContent.SuspendLayout();
            pnlReservasContent.SuspendLayout();
            pnlVentasContent.SuspendLayout();
            pnlPagosContent.SuspendLayout();
            pnlContentHistorial.SuspendLayout();
            pnlContentCuenta.SuspendLayout();
            pnlSaldoCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFinanciero).BeginInit();
            pnlContentFichaMedica.SuspendLayout();
            pnlConsentimiento.SuspendLayout();
            SuspendLayout();

            // ── pnlHeader ─────────────────────────────────────────────────────
            pnlHeader.BackColor      = Color.Transparent;
            pnlHeader.BorderColor    = UiTheme.BorderLight;
            pnlHeader.BorderThickness = 1;
            pnlHeader.Dock           = DockStyle.Top;
            pnlHeader.FillColor      = UiTheme.CardWhite;
            pnlHeader.Size           = new Size(900, 96);
            pnlHeader.Controls.Add(btnCerrar);
            pnlHeader.Controls.Add(lblNombreCliente);
            pnlHeader.Controls.Add(lblSubtitulo);

            // btnCerrar (outline gris claro)
            btnCerrar.Anchor          = AnchorStyles.Top | AnchorStyles.Right;
            btnCerrar.BorderColor     = UiTheme.BorderLight;
            btnCerrar.BorderRadius    = 12;
            btnCerrar.BorderThickness = 1;
            btnCerrar.FillColor       = UiTheme.ButtonOutlineFill;
            btnCerrar.Font            = new Font(UiTheme.FontFamily, 10F);
            btnCerrar.ForeColor       = UiTheme.TextSecondary;
            btnCerrar.Location        = new Point(788, 24);
            btnCerrar.Size            = new Size(84, 36);
            btnCerrar.Text            = "Cancelar";

            // lblNombreCliente (título 20F Bold — custom, modal grande)
            lblNombreCliente.AutoSize  = true;
            lblNombreCliente.Font      = new Font(UiTheme.FontFamily, 20F, FontStyle.Bold);
            lblNombreCliente.ForeColor = UiTheme.TextPrimary;
            lblNombreCliente.Location  = new Point(28, 20);
            lblNombreCliente.Text      = "Nombre Cliente";

            lblSubtitulo.AutoSize  = true;
            lblSubtitulo.Font      = new Font(UiTheme.FontFamily, 9.5F);
            lblSubtitulo.ForeColor = UiTheme.TextSecondary;
            lblSubtitulo.Location  = new Point(30, 60);
            lblSubtitulo.Text      = "Historial de actividad y ficha médica";

            // ── pnlTabs (4 tab labels + indicador) ────────────────────────────
            pnlTabs.BackColor = UiTheme.CardWhite;
            pnlTabs.Dock      = DockStyle.Top;
            pnlTabs.Location  = new Point(0, 70);
            pnlTabs.Size      = new Size(900, 40);
            pnlTabs.Controls.Add(btnTabActividad);
            pnlTabs.Controls.Add(btnTabHistorial);
            pnlTabs.Controls.Add(btnTabCuenta);
            pnlTabs.Controls.Add(btnTabFichaMedica);
            pnlTabs.Controls.Add(pnlTabIndicator);

            // Indicador rosa bajo la tab activa (mueve en runtime)
            pnlTabIndicator.BackColor = PinkChipBorder;
            pnlTabIndicator.Location  = new Point(0, 44);
            pnlTabIndicator.Size      = new Size(225, 3);

            // ── pnlContentActividad (filtros + sub-tabs + sub-content) ────────
            pnlContentActividad.AutoScroll = true;
            pnlContentActividad.BackColor  = UiTheme.PageBackground;
            pnlContentActividad.Dock       = DockStyle.Fill;
            pnlContentActividad.Location   = new Point(0, 110);
            pnlContentActividad.Padding    = new Padding(0, 8, 0, 24);
            pnlContentActividad.Size       = new Size(900, 500);
            pnlContentActividad.Controls.Add(pnlActividadSubContent);
            pnlContentActividad.Controls.Add(pnlActividadSubTabs);
            pnlContentActividad.Controls.Add(pnlActividadFilter);

            // Filtro de fecha
            pnlActividadFilter.BackColor = UiTheme.CardWhite;
            pnlActividadFilter.Dock      = DockStyle.Top;
            pnlActividadFilter.Location  = new Point(0, 8);
            pnlActividadFilter.Padding   = new Padding(20, 12, 20, 12);
            pnlActividadFilter.Size      = new Size(900, 60);
            pnlActividadFilter.Controls.Add(btnAplicarFiltro);
            pnlActividadFilter.Controls.Add(lblFechaHasta);
            pnlActividadFilter.Controls.Add(dtpFechaHasta);
            pnlActividadFilter.Controls.Add(lblFechaDesde);
            pnlActividadFilter.Controls.Add(dtpFechaDesde);
            pnlActividadFilter.Controls.Add(lblFilterLabel);

            lblFilterLabel.AutoSize  = true;
            lblFilterLabel.Font      = new Font(UiTheme.FontFamily, 10F, FontStyle.Bold);
            lblFilterLabel.ForeColor = UiTheme.TextPrimary;
            lblFilterLabel.Location  = new Point(20, 12);
            lblFilterLabel.Text      = "Filtrar por fecha:";

            ConfigurarRangoDtp(dtpFechaDesde, new Point(130, 10));
            ConfigurarRangoDtp(dtpFechaHasta, new Point(280, 10));

            // Sub-tabs (Reservas / Ventas / Pagos)
            pnlActividadSubTabs.BackColor = UiTheme.CardWhite;
            pnlActividadSubTabs.Dock      = DockStyle.Top;
            pnlActividadSubTabs.Location  = new Point(0, 68);
            pnlActividadSubTabs.Size      = new Size(900, 40);
            pnlActividadSubTabs.Controls.Add(btnSubTabPagos);
            pnlActividadSubTabs.Controls.Add(btnSubTabVentas);
            pnlActividadSubTabs.Controls.Add(btnSubTabReservas);

            // Sub-content (Reservas/Ventas/Pagos)
            pnlActividadSubContent.AutoScroll = true;
            pnlActividadSubContent.BackColor  = UiTheme.PageBackground;
            pnlActividadSubContent.Dock       = DockStyle.Fill;
            pnlActividadSubContent.Location   = new Point(0, 108);
            pnlActividadSubContent.Padding    = new Padding(20, 16, 20, 24);
            pnlActividadSubContent.Size       = new Size(900, 392);
            pnlActividadSubContent.Controls.Add(pnlPagosContent);
            pnlActividadSubContent.Controls.Add(pnlVentasContent);
            pnlActividadSubContent.Controls.Add(pnlReservasContent);

            pnlReservasContent.Controls.Add(flpReservas);
            pnlVentasContent.Controls.Add(flpVentas);
            pnlPagosContent.Controls.Add(flpPagos);

            // ── pnlContentHistorial ───────────────────────────────────────────
            pnlContentHistorial.AutoScroll = true;
            pnlContentHistorial.BackColor  = UiTheme.PageBackground;
            pnlContentHistorial.Dock       = DockStyle.Fill;
            pnlContentHistorial.Location   = new Point(0, 110);
            pnlContentHistorial.Padding    = new Padding(20, 16, 20, 24);
            pnlContentHistorial.Size       = new Size(900, 500);
            pnlContentHistorial.Visible    = false;
            pnlContentHistorial.Controls.Add(flpHistorial);
            flpHistorial.Location = new Point(20, 16);

            // ── pnlContentCuenta (saldo card + dgv) ───────────────────────────
            pnlContentCuenta.AutoScroll = true;
            pnlContentCuenta.BackColor  = UiTheme.PageBackground;
            pnlContentCuenta.Dock       = DockStyle.Fill;
            pnlContentCuenta.Location   = new Point(0, 110);
            pnlContentCuenta.Padding    = new Padding(20, 16, 20, 24);
            pnlContentCuenta.Size       = new Size(900, 500);
            pnlContentCuenta.Visible    = false;
            pnlContentCuenta.Controls.Add(dgvFinanciero);
            pnlContentCuenta.Controls.Add(pnlSaldoCard);

            // pnlSaldoCard (card verde con saldo grande)
            pnlSaldoCard.BorderColor    = UiTheme.BorderLight;
            pnlSaldoCard.BorderRadius   = 20;
            pnlSaldoCard.BorderThickness = 1;
            pnlSaldoCard.FillColor      = UiTheme.BadgeGreenBg;
            pnlSaldoCard.Location       = new Point(20, 16);
            pnlSaldoCard.Size           = new Size(860, 100);
            pnlSaldoCard.Controls.Add(lblSaldoEstado);
            pnlSaldoCard.Controls.Add(lblSaldoValor);
            pnlSaldoCard.Controls.Add(lblSaldoTitulo);

            lblSaldoTitulo.AutoSize  = true;
            lblSaldoTitulo.Font      = new Font(UiTheme.FontFamily, 10F);
            lblSaldoTitulo.ForeColor = UiTheme.TextSecondary;
            lblSaldoTitulo.Location  = new Point(20, 20);
            lblSaldoTitulo.Text      = "Saldo actual";

            lblSaldoValor.AutoSize  = true;
            lblSaldoValor.Font      = new Font(UiTheme.FontFamily, 28F, FontStyle.Bold);
            lblSaldoValor.ForeColor = UiTheme.MatchaText;
            lblSaldoValor.Location  = new Point(18, 44);
            lblSaldoValor.Text      = "$0";

            lblSaldoEstado.AutoSize  = true;
            lblSaldoEstado.Font      = new Font(UiTheme.FontFamily, 10F, FontStyle.Bold);
            lblSaldoEstado.ForeColor = UiTheme.MatchaText;
            lblSaldoEstado.Location  = new Point(22, 102);
            lblSaldoEstado.Text      = "Cuenta al día";

            // dgvFinanciero — config custom (no usa DataGridViewStyler porque PageBackground + heights distintos)
            dgvFinanciero.AllowUserToAddRows    = false;
            dgvFinanciero.AllowUserToDeleteRows = false;
            dgvFinanciero.Anchor                = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvFinanciero.BackgroundColor       = UiTheme.PageBackground;
            dgvFinanciero.BorderStyle           = BorderStyle.None;
            dgvFinanciero.Location              = new Point(20, 132);
            dgvFinanciero.ReadOnly              = true;
            dgvFinanciero.RowHeadersVisible     = false;
            dgvFinanciero.Size                  = new Size(860, 340);
            dgvFinanciero.ThemeStyle.BackColor              = UiTheme.PageBackground;
            dgvFinanciero.ThemeStyle.GridColor              = UiTheme.GridLine;
            dgvFinanciero.ThemeStyle.HeaderStyle.BackColor  = UiTheme.TableHeaderBack;
            dgvFinanciero.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvFinanciero.ThemeStyle.HeaderStyle.Font       = new Font(UiTheme.FontFamily, 10F, FontStyle.Bold);
            dgvFinanciero.ThemeStyle.HeaderStyle.ForeColor  = UiTheme.TableHeaderFore;
            dgvFinanciero.ThemeStyle.HeaderStyle.Height     = 38;
            dgvFinanciero.ThemeStyle.ReadOnly               = true;
            dgvFinanciero.ThemeStyle.RowsStyle.BackColor    = Color.White;
            dgvFinanciero.ThemeStyle.RowsStyle.Font         = new Font(UiTheme.FontFamily, 10F);
            dgvFinanciero.ThemeStyle.RowsStyle.ForeColor    = UiTheme.TextPrimary;
            dgvFinanciero.ThemeStyle.RowsStyle.Height       = 36;
            dgvFinanciero.ThemeStyle.RowsStyle.SelectionBackColor = UiTheme.SelectionBack;
            dgvFinanciero.ThemeStyle.RowsStyle.SelectionForeColor = UiTheme.SelectionFore;

            // ── pnlContentFichaMedica ─────────────────────────────────────────
            pnlContentFichaMedica.AutoScroll = true;
            pnlContentFichaMedica.BackColor  = UiTheme.PageBackground;
            pnlContentFichaMedica.Dock       = DockStyle.Fill;
            pnlContentFichaMedica.Location   = new Point(0, 110);
            pnlContentFichaMedica.Padding    = new Padding(20, 16, 20, 24);
            pnlContentFichaMedica.Size       = new Size(900, 500);
            pnlContentFichaMedica.Visible    = false;
            pnlContentFichaMedica.Controls.Add(btnGuardarFicha);
            pnlContentFichaMedica.Controls.Add(txtPreferencias);
            pnlContentFichaMedica.Controls.Add(lblPreferencias);
            pnlContentFichaMedica.Controls.Add(txtCondiciones);
            pnlContentFichaMedica.Controls.Add(lblNotas);
            pnlContentFichaMedica.Controls.Add(chkConsentimiento);
            pnlContentFichaMedica.Controls.Add(pnlConsentimiento);
            pnlContentFichaMedica.Controls.Add(flpCondiciones);
            pnlContentFichaMedica.Controls.Add(btnAgregarCondicion);
            pnlContentFichaMedica.Controls.Add(lblCondicionesTitulo);
            pnlContentFichaMedica.Controls.Add(flpAlergias);
            pnlContentFichaMedica.Controls.Add(btnAgregarAlergia);
            pnlContentFichaMedica.Controls.Add(lblAlergiasTitulo);

            // flpAlergias / flpCondiciones — config reconfigurada en runtime (.cs)
            ConfigurarFlpHorizontalInicial(flpAlergias,    new Point(20,  52), new Size(860, 80));
            ConfigurarFlpHorizontalInicial(flpCondiciones, new Point(20, 178), new Size(860, 60));

            // Card de consentimientos
            pnlConsentimiento.BorderColor    = UiTheme.BorderLight;
            pnlConsentimiento.BorderRadius   = 18;
            pnlConsentimiento.BorderThickness = 1;
            pnlConsentimiento.FillColor      = UiTheme.BadgeGreenBg;
            pnlConsentimiento.Location       = new Point(20, 258);
            pnlConsentimiento.Size           = new Size(860, 66);
            pnlConsentimiento.Controls.Add(lblConsentimiento);

            lblConsentimiento.AutoSize  = true;
            lblConsentimiento.Font      = new Font(UiTheme.FontFamily, 10.5F, FontStyle.Bold);
            lblConsentimiento.ForeColor = UiTheme.BadgeGreenText;
            lblConsentimiento.Location  = new Point(18, 23);
            lblConsentimiento.Text      = "Consentimientos informados";

            // Checkbox consentimiento
            chkConsentimiento.AutoSize  = true;
            chkConsentimiento.CheckedState.BorderColor    = UiTheme.CheckboxAccent;
            chkConsentimiento.CheckedState.BorderRadius   = 2;
            chkConsentimiento.CheckedState.BorderThickness = 0;
            chkConsentimiento.CheckedState.FillColor      = UiTheme.CheckboxAccent;
            chkConsentimiento.Font      = new Font(UiTheme.FontFamily, 9.5F);
            chkConsentimiento.ForeColor = UiTheme.TextSecondary;
            chkConsentimiento.Location  = new Point(20, 340);
            chkConsentimiento.Text      = "Consentimiento informado firmado";
            chkConsentimiento.UncheckedState.BorderColor    = UiTheme.BorderLight;
            chkConsentimiento.UncheckedState.BorderRadius   = 2;
            chkConsentimiento.UncheckedState.BorderThickness = 1;
            chkConsentimiento.UncheckedState.FillColor      = Color.White;

            // Bloque notas (Condiciones + Preferencias)
            ConfigurarTituloField(lblNotas,         "Condiciones y antecedentes", new Point(20, 380));
            ConfigurarMultilineInput(txtCondiciones, new Point(20, 406), new Size(860, 56),
                                      "Rosácea, embarazo, diabetes o cualquier observación clínica");

            ConfigurarTituloField(lblPreferencias,  "Preferencias", new Point(20, 478));
            ConfigurarMultilineInput(txtPreferencias, new Point(20, 504), new Size(860, 66),
                                      "Productos, temperatura o preferencias de atención");

            // Botón guardar ficha (rosa lleno)
            btnGuardarFicha.Anchor       = AnchorStyles.Bottom | AnchorStyles.Right;
            btnGuardarFicha.BorderRadius = 12;
            btnGuardarFicha.FillColor    = PinkChipBorder;
            btnGuardarFicha.Font         = new Font(UiTheme.FontFamily, 10F, FontStyle.Bold);
            btnGuardarFicha.ForeColor    = Color.White;
            btnGuardarFicha.Location     = new Point(716, 590);
            btnGuardarFicha.Size         = new Size(164, 42);
            btnGuardarFicha.Text         = "Guardar ficha";

            // ── frmHistorialCliente ───────────────────────────────────────────
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode       = AutoScaleMode.Font;
            BackColor           = UiTheme.PageBackground;
            ClientSize          = new Size(640, 760);
            Controls.Add(pnlContentFichaMedica);
            Controls.Add(pnlContentCuenta);
            Controls.Add(pnlContentHistorial);
            Controls.Add(pnlContentActividad);
            Controls.Add(pnlTabs);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.None;
            Name            = "frmHistorialCliente";
            StartPosition   = FormStartPosition.CenterParent;
            Text            = "Historial Cliente";

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlTabs.ResumeLayout(false);
            pnlContentActividad.ResumeLayout(false);
            pnlContentActividad.PerformLayout();
            pnlActividadFilter.ResumeLayout(false);
            pnlActividadFilter.PerformLayout();
            pnlActividadSubTabs.ResumeLayout(false);
            pnlActividadSubContent.ResumeLayout(false);
            pnlActividadSubContent.PerformLayout();
            pnlReservasContent.ResumeLayout(false);
            pnlReservasContent.PerformLayout();
            pnlVentasContent.ResumeLayout(false);
            pnlVentasContent.PerformLayout();
            pnlPagosContent.ResumeLayout(false);
            pnlPagosContent.PerformLayout();
            pnlContentHistorial.ResumeLayout(false);
            pnlContentHistorial.PerformLayout();
            pnlContentCuenta.ResumeLayout(false);
            pnlContentCuenta.PerformLayout();
            pnlSaldoCard.ResumeLayout(false);
            pnlSaldoCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFinanciero).EndInit();
            pnlContentFichaMedica.ResumeLayout(false);
            pnlContentFichaMedica.PerformLayout();
            pnlConsentimiento.ResumeLayout(false);
            pnlConsentimiento.PerformLayout();
            ResumeLayout(false);
        }

        // ── Helpers locales ───────────────────────────────────────────────────

        /// <summary>Tab principal del modal (es un Label, no Button). Activo = rosa + bold; inactivo = gris.</summary>
        private static Label ConfigurarTabLabel(string text, Point location, Size size, bool isActive = false)
        {
            return new Label
            {
                Cursor    = Cursors.Hand,
                Font      = new Font(UiTheme.FontFamily, 10F, isActive ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = isActive ? Color.FromArgb(200, 100, 120) : UiTheme.TextSecondary,
                Location  = location,
                Size      = size,
                Text      = text,
                TextAlign = ContentAlignment.MiddleCenter
            };
        }

        /// <summary>Sub-tab (Reservas/Ventas/Pagos) — Button flat. Activo = rosa + bold.</summary>
        private static Button ConfigurarSubTabButton(string text, Point location, bool isActive = false)
        {
            return new Button
            {
                FlatStyle = FlatStyle.Flat,
                Font      = new Font(UiTheme.FontFamily, 10F, isActive ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = isActive ? Color.FromArgb(200, 100, 120) : UiTheme.TextSecondary,
                Location  = location,
                Size      = new Size(100, 28),
                Text      = text,
                UseVisualStyleBackColor = true
            };
        }

        /// <summary>Panel de sub-contenido (Reservas/Ventas/Pagos): autoscroll + Fill + size estándar.</summary>
        private static Panel ConfigurarSubContentPanel(int tabIndex, bool visible)
        {
            return new Panel
            {
                AutoScroll = true,
                BackColor  = UiTheme.PageBackground,
                Dock       = DockStyle.Fill,
                Location   = new Point(20, 16),
                Size       = new Size(860, 376),
                TabIndex   = tabIndex,
                Visible    = visible
            };
        }

        /// <summary>FlowLayoutPanel vertical (TopDown, sin wrap) para listas dinámicas (reservas, ventas, pagos, historial).</summary>
        private static FlowLayoutPanel ConfigurarFlpVertical()
        {
            return new FlowLayoutPanel
            {
                AutoSize      = true,
                FlowDirection = FlowDirection.TopDown,
                Location      = new Point(0, 0),
                Size          = new Size(860, 0),
                WrapContents  = false
            };
        }

        /// <summary>Config inicial de flp horizontal (alergias/condiciones) — reconfigurado en runtime.</summary>
        private static void ConfigurarFlpHorizontalInicial(FlowLayoutPanel flp, Point location, Size size)
        {
            flp.AutoSize      = true;
            flp.FlowDirection = FlowDirection.TopDown;
            flp.Location      = location;
            flp.Size          = size;
            flp.WrapContents  = false;
        }

        /// <summary>Botón pill rosa claro con borde rosa (Aplicar filtro, + Agregar alergia, + Agregar condición).</summary>
        private static Guna.UI2.WinForms.Guna2Button ConfigurarPinkChipButton(string text, Point location, Size size)
        {
            return new Guna.UI2.WinForms.Guna2Button
            {
                BorderColor     = PinkChipBorder,
                BorderRadius    = 12,
                BorderThickness = 1,
                FillColor       = PinkChipFill,
                Font            = new Font(UiTheme.FontFamily, 9F, FontStyle.Bold),
                ForeColor       = PinkChipFore,
                Location        = location,
                Size            = size,
                Text            = text
            };
        }

        /// <summary>DateTimePicker de filtro de rango (formato corto, 120x22).</summary>
        private static void ConfigurarRangoDtp(DateTimePicker dtp, Point location)
        {
            dtp.Font     = new Font(UiTheme.FontFamily, 9.5F);
            dtp.Format   = DateTimePickerFormat.Short;
            dtp.Location = location;
            dtp.Size     = new Size(120, 22);
        }

        /// <summary>Label "a"/"" para etiquetar rango de fechas (9.5F + TextSecondary).</summary>
        private static Label ConfigurarRangoDateLabel(string text, Point location)
        {
            return new Label
            {
                AutoSize  = true,
                Font      = new Font(UiTheme.FontFamily, 9.5F),
                ForeColor = UiTheme.TextSecondary,
                Location  = location,
                Text      = text
            };
        }

        /// <summary>Título de sección dentro de ficha médica (11F Bold + TextPrimary).</summary>
        private static Label ConfigurarTituloSeccion(string text, Point location)
        {
            return new Label
            {
                AutoSize  = true,
                Font      = new Font(UiTheme.FontFamily, 11F, FontStyle.Bold),
                ForeColor = UiTheme.TextPrimary,
                Location  = location,
                Text      = text
            };
        }

        /// <summary>Label de campo sobre input (10F Bold + TextPrimary, sin location preset).</summary>
        private static void ConfigurarTituloField(Label lbl, string text, Point location)
        {
            lbl.AutoSize  = true;
            lbl.Font      = new Font(UiTheme.FontFamily, 10F, FontStyle.Bold);
            lbl.ForeColor = UiTheme.TextPrimary;
            lbl.Location  = location;
            lbl.Text      = text;
        }

        /// <summary>Input multiline grande de ficha médica (radio 14 + cardWhite + placeholder).</summary>
        private static void ConfigurarMultilineInput(Guna.UI2.WinForms.Guna2TextBox txt, Point location, Size size, string placeholder)
        {
            txt.BorderColor             = UiTheme.BorderLight;
            txt.BorderRadius            = 14;
            txt.Cursor                  = Cursors.IBeam;
            txt.DefaultText             = "";
            txt.FillColor               = UiTheme.CardWhite;
            txt.FocusedState.BorderColor = UiTheme.FocusBorder;
            txt.Font                    = new Font(UiTheme.FontFamily, 10F);
            txt.ForeColor               = UiTheme.TextPrimary;
            txt.Location                = location;
            txt.Multiline               = true;
            txt.PlaceholderForeColor    = UiTheme.TextInactive;
            txt.PlaceholderText         = placeholder;
            txt.SelectedText            = "";
            txt.Size                    = size;
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel         pnlHeader;
        private Guna.UI2.WinForms.Guna2Button        btnCerrar;
        private Label                                 lblNombreCliente;
        private Label                                 lblSubtitulo;
        private Panel                                 pnlTabs;
        private Label                                 btnTabActividad;
        private Label                                 btnTabHistorial;
        private Label                                 btnTabCuenta;
        private Label                                 btnTabFichaMedica;
        private Panel                                 pnlTabIndicator;
        private Panel                                 pnlContentActividad;
        private Panel                                 pnlActividadFilter;
        private Label                                 lblFilterLabel;
        private DateTimePicker                        dtpFechaDesde;
        private DateTimePicker                        dtpFechaHasta;
        private Label                                 lblFechaDesde;
        private Label                                 lblFechaHasta;
        private Guna.UI2.WinForms.Guna2Button        btnAplicarFiltro;
        private Panel                                 pnlActividadSubTabs;
        private Button                                btnSubTabReservas;
        private Button                                btnSubTabVentas;
        private Button                                btnSubTabPagos;
        private Panel                                 pnlActividadSubContent;
        private Panel                                 pnlReservasContent;
        private FlowLayoutPanel                       flpReservas;
        private Panel                                 pnlVentasContent;
        private FlowLayoutPanel                       flpVentas;
        private Panel                                 pnlPagosContent;
        private FlowLayoutPanel                       flpPagos;
        private Panel                                 pnlContentHistorial;
        private FlowLayoutPanel                       flpHistorial;
        private Panel                                 pnlContentCuenta;
        private Guna.UI2.WinForms.Guna2Panel         pnlSaldoCard;
        private Label                                 lblSaldoTitulo;
        private Label                                 lblSaldoValor;
        private Label                                 lblSaldoEstado;
        private Guna.UI2.WinForms.Guna2DataGridView dgvFinanciero;
        private Panel                                 pnlContentFichaMedica;
        private Label                                 lblAlergiasTitulo;
        private Guna.UI2.WinForms.Guna2Button        btnAgregarAlergia;
        private FlowLayoutPanel                       flpAlergias;
        private Label                                 lblCondicionesTitulo;
        private Guna.UI2.WinForms.Guna2Button        btnAgregarCondicion;
        private FlowLayoutPanel                       flpCondiciones;
        private Guna.UI2.WinForms.Guna2Panel         pnlConsentimiento;
        private Label                                 lblConsentimiento;
        private Guna.UI2.WinForms.Guna2CheckBox      chkConsentimiento;
        private Guna.UI2.WinForms.Guna2Button        btnGuardarFicha;
        private Label                                 lblNotas;
        private Guna.UI2.WinForms.Guna2TextBox       txtCondiciones;
        private Label                                 lblPreferencias;
        private Guna.UI2.WinForms.Guna2TextBox       txtPreferencias;
    }
}
