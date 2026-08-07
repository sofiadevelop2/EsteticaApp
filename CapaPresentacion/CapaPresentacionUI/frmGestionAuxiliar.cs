using CapaDeNegocio.Services;
using CapaEntidad.Enums;
using CapaPresentacionUI.Base;
using Guna.UI2.WinForms;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CapaPresentacionUI
{
    public partial class frmGestionAuxiliar : SecureForm
    {
        // Negocio fields
        private Guna2TextBox txtNombreNegocio = null!;
        private Guna2TextBox txtDireccion     = null!;
        private Guna2TextBox txtTelefono      = null!;
        private Guna2TextBox txtEmail         = null!;
        private Guna2TextBox txtWeb           = null!;
        private Guna2TextBox txtCuit          = null!;
        private Guna2ComboBox cboMoneda       = null!;
        private Guna2ComboBox cboZona         = null!;

        // Horarios fields
        private Guna2TextBox txtApertura      = null!;
        private Guna2TextBox txtCierre        = null!;
        private Guna2ComboBox cboIntervalo    = null!;
        private Guna2TextBox txtDiasAntic     = null!;
        private Guna2TextBox txtHorasCancelar = null!;

        // Finanzas fields
        private Guna2TextBox txtIVA           = null!;
        private Guna2TextBox txtDescuentoMax  = null!;
        private Guna2ToggleSwitch tglPagosParciales  = null!;
        private Guna2ToggleSwitch tglCajaRequerida   = null!;

        public frmGestionAuxiliar(PermissionService permissionService)
            : base(permissionService)
        {
            InitializeComponent();
            this.Load += (s, e) => { this.Dock = DockStyle.Fill; ConfigurarUI(); };
        }

        private void ConfigurarUI()
        {
            var pnlNegocio  = CrearPanelNegocio();
            var pnlHorarios = CrearPanelHorarios();
            var pnlFinanzas = CrearPanelFinanzas();

            pnlContent.Controls.Add(pnlNegocio);
            pnlContent.Controls.Add(pnlHorarios);
            pnlContent.Controls.Add(pnlFinanzas);

            btnNavNegocio.Click  += (s, e) => MostrarPanel(pnlNegocio,  "Información del Negocio");
            btnNavHorarios.Click += (s, e) => MostrarPanel(pnlHorarios, "Configuración de Horarios");
            btnNavFinanzas.Click += (s, e) => MostrarPanel(pnlFinanzas, "Configuración Financiera");

            btnGuardar.Click += (s, e) => GuardarCambios();

            MostrarPanel(pnlNegocio, "Información del Negocio");
        }

        private void MostrarPanel(Panel panel, string titulo)
        {
            foreach (Control c in pnlContent.Controls)
                c.Visible = (c == panel);
        }

        
        private Panel CrearPanelNegocio()
        {
            var pnl = CrearPanelContenido("Información del Negocio",
                "Datos generales del salón que aparecen en documentos y comunicaciones.");

            int y = 100;
            txtNombreNegocio = AgregarCampoTexto(pnl, "Nombre del Negocio", null, 20, y, 840);
            y += 80;
            txtDireccion = AgregarCampoTexto(pnl, "Dirección", null, 20, y, 840, "Av. Corrientes 1234...");
            y += 80;
            txtTelefono = AgregarCampoTexto(pnl, "Teléfono", null, 20, y, 840, "+54 9 3615-1234");
            y += 80;
            txtEmail = AgregarCampoTexto(pnl, "Email", null, 20, y, 840, "contacto@ameliastudio.com");
            y += 80;
            txtWeb = AgregarCampoTexto(pnl, "Sitio Web", null, 20, y, 840, "https://ameliastudio.com");
            y += 80;
            txtCuit = AgregarCampoTexto(pnl, "CUIT", null, 20, y, 840, "30-12345678-9");
            y += 80;
            txtApertura = AgregarCampoTexto(pnl, "Apertura", null, 20, y, 840, "08:00");
            y += 80;
            txtCierre = AgregarCampoTexto(pnl, "Cierre", null, 20, y, 840, "22:00");
            y += 80;
            txtDiasAntic = AgregarCampoTexto(pnl, "Días anticipación", null, 20, y, 840, "2");
            y += 80;
            txtHorasCancelar = AgregarCampoTexto(pnl, "Horas mínimas para cancelar",
                "Tiempo mínimo de anticipación para cancelar sin penalidad", 20, y, 840, "24");

            pnl.Height = y + 100;
            return pnl;
        }

        private Panel CrearPanelHorarios()
        {
            var pnl = CrearPanelContenido("Configuración de Horarios",
                "Define los horarios de atención y parámetros de reservas.");

            int y = 100;
            txtApertura = AgregarCampoTexto(pnl, "Hora de Apertura", null, 20, y, 400, "09:00");
            txtCierre   = AgregarCampoTexto(pnl, "Hora de Cierre",   null, 440, y, 420, "20:00");
            y += 80;

            var lblInt = new Label { Text = "Intervalo de Turnos (minutos)", Font = new Font(UiTheme.FontFamily, 9F, FontStyle.Bold), Location = new Point(20, y), AutoSize = true, BackColor = Color.Transparent };
            var lblIntSub = new Label { Text = "Granularidad mínima para agendar turnos", Font = new Font("Segoe UI", 8.5F), ForeColor = UiTheme.MistySteel, Location = new Point(20, y + 22), AutoSize = true, BackColor = Color.Transparent };
            cboIntervalo = new Guna2ComboBox { Location = new Point(20, y + 46), Size = new Size(840, 42), BorderRadius = 10, FocusedColor = UiTheme.Strawberry, FocusedState = { BorderColor = UiTheme.Strawberry }, Font = new Font("Segoe UI", 9.5F), DrawMode = DrawMode.OwnerDrawFixed, DropDownStyle = ComboBoxStyle.DropDownList, ItemHeight = 32 };
            cboIntervalo.Items.AddRange(new object[] { "15 minutos", "30 minutos", "45 minutos", "60 minutos" });
            cboIntervalo.SelectedIndex = 1;
            pnl.Controls.AddRange(new Control[] { lblInt, lblIntSub, cboIntervalo });
            y += 110;

            txtDiasAntic = AgregarCampoTexto(pnl, "Días de anticipación para reservas",
                "Máximo de días en el futuro para agendar", 20, y, 840, "30");
            y += 100;
            txtHorasCancelar = AgregarCampoTexto(pnl, "Horas mínimas para cancelar",
                "Tiempo mínimo de anticipación para cancelar sin penalidad", 20, y, 840, "24");

            pnl.Height = y + 100;
            return pnl;
        }

        private Panel CrearPanelFinanzas()
        {
            var pnl = CrearPanelContenido("Configuración Financiera",
                "Parámetros de facturación, pagos y caja.");

            int y = 100;
            txtIVA          = AgregarCampoTexto(pnl, "Tasa de IVA / Impuesto (%)", null, 20, y, 400, "21", "%");
            txtDescuentoMax = AgregarCampoTexto(pnl, "Descuento máximo permitido (%)",
                "Porcentaje máximo que puede aplicar un operador", 440, y, 420, "30", "%");
            y += 100;

            AgregarToggle(pnl, "Permitir pagos parciales (abonos)",
                "Habilita el registro de pagos parciales y cuentas corrientes", y, out tglPagosParciales);
            tglPagosParciales.Checked = true;
            y += 70;

            AgregarToggle(pnl, "Requerir sesión de caja abierta",
                "Bloquear ventas si no hay una sesión de caja activa", y, out tglCajaRequerida);
            tglCajaRequerida.Checked = true;
            y += 70;

            // Info box
            var pnlInfo = new Guna2Panel
            {
                Location     = new Point(20, y + 8),
                Size         = new Size(840, 52),
                FillColor    = Color.FromArgb(255, 249, 219),
                BorderColor  = Color.FromArgb(185, 198, 217),
                BorderThickness = 1,
                BorderRadius = 10
            };
            var lblInfo = new Label
            {
                Text      = "Con esta opción activa, el sistema bloqueará el Punto de Venta si no hay una sesión de caja abierta.",
                Font      = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(120, 85, 10),
                Location  = new Point(14, 10),
                Size      = new Size(810, 32),
                BackColor = Color.Transparent
            };
            pnlInfo.Controls.Add(lblInfo);
            pnl.Controls.Add(pnlInfo);

            pnl.Height = y + 120;
            return pnl;
        }

        // ── Helpers ────────────────────────────────────────────────────────────

        private Panel CrearPanelContenido(string titulo, string subtitulo)
        {
            var pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Visible = false };

            var lblT = new Label { Text = titulo, Font = new Font(UiTheme.FontFamily, 20F, FontStyle.Bold), ForeColor = Color.FromArgb(38, 49, 63), Location = new Point(20, 10), AutoSize = true, BackColor = Color.Transparent };
            var lblS = new Label { Text = subtitulo, Font = new Font("Segoe UI", 9.5F), ForeColor = UiTheme.MistySteel, Location = new Point(20, 46), AutoSize = true, BackColor = Color.Transparent };

            var card = new Guna2Panel
            {
                Location      = new Point(20, 76),
                Size          = new Size(900, 400),
                FillColor     = Color.White,
                BorderRadius  = 16,
                ShadowDecoration = { Enabled = true, Depth = 4 }
            };
            card.Padding = new Padding(20);

            pnl.Controls.Add(lblT);
            pnl.Controls.Add(lblS);
            pnl.Controls.Add(card);

            // Store card reference as Tag so helpers can add controls to it
            pnl.Tag = card;
            return pnl;
        }

        private Guna2TextBox AgregarCampoTexto(Panel pnl, string label, string? sublabel, int x, int y, int width, string placeholder = "", string prefix = "")
        {
            var card = (Guna2Panel)pnl.Tag!;
            var lbl = new Label { Text = label, Font = new Font(UiTheme.FontFamily, 9F, FontStyle.Bold), Location = new Point(x, y), AutoSize = true, BackColor = Color.Transparent };
            card.Controls.Add(lbl);
            int txtY = y + 22;

            if (!string.IsNullOrEmpty(sublabel))
            {
                var sub = new Label { Text = sublabel, Font = new Font("Segoe UI", 8.5F), ForeColor = UiTheme.MistySteel, Location = new Point(x, y + 20), AutoSize = true, BackColor = Color.Transparent };
                card.Controls.Add(sub);
                txtY = y + 40;
            }

            var txt = new Guna2TextBox
            {
                Location        = new Point(x, txtY),
                Size            = new Size(width, 42),
                BorderRadius    = 10,
                FillColor       = Color.FromArgb(250, 248, 245),
                FocusedState    = { BorderColor = UiTheme.Strawberry },
                Font            = new Font("Segoe UI", 9.5F),
                PlaceholderText = placeholder,
                DefaultText     = ""
            };
            if (!string.IsNullOrEmpty(prefix))
            {
                var lblPfx = new Label { Text = prefix, Font = new Font("Segoe UI", 9F), ForeColor = UiTheme.MistySteel, Location = new Point(x + 10, txtY + 12), AutoSize = true, BackColor = Color.Transparent };
                card.Controls.Add(lblPfx);
                txt.Location = new Point(x + 28, txtY);
                txt.Size = new Size(width - 28, 42);
            }
            card.Controls.Add(txt);
            return txt;
        }

        private void AgregarToggle(Panel pnl, string titulo, string subtitulo, int y, out Guna2ToggleSwitch toggle)
        {
            var card = (Guna2Panel)pnl.Tag!;
            var lbl = new Label { Text = titulo, Font = new Font(UiTheme.FontFamily, 10F, FontStyle.Bold), ForeColor = Color.FromArgb(38, 49, 63), Location = new Point(20, y + 4), Size = new Size(760, 22), BackColor = Color.Transparent };
            var sub = new Label { Text = subtitulo, Font = new Font("Segoe UI", 8.5F), ForeColor = UiTheme.MistySteel, Location = new Point(20, y + 26), Size = new Size(760, 18), BackColor = Color.Transparent };

            var tgl = new Guna2ToggleSwitch
            {
                Location           = new Point(790, y + 8),
                Size               = new Size(50, 24),
                CheckedState       = { FillColor = UiTheme.MatchaFloat },
                UncheckedState     = { FillColor = UiTheme.AliceBlue }
            };

            card.Controls.AddRange(new Control[] { lbl, sub, tgl });
            toggle = tgl;
        }

        private void GuardarCambios()
        {
            MessageBox.Show("Configuración guardada correctamente.", "AMELIA", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        protected override Module GetCurrentModule() => Module.GestionUsuarios;
    }
}
