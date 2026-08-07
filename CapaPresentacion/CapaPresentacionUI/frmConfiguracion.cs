using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using CapaDeNegocio.Services;
using CapaEntidad.Config;
using CapaEntidad.Enums;
using CapaPresentacionUI.Base;

namespace CapaPresentacionUI
{
    public partial class frmConfiguracion : SecureForm
    {
        private AppConfigData _cfg;
        private string _seccionActual = "Negocio";
        private Panel? _pnlConfigUnificada;
        private const int ContentLeft = 42;
        private const int ContentTop = 132;
        private const int ContentRight = 42;
        private const int ContentBottomForActions = 42;
        private Label lblLogoLocal = null!;
        private Label lblLogoLocalSub = null!;
        private PictureBox picLogoLocal = null!;
        private Guna2Button btnSeleccionarLogo = null!;
        private Guna2Button btnQuitarLogo = null!;

        public frmConfiguracion(PermissionService permissionService)
            : base(permissionService)
        {
            InitializeComponent();
            _cfg = ConfigManager.Load();

            ConfigurarPantallaUnica();
            this.Load += (s, e) =>
            {
                this.Dock = DockStyle.Fill;
                CargarDatosEnVista();
            };
        }

        private void ConfigurarPantallaUnica()
        {
            pnlNav.Visible = false;
            pnlNav.Width = 0;

            pnlContent.Controls.Remove(pnlCardOuter);
            pnlContent.BackColor = UiTheme.PageBackground;
            pnlContent.Padding = new Padding(ContentLeft, 28, ContentRight, ContentBottomForActions);

            lblTituloSeccion.Text = "Configuracion del sistema";
            lblSubtituloSeccion.Text = "Datos generales, horarios y parametros operativos del negocio";
            lblTituloSeccion.Location = new Point(ContentLeft, 26);
            lblSubtituloSeccion.Location = new Point(ContentLeft, 76);

            _pnlConfigUnificada = new Panel
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AutoScroll = true,
                BackColor = UiTheme.PageBackground,
                Location = new Point(ContentLeft, ContentTop),
                Size = new Size(
                    Math.Max(920, pnlContent.ClientSize.Width - ContentLeft - ContentRight),
                    Math.Max(480, pnlContent.ClientSize.Height - ContentTop - ContentBottomForActions))
            };
            pnlContent.Controls.Add(_pnlConfigUnificada);

            btnGuardar.Text = "Guardar";
            btnGuardar.Size = new Size(190, 44);
            btnGuardar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            pnlContent.Controls.Remove(btnGuardar);
            CrearControlesLogo();

            AgregarPantallaUnica();
            pnlContent.Resize += (s, e) => AjustarPantallaUnica();
            AjustarPantallaUnica();
        }

        private void AgregarPantallaUnica()
        {
            if (_pnlConfigUnificada == null) return;
            var p = _pnlConfigUnificada;

            p.Controls.Clear();
            p.Controls.AddRange(new Control[]
            {
                CrearTituloSeccion("Datos del negocio", 0, 0),
                lblNombreN, txtNombre,
                lblDireccion, txtDireccion,
                lblLogoLocal, lblLogoLocalSub, picLogoLocal, btnSeleccionarLogo, btnQuitarLogo,
                lblTelefono, txtTelefono,
                lblEmail, txtEmail,
                lblCuit, txtCuit,
                lblMoneda, cboMoneda,
                lblZona, cboZona,

                CrearTituloSeccion("Operacion", 0, 0),
                lblApertura, dtpApertura,
                lblCierre, dtpCierre,

                CrearTituloSeccion("Finanzas", 0, 0),
                lblIva, txtTasaIva,
                lblDescuento, lblDescuentoSub, txtDescuentoMax,
                lblAbonos, lblAbonosSub, togAbonos,
                lblCajaReq, lblCajaReqSub, togCaja,
                lblCerrarSinCaja, lblCerrarSinCajaSub, togCerrarSinCaja,
                btnGuardar
            });

            // Se mantienen fuera de la pantalla unica, pero se siguen guardando si existen datos.
            txtSitioWeb.Visible = false;
            lblSitioWeb.Visible = false;
            txtTransferTitular.Visible = false;
            txtTransferAlias.Visible = false;
            txtTransferCBU.Visible = false;
        }

        private void CrearControlesLogo()
        {
            lblLogoLocal = CrearTituloSeccion("Foto del local", 0, 0);
            lblLogoLocal.Font = new Font(UiTheme.FontFamily, 10F, FontStyle.Bold);
            lblLogoLocalSub = new Label
            {
                Text = "Se muestra en la pantalla de inicio de sesión.",
                AutoSize = false,
                Font = new Font("Segoe UI", 9F),
                ForeColor = UiTheme.TextSecondary
            };
            picLogoLocal = new PictureBox
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            btnSeleccionarLogo = new Guna2Button { Text = "Subir imagen", Cursor = Cursors.Hand };
            UiButtonStyles.Apply(btnSeleccionarLogo, UiButtonKind.Primary);
            btnSeleccionarLogo.Click += BtnSeleccionarLogo_Click;

            btnQuitarLogo = new Guna2Button { Text = "Quitar", Cursor = Cursors.Hand };
            UiButtonStyles.Apply(btnQuitarLogo, UiButtonKind.Ghost);
            btnQuitarLogo.Click += BtnQuitarLogo_Click;
        }

        private static Label CrearTituloSeccion(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Font = new Font(UiTheme.FontFamily, 12F, FontStyle.Bold),
                ForeColor = UiTheme.TextPrimary,
                Location = new Point(x, y)
            };
        }

        private void AjustarPantallaUnica()
        {
            if (_pnlConfigUnificada == null) return;

            _pnlConfigUnificada.Location = new Point(ContentLeft, ContentTop);
            _pnlConfigUnificada.Size = new Size(
                Math.Max(760, pnlContent.ClientSize.Width - ContentLeft - ContentRight),
                Math.Max(420, pnlContent.ClientSize.Height - ContentTop - ContentBottomForActions));

            int w = Math.Min(1600, Math.Max(920, _pnlConfigUnificada.ClientSize.Width - 24));
            int sectionGap = 64;
            int leftW = (w - sectionGap) / 2;
            int rightW = leftW;
            int fieldGap = 32;
            int leftColW = (leftW - fieldGap) / 2;
            int xLeft = 4;
            int xRight = xLeft + leftW + sectionGap;
            int xLeft2 = xLeft + leftColW + fieldGap;
            int yLeft = 4;
            int yRight = 4;

            var sectionTitles = _pnlConfigUnificada.Controls.OfType<Label>()
                .Where(l => l.Font.SizeInPoints == 12F)
                .ToArray();

            sectionTitles[0].Location = new Point(xLeft, yLeft);
            yLeft += 40;
            PosCampo(lblNombreN, txtNombre, xLeft, yLeft, leftW); yLeft += 86;
            PosCampo(lblDireccion, txtDireccion, xLeft, yLeft, leftW); yLeft += 86;
            PosLogo(xLeft, yLeft, leftW); yLeft += 124;
            PosCampo(lblTelefono, txtTelefono, xLeft, yLeft, leftColW);
            PosCampo(lblEmail, txtEmail, xLeft2, yLeft, leftColW); yLeft += 86;
            PosCampo(lblCuit, txtCuit, xLeft, yLeft, leftColW);
            PosCampo(lblMoneda, cboMoneda, xLeft2, yLeft, leftColW); yLeft += 86;
            PosCampo(lblZona, cboZona, xLeft, yLeft, leftColW); yLeft += 92;

            sectionTitles[1].Location = new Point(xLeft, yLeft);
            yLeft += 40;
            PosCampo(lblApertura, dtpApertura, xLeft, yLeft, leftColW);
            PosCampo(lblCierre, dtpCierre, xLeft2, yLeft, leftColW); yLeft += 92;

            sectionTitles[2].Location = new Point(xRight, yRight);
            yRight += 40;
            PosCampo(lblIva, txtTasaIva, xRight, yRight, rightW);
            yRight += 86;
            lblDescuento.Location = new Point(xRight, yRight);
            lblDescuento.ForeColor = UiTheme.TextPrimary;
            lblDescuentoSub.Location = new Point(xRight, yRight + 24);
            lblDescuentoSub.Width = rightW;
            txtDescuentoMax.Location = new Point(xRight, yRight + 52);
            txtDescuentoMax.Size = new Size(rightW, 42);
            yRight += 106;

            PosToggle(lblAbonos, lblAbonosSub, togAbonos, xRight, yRight, rightW); yRight += 68;
            PosToggle(lblCajaReq, lblCajaReqSub, togCaja, xRight, yRight, rightW); yRight += 68;
            PosToggle(lblCerrarSinCaja, lblCerrarSinCajaSub, togCerrarSinCaja, xRight, yRight, rightW); yRight += 86;

            btnGuardar.Location = new Point(xRight + rightW - btnGuardar.Width, yRight);
            int contentHeight = Math.Max(yLeft, yRight + btnGuardar.Height);
            _pnlConfigUnificada.AutoScrollMinSize = new Size(0, contentHeight + 36);
        }

        private void PosLogo(int x, int y, int w)
        {
            lblLogoLocal.Location = new Point(x, y);
            lblLogoLocalSub.Location = new Point(x, y + 24);
            lblLogoLocalSub.Size = new Size(Math.Max(240, w - 270), 22);
            picLogoLocal.Location = new Point(x, y + 54);
            picLogoLocal.Size = new Size(104, 58);
            btnSeleccionarLogo.Location = new Point(x + 128, y + 62);
            btnSeleccionarLogo.Size = new Size(150, 40);
            btnQuitarLogo.Location = new Point(x + 292, y + 62);
            btnQuitarLogo.Size = new Size(110, 40);
        }

        private static void PosCampo(Label lbl, Control ctl, int x, int y, int w)
        {
            lbl.Location = new Point(x, y);
            lbl.ForeColor = UiTheme.TextPrimary;
            ctl.Location = new Point(x, y + 28);
            ctl.Size = new Size(w, 42);
            ctl.BackColor = UiTheme.PageBackground;
        }

        private static void PosToggle(Label lbl, Label sub, Control tog, int x, int y, int w)
        {
            lbl.Location = new Point(x, y);
            sub.Location = new Point(x, y + 24);
            sub.Width = Math.Max(220, w - 90);
            tog.Location = new Point(x + w - 72, y + 12);
        }

        // ─────────────────────────── NAV ───────────────────────────

        private void ConfigurarNav()
        {
            btnNegocio.Click        += (s, e) => MostrarSeccion("Negocio");
            btnHorarios.Click       += (s, e) => MostrarSeccion("Horarios");
            btnFinanzas.Click       += (s, e) => MostrarSeccion("Finanzas");
            btnTransferencia.Click  += (s, e) => MostrarSeccion("Transferencia");
        }

        private void MostrarSeccion(string seccion)
        {
            _seccionActual = seccion;

            // Update nav styles
            var all = new[] { btnNegocio, btnHorarios, btnFinanzas, btnTransferencia };
            foreach (var b in all)
            {
                b.FillColor = Color.Transparent;
                b.ForeColor = UiTheme.TextSecondary;
                b.HoverState.FillColor = UiTheme.SelectionBack;
                b.HoverState.ForeColor = UiTheme.TextPrimary;
                b.CheckedState.FillColor = UiTheme.SelectionBack;
                b.CheckedState.ForeColor = UiTheme.TextPrimary;
            }
            var active = seccion switch
            {
                "Negocio"       => btnNegocio,
                "Horarios"      => btnHorarios,
                "Finanzas"      => btnFinanzas,
                "Transferencia" => btnTransferencia,
                _               => btnNegocio
            };
            active.Checked = true;

            // Show correct panel
            pnlNegocio.Visible       = seccion == "Negocio";
            pnlHorarios.Visible      = seccion == "Horarios";
            pnlFinanzas.Visible      = seccion == "Finanzas";
            pnlTransferencia.Visible = seccion == "Transferencia";

            // Update header
            switch (seccion)
            {
                case "Negocio":
                    lblTituloSeccion.Text    = "Información del Negocio";
                    lblSubtituloSeccion.Text = "Datos generales del salón que aparecen en documentos y comunicaciones.";
                    break;
                case "Horarios":
                    lblTituloSeccion.Text    = "Configuración de Horarios";
                    lblSubtituloSeccion.Text = "Define los horarios de atención y parámetros de reservas.";
                    break;
                case "Finanzas":
                    lblTituloSeccion.Text    = "Configuración Financiera";
                    lblSubtituloSeccion.Text = "Parámetros de facturación, pagos y caja.";
                    break;
                case "Transferencia":
                    lblTituloSeccion.Text    = "Datos de Transferencia Bancaria";
                    lblSubtituloSeccion.Text = "Datos del titular, alias y CBU que se muestran al cobrar con transferencia.";
                    break;
            }

            CargarDatosEnVista();
        }

        // ─────────────────────────── CARGAR ───────────────────────────

        private void CargarDatosEnVista()
        {
            // Negocio
            txtNombre.Text      = _cfg.NombreNegocio;
            txtDireccion.Text   = _cfg.Direccion;
            txtTelefono.Text    = _cfg.Telefono;
            txtEmail.Text       = _cfg.Email;
            txtSitioWeb.Text    = _cfg.SitioWeb;
            txtCuit.Text        = _cfg.Cuit;
            cboMoneda.Text      = _cfg.Moneda;
            cboZona.Text        = _cfg.ZonaHoraria;

            // Horarios
            if (TimeSpan.TryParse(_cfg.HoraApertura, out var ap)) dtpApertura.Value = DateTime.Today.Add(ap);
            if (TimeSpan.TryParse(_cfg.HoraCierre,   out var ci)) dtpCierre.Value   = DateTime.Today.Add(ci);
            cboIntervalo.Text   = $"{_cfg.IntervaloTurnos} minutos";
            txtDiasAnticipacion.Text     = _cfg.DiasAnticipacion.ToString();
            txtHorasMinCancelacion.Text  = _cfg.HorasMinCancelacion.ToString();

            // Finanzas
            txtTasaIva.Text     = _cfg.TasaIva.ToString("F0");
            txtDescuentoMax.Text = _cfg.DescuentoMax.ToString("F0");
            togAbonos.Checked   = _cfg.PermitirAbonos;
            togCaja.Checked     = _cfg.RequiereCajaAbierta;
            togCerrarSinCaja.Checked = _cfg.PermitirCerrarSesionSinCaja;
            CargarPreviewLogo();

            // Transferencia
            txtTransferTitular.Text = _cfg.TransferTitular;
            txtTransferAlias.Text   = _cfg.TransferAlias;
            txtTransferCBU.Text     = _cfg.TransferCBU;
        }

        // ─────────────────────────── GUARDAR ───────────────────────────

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            // Negocio
            _cfg.NombreNegocio  = txtNombre.Text.Trim();
            _cfg.Direccion      = txtDireccion.Text.Trim();
            _cfg.Telefono       = txtTelefono.Text.Trim();
            _cfg.Email          = txtEmail.Text.Trim();
            _cfg.SitioWeb       = txtSitioWeb.Text.Trim();
            _cfg.LogoLocalPath  = _cfg.LogoLocalPath?.Trim() ?? "";
            _cfg.Cuit           = txtCuit.Text.Trim();
            _cfg.Moneda         = cboMoneda.Text;
            _cfg.ZonaHoraria    = cboZona.Text;

            // Horarios
            _cfg.HoraApertura   = dtpApertura.Value.ToString("HH:mm");
            _cfg.HoraCierre     = dtpCierre.Value.ToString("HH:mm");
            if (int.TryParse(cboIntervalo.Text.Replace(" minutos","").Trim(), out int interv)) _cfg.IntervaloTurnos = interv;
            if (int.TryParse(txtDiasAnticipacion.Text, out int dias)) _cfg.DiasAnticipacion = dias;
            if (int.TryParse(txtHorasMinCancelacion.Text, out int horas)) _cfg.HorasMinCancelacion = horas;

            // Finanzas
            if (decimal.TryParse(txtTasaIva.Text, out decimal iva)) _cfg.TasaIva = iva;
            if (decimal.TryParse(txtDescuentoMax.Text, out decimal desc)) _cfg.DescuentoMax = desc;
            _cfg.PermitirAbonos                = togAbonos.Checked;
            _cfg.RequiereCajaAbierta           = togCaja.Checked;
            _cfg.PermitirCerrarSesionSinCaja   = togCerrarSinCaja.Checked;

            // Transferencia
            _cfg.TransferTitular = txtTransferTitular.Text.Trim();
            _cfg.TransferAlias   = txtTransferAlias.Text.Trim();
            _cfg.TransferCBU     = txtTransferCBU.Text.Trim();

            // TODO: Agregar controles de WhatsApp en el diseñador
            // _cfg.WhatsAppActivo     = tglWhatsApp.Checked;
            // _cfg.WhatsAppToken      = txtWspToken.Text.Trim();
            // _cfg.WhatsAppPhoneId    = txtWspPhoneId.Text.Trim();
            // _cfg.WhatsAppBusinessId = txtWspBusinessId.Text.Trim();

            ConfigManager.Save(_cfg);

            MessageBox.Show("Configuración guardada correctamente.", "Guardado",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnSeleccionarLogo_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Seleccionar foto del local",
                Filter = "Imagenes|*.png;*.jpg;*.jpeg;*.bmp|Todos los archivos|*.*"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                string extension = Path.GetExtension(dialog.FileName);
                string destino = ConfigManager.GetAssetPath("local-logo" + extension.ToLowerInvariant());
                Directory.CreateDirectory(Path.GetDirectoryName(destino)!);
                File.Copy(dialog.FileName, destino, true);
                _cfg.LogoLocalPath = destino;
                CargarPreviewLogo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo cargar la imagen: " + ex.Message, "Logo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnQuitarLogo_Click(object? sender, EventArgs e)
        {
            _cfg.LogoLocalPath = "";
            CargarPreviewLogo();
        }

        private void CargarPreviewLogo()
        {
            var anterior = picLogoLocal.Image;
            picLogoLocal.Image = null;
            anterior?.Dispose();

            string path = _cfg.LogoLocalPath;
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path)) return;

            using var original = Image.FromFile(path);
            picLogoLocal.Image = new Bitmap(original);
        }

        protected override Module GetCurrentModule() => Module.GestionUsuarios;
    }
}
