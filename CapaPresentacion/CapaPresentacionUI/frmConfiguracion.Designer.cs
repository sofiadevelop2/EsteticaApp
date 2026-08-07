namespace CapaPresentacionUI
{
    partial class frmConfiguracion
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            var cream    = UiTheme.PageBackground;
            var white    = UiTheme.CardWhite;
            var darkText = UiTheme.TextPrimary;
            var grayText = UiTheme.TextSecondary;
            var border   = UiTheme.BorderLight;
            var inputBg  = UiTheme.InputFill;

            // ── Controls declaration ──
            pnlOuter          = new System.Windows.Forms.Panel();
            pnlNav            = new System.Windows.Forms.Panel();
            lblNavTitle       = new System.Windows.Forms.Label();
            lblNavSub         = new System.Windows.Forms.Label();
            btnNegocio        = new Guna.UI2.WinForms.Guna2Button();
            btnHorarios       = new Guna.UI2.WinForms.Guna2Button();
            btnFinanzas       = new Guna.UI2.WinForms.Guna2Button();
            pnlContent        = new System.Windows.Forms.Panel();
            lblTituloSeccion  = new System.Windows.Forms.Label();
            lblSubtituloSeccion = new System.Windows.Forms.Label();
            pnlCardOuter      = new Guna.UI2.WinForms.Guna2Panel();

            // ── Negocio panel ──
            pnlNegocio        = new System.Windows.Forms.Panel();
            lblNombreN        = new System.Windows.Forms.Label();
            txtNombre         = new Guna.UI2.WinForms.Guna2TextBox();
            lblDireccion      = new System.Windows.Forms.Label();
            txtDireccion      = new Guna.UI2.WinForms.Guna2TextBox();
            lblTelefono       = new System.Windows.Forms.Label();
            txtTelefono       = new Guna.UI2.WinForms.Guna2TextBox();
            lblEmail          = new System.Windows.Forms.Label();
            txtEmail          = new Guna.UI2.WinForms.Guna2TextBox();
            lblSitioWeb       = new System.Windows.Forms.Label();
            txtSitioWeb       = new Guna.UI2.WinForms.Guna2TextBox();
            lblCuit           = new System.Windows.Forms.Label();
            txtCuit           = new Guna.UI2.WinForms.Guna2TextBox();
            lblMoneda         = new System.Windows.Forms.Label();
            cboMoneda         = new Guna.UI2.WinForms.Guna2ComboBox();
            lblZona           = new System.Windows.Forms.Label();
            cboZona           = new Guna.UI2.WinForms.Guna2ComboBox();

            // ── Horarios panel ──
            pnlHorarios       = new System.Windows.Forms.Panel();
            lblApertura       = new System.Windows.Forms.Label();
            dtpApertura       = new Guna.UI2.WinForms.Guna2DateTimePicker();
            lblCierre         = new System.Windows.Forms.Label();
            dtpCierre         = new Guna.UI2.WinForms.Guna2DateTimePicker();
            lblIntervalo      = new System.Windows.Forms.Label();
            lblIntervaloSub   = new System.Windows.Forms.Label();
            cboIntervalo      = new Guna.UI2.WinForms.Guna2ComboBox();
            lblDiasAntic      = new System.Windows.Forms.Label();
            lblDiasAnticSub   = new System.Windows.Forms.Label();
            txtDiasAnticipacion = new Guna.UI2.WinForms.Guna2TextBox();
            lblHorasMin       = new System.Windows.Forms.Label();
            lblHorasMinSub    = new System.Windows.Forms.Label();
            txtHorasMinCancelacion = new Guna.UI2.WinForms.Guna2TextBox();

            // ── Finanzas panel ──
            pnlFinanzas       = new System.Windows.Forms.Panel();
            lblIva            = new System.Windows.Forms.Label();
            txtTasaIva        = new Guna.UI2.WinForms.Guna2TextBox();
            lblDescuento      = new System.Windows.Forms.Label();
            lblDescuentoSub   = new System.Windows.Forms.Label();
            txtDescuentoMax   = new Guna.UI2.WinForms.Guna2TextBox();
            lblAbonos         = new System.Windows.Forms.Label();
            lblAbonosSub      = new System.Windows.Forms.Label();
            togAbonos         = new Guna.UI2.WinForms.Guna2ToggleSwitch();
            lblCajaReq        = new System.Windows.Forms.Label();
            lblCajaReqSub     = new System.Windows.Forms.Label();
            togCaja           = new Guna.UI2.WinForms.Guna2ToggleSwitch();
            lblCerrarSinCaja      = new System.Windows.Forms.Label();
            lblCerrarSinCajaSub   = new System.Windows.Forms.Label();
            togCerrarSinCaja      = new Guna.UI2.WinForms.Guna2ToggleSwitch();

            // ── Transferencia panel ──
            btnTransferencia    = new Guna.UI2.WinForms.Guna2Button();
            pnlTransferencia    = new System.Windows.Forms.Panel();
            lblTransferTitular  = new System.Windows.Forms.Label();
            txtTransferTitular  = new Guna.UI2.WinForms.Guna2TextBox();
            lblTransferAlias    = new System.Windows.Forms.Label();
            txtTransferAlias    = new Guna.UI2.WinForms.Guna2TextBox();
            lblTransferCBU      = new System.Windows.Forms.Label();
            txtTransferCBU      = new Guna.UI2.WinForms.Guna2TextBox();

            // ── Footer ──
            btnGuardar        = new Guna.UI2.WinForms.Guna2Button();

            pnlOuter.SuspendLayout();
            pnlNav.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlCardOuter.SuspendLayout();
            pnlNegocio.SuspendLayout();
            pnlHorarios.SuspendLayout();
            pnlFinanzas.SuspendLayout();
            pnlTransferencia.SuspendLayout();
            SuspendLayout();

            // ── pnlOuter ──
            pnlOuter.BackColor = cream;
            pnlOuter.Dock      = System.Windows.Forms.DockStyle.Fill;
            pnlOuter.Controls.Add(pnlContent);
            pnlOuter.Controls.Add(pnlNav);

            // ── pnlNav (left sidebar 270px) ──
            pnlNav.BackColor  = white;
            pnlNav.Dock       = System.Windows.Forms.DockStyle.Left;
            pnlNav.Width      = 270;
            pnlNav.Padding    = new System.Windows.Forms.Padding(20, 28, 20, 20);
            pnlNav.Controls.Add(lblNavTitle);
            pnlNav.Controls.Add(lblNavSub);
            pnlNav.Controls.Add(btnNegocio);
            pnlNav.Controls.Add(btnHorarios);
            pnlNav.Controls.Add(btnFinanzas);
            pnlNav.Controls.Add(btnTransferencia);
            pnlNav.Controls.Add(new System.Windows.Forms.Panel
            { Dock = System.Windows.Forms.DockStyle.Right, Width = 1, BackColor = border });

            // Nav labels
            lblNavTitle.AutoSize  = true;
            lblNavTitle.Font      = new System.Drawing.Font(UiTheme.FontFamily, 14F, System.Drawing.FontStyle.Bold);
            lblNavTitle.ForeColor = darkText;
            lblNavTitle.Location  = new System.Drawing.Point(20, 28);
            lblNavTitle.Text      = "Configuración";

            lblNavSub.AutoSize  = true;
            lblNavSub.Font      = new System.Drawing.Font("Segoe UI", 8.5F);
            lblNavSub.ForeColor = grayText;
            lblNavSub.Location  = new System.Drawing.Point(20, 56);
            lblNavSub.Text      = "Ajustes del sistema";

            // Nav buttons
            void StyleNavBtn(Guna.UI2.WinForms.Guna2Button b, string text, int y)
            {
                b.BorderRadius           = 10;
                b.ButtonMode             = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
                b.FillColor              = System.Drawing.Color.Transparent;
                b.Font                   = new System.Drawing.Font("Segoe UI", 10F);
                b.ForeColor              = grayText;
                b.HoverState.FillColor   = UiTheme.SelectionBack;
                b.HoverState.ForeColor   = darkText;
                b.CheckedState.FillColor = UiTheme.SelectionBack;
                b.CheckedState.ForeColor = darkText;
                b.Location               = new System.Drawing.Point(20, y);
                b.Size                   = new System.Drawing.Size(224, 44);
                b.Text                   = text;
                b.TextAlign              = System.Windows.Forms.HorizontalAlignment.Left;
                b.Cursor                 = System.Windows.Forms.Cursors.Hand;
            }
            StyleNavBtn(btnNegocio,       "Negocio",      100);
            StyleNavBtn(btnHorarios,      "Horarios",     150);
            StyleNavBtn(btnFinanzas,      "Finanzas",     200);
            StyleNavBtn(btnTransferencia, "Transferencia", 250);
            btnNegocio.Checked = true;

            // ── pnlContent (right) ──
            pnlContent.BackColor = cream;
            pnlContent.Dock      = System.Windows.Forms.DockStyle.Fill;
            pnlContent.Padding   = new System.Windows.Forms.Padding(48, 40, 48, 40);
            pnlContent.Controls.Add(btnGuardar);
            pnlContent.Controls.Add(pnlCardOuter);
            pnlContent.Controls.Add(lblSubtituloSeccion);
            pnlContent.Controls.Add(lblTituloSeccion);

            lblTituloSeccion.AutoSize  = true;
            lblTituloSeccion.Font      = new System.Drawing.Font(UiTheme.FontFamily, 20F, System.Drawing.FontStyle.Bold);
            lblTituloSeccion.ForeColor = darkText;
            lblTituloSeccion.Location  = new System.Drawing.Point(48, 40);
            lblTituloSeccion.Text      = "Información del Negocio";

            lblSubtituloSeccion.AutoSize  = true;
            lblSubtituloSeccion.Font      = new System.Drawing.Font("Segoe UI", 9.5F);
            lblSubtituloSeccion.ForeColor = grayText;
            lblSubtituloSeccion.Location  = new System.Drawing.Point(48, 72);
            lblSubtituloSeccion.Text      = "";

            // ── pnlCardOuter (white card) ──
            pnlCardOuter.BorderRadius = 16;
            pnlCardOuter.FillColor    = white;
            pnlCardOuter.Location     = new System.Drawing.Point(48, 108);
            pnlCardOuter.Size         = new System.Drawing.Size(860, 620);
            pnlCardOuter.Padding      = new System.Windows.Forms.Padding(30, 28, 30, 28);
            pnlCardOuter.Controls.Add(pnlNegocio);
            pnlCardOuter.Controls.Add(pnlHorarios);
            pnlCardOuter.Controls.Add(pnlFinanzas);
            pnlCardOuter.Controls.Add(pnlTransferencia);

            // ── Guardar button ──
            btnGuardar.Anchor      = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            btnGuardar.BorderRadius = 12;
            btnGuardar.FillColor   = UiTheme.ButtonPrimary;
            btnGuardar.Font        = new System.Drawing.Font(UiTheme.FontFamily, 10F, System.Drawing.FontStyle.Bold);
            btnGuardar.ForeColor   = white;
            btnGuardar.HoverState.FillColor = UiTheme.BlackButtonHover;
            btnGuardar.Location    = new System.Drawing.Point(770, 686);
            btnGuardar.Size        = new System.Drawing.Size(170, 46);
            btnGuardar.Text        = "✓  Guardar Cambios";
            btnGuardar.Cursor      = System.Windows.Forms.Cursors.Hand;
            btnGuardar.Click      += BtnGuardar_Click;

            // ═══════════════════════════════════════════════
            // PANEL NEGOCIO
            // ═══════════════════════════════════════════════
            pnlNegocio.BackColor = white;
            pnlNegocio.Dock      = System.Windows.Forms.DockStyle.Fill;
            pnlNegocio.Controls.Add(lblNombreN);
            pnlNegocio.Controls.Add(txtNombre);
            pnlNegocio.Controls.Add(lblDireccion);
            pnlNegocio.Controls.Add(txtDireccion);
            pnlNegocio.Controls.Add(lblTelefono);
            pnlNegocio.Controls.Add(txtTelefono);
            pnlNegocio.Controls.Add(lblEmail);
            pnlNegocio.Controls.Add(txtEmail);
            pnlNegocio.Controls.Add(lblSitioWeb);
            pnlNegocio.Controls.Add(txtSitioWeb);
            pnlNegocio.Controls.Add(lblCuit);
            pnlNegocio.Controls.Add(txtCuit);
            pnlNegocio.Controls.Add(lblMoneda);
            pnlNegocio.Controls.Add(cboMoneda);
            pnlNegocio.Controls.Add(lblZona);
            pnlNegocio.Controls.Add(cboZona);

            void MkLabel(System.Windows.Forms.Label lbl, string text, int x, int y)
            {
                lbl.AutoSize  = true;
                lbl.Font      = new System.Drawing.Font(UiTheme.FontFamily, 9F, System.Drawing.FontStyle.Bold);
                lbl.ForeColor = darkText;
                lbl.Location  = new System.Drawing.Point(x, y);
                lbl.Text      = text;
            }
            void MkTxt(Guna.UI2.WinForms.Guna2TextBox t, int x, int y, int w = 780, string ph = "")
            {
                t.BorderRadius             = 10;
                t.BorderColor              = border;
                t.BorderThickness          = 1;
                t.FillColor                = inputBg;
                t.FocusedState.BorderColor = UiTheme.FocusBorder;
                t.Font                     = new System.Drawing.Font("Segoe UI", 10F);
                t.ForeColor                = darkText;
                t.Location                 = new System.Drawing.Point(x, y);
                t.Size                     = new System.Drawing.Size(w, 42);
                t.PlaceholderText          = ph;
            }

            MkLabel(lblNombreN, "Nombre del Negocio", 0, 0);
            MkTxt(txtNombre, 0, 22, 800);

            MkLabel(lblDireccion, "Dirección", 0, 84);
            MkTxt(txtDireccion, 0, 106, 800, "Dirección completa");

            // Row: Teléfono | Email
            MkLabel(lblTelefono, "Teléfono", 0, 168);
            MkTxt(txtTelefono, 0, 190, 380, "+54 11 ...");
            MkLabel(lblEmail, "Email", 400, 168);
            MkTxt(txtEmail, 400, 190, 400, "email@negocio.com");

            // Row: Sitio Web | CUIT
            MkLabel(lblSitioWeb, "Sitio Web", 0, 252);
            MkTxt(txtSitioWeb, 0, 274, 380, "www.negocio.com");
            MkLabel(lblCuit, "CUIT / RUT", 400, 252);
            MkTxt(txtCuit, 400, 274, 400, "30-00000000-0");

            // Row: Moneda | Zona
            MkLabel(lblMoneda, "Moneda", 0, 336);
            MkLabel(lblZona, "Zona Horaria", 400, 336);

            void MkCombo(Guna.UI2.WinForms.Guna2ComboBox c, int x, int y, int w, string[] items)
            {
                c.BorderRadius             = 10;
                c.BorderColor              = border;
                c.DrawMode                 = System.Windows.Forms.DrawMode.OwnerDrawFixed;
                c.DropDownStyle            = System.Windows.Forms.ComboBoxStyle.DropDownList;
                c.FillColor                = inputBg;
                c.FocusedState.BorderColor = UiTheme.FocusBorder;
                c.Font                     = new System.Drawing.Font("Segoe UI", 10F);
                c.ForeColor                = darkText;
                c.ItemHeight               = 32;
                c.Items.AddRange(items);
                c.Location                 = new System.Drawing.Point(x, y);
                c.Size                     = new System.Drawing.Size(w, 42);
            }

            MkCombo(cboMoneda, 0, 358, 380, new[] { "ARS - Peso Argentino", "USD - Dólar", "EUR - Euro", "UYU - Peso Uruguayo" });
            MkCombo(cboZona, 400, 358, 400, new[] { "Buenos Aires (UTC-3)", "Santiago (UTC-4)", "Montevideo (UTC-3)", "Lima (UTC-5)" });

            // ═══════════════════════════════════════════════
            // PANEL HORARIOS
            // ═══════════════════════════════════════════════
            pnlHorarios.BackColor = white;
            pnlHorarios.Dock      = System.Windows.Forms.DockStyle.Fill;
            pnlHorarios.Visible   = false;
            pnlHorarios.Controls.Add(lblApertura);
            pnlHorarios.Controls.Add(dtpApertura);
            pnlHorarios.Controls.Add(lblCierre);
            pnlHorarios.Controls.Add(dtpCierre);
            pnlHorarios.Controls.Add(lblIntervalo);
            pnlHorarios.Controls.Add(lblIntervaloSub);
            pnlHorarios.Controls.Add(cboIntervalo);
            pnlHorarios.Controls.Add(lblDiasAntic);
            pnlHorarios.Controls.Add(lblDiasAnticSub);
            pnlHorarios.Controls.Add(txtDiasAnticipacion);
            pnlHorarios.Controls.Add(lblHorasMin);
            pnlHorarios.Controls.Add(lblHorasMinSub);
            pnlHorarios.Controls.Add(txtHorasMinCancelacion);

            // Row 1: Apertura | Cierre
            MkLabel(lblApertura, "Hora de Apertura", 0, 0);
            dtpApertura.BorderRadius    = 10;
            dtpApertura.BorderColor     = border;
            dtpApertura.FillColor       = inputBg;
            dtpApertura.Font            = new System.Drawing.Font("Segoe UI", 10F);
            dtpApertura.Format          = System.Windows.Forms.DateTimePickerFormat.Time;
            dtpApertura.ShowUpDown      = true;
            dtpApertura.Location        = new System.Drawing.Point(0, 22);
            dtpApertura.Size            = new System.Drawing.Size(370, 42);

            MkLabel(lblCierre, "Hora de Cierre", 400, 0);
            dtpCierre.BorderRadius      = 10;
            dtpCierre.BorderColor       = border;
            dtpCierre.FillColor         = inputBg;
            dtpCierre.Font              = new System.Drawing.Font("Segoe UI", 10F);
            dtpCierre.Format            = System.Windows.Forms.DateTimePickerFormat.Time;
            dtpCierre.ShowUpDown        = true;
            dtpCierre.Location          = new System.Drawing.Point(400, 22);
            dtpCierre.Size              = new System.Drawing.Size(370, 42);

            // Intervalo
            MkLabel(lblIntervalo, "Intervalo de Turnos (minutos)", 0, 76);
            lblIntervaloSub.AutoSize  = true;
            lblIntervaloSub.Font      = new System.Drawing.Font("Segoe UI", 8.5F);
            lblIntervaloSub.ForeColor = grayText;
            lblIntervaloSub.Location  = new System.Drawing.Point(0, 96);
            lblIntervaloSub.Text      = "Granularidad mínima para agendar turnos";
            MkCombo(cboIntervalo, 0, 116, 780, new[] { "15 minutos", "20 minutos", "30 minutos", "45 minutos", "60 minutos" });

            // Días anticipación
            MkLabel(lblDiasAntic, "Días de anticipación para reservas", 0, 172);
            lblDiasAnticSub.AutoSize  = true;
            lblDiasAnticSub.Font      = new System.Drawing.Font("Segoe UI", 8.5F);
            lblDiasAnticSub.ForeColor = grayText;
            lblDiasAnticSub.Location  = new System.Drawing.Point(0, 192);
            lblDiasAnticSub.Text      = "Máximo de días en el futuro para agendar";
            MkTxt(txtDiasAnticipacion, 0, 212, 780);

            // Horas mínimas
            MkLabel(lblHorasMin, "Horas mínimas para cancelar", 0, 268);
            lblHorasMinSub.AutoSize  = true;
            lblHorasMinSub.Font      = new System.Drawing.Font("Segoe UI", 8.5F);
            lblHorasMinSub.ForeColor = grayText;
            lblHorasMinSub.Location  = new System.Drawing.Point(0, 288);
            lblHorasMinSub.Text      = "Tiempo mínimo de anticipación para cancelar sin penalidad";
            MkTxt(txtHorasMinCancelacion, 0, 308, 780);

            // ═══════════════════════════════════════════════
            // PANEL FINANZAS
            // ═══════════════════════════════════════════════
            pnlFinanzas.BackColor = white;
            pnlFinanzas.Dock      = System.Windows.Forms.DockStyle.Fill;
            pnlFinanzas.Visible   = false;
            pnlFinanzas.Controls.Add(lblIva);
            pnlFinanzas.Controls.Add(txtTasaIva);
            pnlFinanzas.Controls.Add(lblDescuento);
            pnlFinanzas.Controls.Add(lblDescuentoSub);
            pnlFinanzas.Controls.Add(txtDescuentoMax);
            pnlFinanzas.Controls.Add(lblAbonos);
            pnlFinanzas.Controls.Add(lblAbonosSub);
            pnlFinanzas.Controls.Add(togAbonos);
            pnlFinanzas.Controls.Add(lblCajaReq);
            pnlFinanzas.Controls.Add(lblCajaReqSub);
            pnlFinanzas.Controls.Add(togCaja);
            pnlFinanzas.Controls.Add(lblCerrarSinCaja);
            pnlFinanzas.Controls.Add(lblCerrarSinCajaSub);
            pnlFinanzas.Controls.Add(togCerrarSinCaja);

            // Row 1: IVA | Descuento
            MkLabel(lblIva, "Tasa de IVA / Impuesto (%)", 0, 0);
            MkTxt(txtTasaIva, 0, 22, 370);

            MkLabel(lblDescuento, "Descuento máximo permitido (%)", 400, 0);
            lblDescuentoSub.AutoSize  = true;
            lblDescuentoSub.Font      = new System.Drawing.Font("Segoe UI", 8F);
            lblDescuentoSub.ForeColor = grayText;
            lblDescuentoSub.Location  = new System.Drawing.Point(400, 22);
            lblDescuentoSub.Text      = "Porcentaje máximo que puede aplicar un operador";
            MkTxt(txtDescuentoMax, 400, 42, 370);

            // Toggle: Pagos parciales
            MkLabel(lblAbonos, "Permitir pagos parciales (abonos)", 0, 96);
            lblAbonosSub.AutoSize  = true;
            lblAbonosSub.Font      = new System.Drawing.Font("Segoe UI", 8.5F);
            lblAbonosSub.ForeColor = grayText;
            lblAbonosSub.Location  = new System.Drawing.Point(0, 116);
            lblAbonosSub.Text      = "Habilita el registro de pagos parciales y cuentas corrientes";

            togAbonos.CheckedState.FillColor   = UiTheme.CheckboxAccent;
            togAbonos.UncheckedState.FillColor = UiTheme.CheckboxNeutral;
            togAbonos.Location = new System.Drawing.Point(700, 96);
            togAbonos.Size     = new System.Drawing.Size(60, 28);

            // Toggle: Requerir caja
            MkLabel(lblCajaReq, "Requerir sesión de caja abierta", 0, 150);
            lblCajaReqSub.AutoSize  = true;
            lblCajaReqSub.Font      = new System.Drawing.Font("Segoe UI", 8.5F);
            lblCajaReqSub.ForeColor = grayText;
            lblCajaReqSub.Location  = new System.Drawing.Point(0, 170);
            lblCajaReqSub.Text      = "Bloquear ventas si no hay una sesión de caja activa";

            togCaja.CheckedState.FillColor   = UiTheme.CheckboxAccent;
            togCaja.UncheckedState.FillColor = UiTheme.CheckboxNeutral;
            togCaja.Location = new System.Drawing.Point(700, 150);
            togCaja.Size     = new System.Drawing.Size(60, 28);

            // Toggle: Permitir cerrar sesión sin caja cerrada
            MkLabel(lblCerrarSinCaja, "Permitir cerrar sesión sin caja cerrada", 0, 204);
            lblCerrarSinCajaSub.AutoSize  = true;
            lblCerrarSinCajaSub.Font      = new System.Drawing.Font("Segoe UI", 8.5F);
            lblCerrarSinCajaSub.ForeColor = grayText;
            lblCerrarSinCajaSub.Location  = new System.Drawing.Point(0, 224);
            lblCerrarSinCajaSub.Text      = "El dueño puede habilitar esto para que el personal pueda cerrar sesión aunque la caja siga abierta";

            togCerrarSinCaja.CheckedState.FillColor   = UiTheme.CheckboxAccent;
            togCerrarSinCaja.UncheckedState.FillColor = UiTheme.CheckboxNeutral;
            togCerrarSinCaja.Location = new System.Drawing.Point(700, 204);
            togCerrarSinCaja.Size     = new System.Drawing.Size(60, 28);

            // Alert note
            // ═══════════════════════════════════════════════
            // PANEL TRANSFERENCIA
            // ═══════════════════════════════════════════════
            pnlTransferencia.BackColor = white;
            pnlTransferencia.Dock      = System.Windows.Forms.DockStyle.Fill;
            pnlTransferencia.Visible   = false;
            pnlTransferencia.Controls.Add(lblTransferTitular);
            pnlTransferencia.Controls.Add(txtTransferTitular);
            pnlTransferencia.Controls.Add(lblTransferAlias);
            pnlTransferencia.Controls.Add(txtTransferAlias);
            pnlTransferencia.Controls.Add(lblTransferCBU);
            pnlTransferencia.Controls.Add(txtTransferCBU);

            MkLabel(lblTransferTitular, "Titular", 0, 0);
            MkTxt(txtTransferTitular, 0, 22, 800, "Salón Bella Vista");

            MkLabel(lblTransferAlias, "Alias", 0, 76);
            MkTxt(txtTransferAlias, 0, 98, 800, "salon.bellavista.mp");

            MkLabel(lblTransferCBU, "CBU", 0, 152);
            MkTxt(txtTransferCBU, 0, 174, 800, "0000003100012345678901");

            // ── Form ──
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            BackColor           = cream;
            ClientSize          = new System.Drawing.Size(1200, 800);
            Controls.Add(pnlOuter);
            Font                = new System.Drawing.Font("Segoe UI", 9.5F);
            FormBorderStyle     = System.Windows.Forms.FormBorderStyle.None;
            Name                = "frmConfiguracion";
            Text                = "Configuración";

            pnlOuter.ResumeLayout(false);
            pnlNav.ResumeLayout(false);
            pnlNav.PerformLayout();
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            pnlCardOuter.ResumeLayout(false);
            pnlNegocio.ResumeLayout(false);
            pnlNegocio.PerformLayout();
            pnlHorarios.ResumeLayout(false);
            pnlHorarios.PerformLayout();
            pnlFinanzas.ResumeLayout(false);
            pnlFinanzas.PerformLayout();
            pnlTransferencia.ResumeLayout(false);
            pnlTransferencia.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlOuter;
        private System.Windows.Forms.Panel pnlNav;
        private System.Windows.Forms.Label lblNavTitle;
        private System.Windows.Forms.Label lblNavSub;
        private Guna.UI2.WinForms.Guna2Button btnNegocio;
        private Guna.UI2.WinForms.Guna2Button btnHorarios;
        private Guna.UI2.WinForms.Guna2Button btnFinanzas;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Label lblTituloSeccion;
        private System.Windows.Forms.Label lblSubtituloSeccion;
        private Guna.UI2.WinForms.Guna2Panel pnlCardOuter;

        // Negocio
        private System.Windows.Forms.Panel pnlNegocio;
        private System.Windows.Forms.Label lblNombreN;
        private Guna.UI2.WinForms.Guna2TextBox txtNombre;
        private System.Windows.Forms.Label lblDireccion;
        private Guna.UI2.WinForms.Guna2TextBox txtDireccion;
        private System.Windows.Forms.Label lblTelefono;
        private Guna.UI2.WinForms.Guna2TextBox txtTelefono;
        private System.Windows.Forms.Label lblEmail;
        private Guna.UI2.WinForms.Guna2TextBox txtEmail;
        private System.Windows.Forms.Label lblSitioWeb;
        private Guna.UI2.WinForms.Guna2TextBox txtSitioWeb;
        private System.Windows.Forms.Label lblCuit;
        private Guna.UI2.WinForms.Guna2TextBox txtCuit;
        private System.Windows.Forms.Label lblMoneda;
        private Guna.UI2.WinForms.Guna2ComboBox cboMoneda;
        private System.Windows.Forms.Label lblZona;
        private Guna.UI2.WinForms.Guna2ComboBox cboZona;

        // Horarios
        private System.Windows.Forms.Panel pnlHorarios;
        private System.Windows.Forms.Label lblApertura;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpApertura;
        private System.Windows.Forms.Label lblCierre;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpCierre;
        private System.Windows.Forms.Label lblIntervalo;
        private System.Windows.Forms.Label lblIntervaloSub;
        private Guna.UI2.WinForms.Guna2ComboBox cboIntervalo;
        private System.Windows.Forms.Label lblDiasAntic;
        private System.Windows.Forms.Label lblDiasAnticSub;
        private Guna.UI2.WinForms.Guna2TextBox txtDiasAnticipacion;
        private System.Windows.Forms.Label lblHorasMin;
        private System.Windows.Forms.Label lblHorasMinSub;
        private Guna.UI2.WinForms.Guna2TextBox txtHorasMinCancelacion;

        // Finanzas
        private System.Windows.Forms.Panel pnlFinanzas;
        private System.Windows.Forms.Label lblIva;
        private Guna.UI2.WinForms.Guna2TextBox txtTasaIva;
        private System.Windows.Forms.Label lblDescuento;
        private System.Windows.Forms.Label lblDescuentoSub;
        private Guna.UI2.WinForms.Guna2TextBox txtDescuentoMax;
        private System.Windows.Forms.Label lblAbonos;
        private System.Windows.Forms.Label lblAbonosSub;
        private Guna.UI2.WinForms.Guna2ToggleSwitch togAbonos;
        private System.Windows.Forms.Label lblCajaReq;
        private System.Windows.Forms.Label lblCajaReqSub;
        private Guna.UI2.WinForms.Guna2ToggleSwitch togCaja;
        private System.Windows.Forms.Label lblCerrarSinCaja;
        private System.Windows.Forms.Label lblCerrarSinCajaSub;
        private Guna.UI2.WinForms.Guna2ToggleSwitch togCerrarSinCaja;
        // Transferencia
        private Guna.UI2.WinForms.Guna2Button btnTransferencia;
        private System.Windows.Forms.Panel pnlTransferencia;
        private System.Windows.Forms.Label lblTransferTitular;
        private Guna.UI2.WinForms.Guna2TextBox txtTransferTitular;
        private System.Windows.Forms.Label lblTransferAlias;
        private Guna.UI2.WinForms.Guna2TextBox txtTransferAlias;
        private System.Windows.Forms.Label lblTransferCBU;
        private Guna.UI2.WinForms.Guna2TextBox txtTransferCBU;

        // Footer
        private Guna.UI2.WinForms.Guna2Button btnGuardar;
    }
}
