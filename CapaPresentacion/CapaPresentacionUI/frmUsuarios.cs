    using CapaDeNegocio;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CapaPresentacionUI
{
    public partial class frmUsuarios : Form
    {
        private readonly UsuarioService _usuarioService;
        private List<User> _usuariosCache = new();
        private readonly Action _onUsuariosCambiados;

        public frmUsuarios(UsuarioService usuarioService)
        {
            InitializeComponent();
            _usuarioService = usuarioService ?? throw new ArgumentNullException(nameof(usuarioService));

            _onUsuariosCambiados = () =>
            {
                if (InvokeRequired) Invoke(CargarDatos);
                else CargarDatos();
            };
            _usuarioService.OnUsuariosCambiados += _onUsuariosCambiados;

            ConfigurarUI();
            ConfigurarColumnas();
            this.Load += (s, e) => { this.Dock = DockStyle.Fill; CargarDatos(); };
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _usuarioService.OnUsuariosCambiados -= _onUsuariosCambiados;
            base.OnFormClosed(e);
        }

        private void ConfigurarColumnas()
        {
            dgvUsuarios.Columns.Clear();
            DataGridViewStyler.ApplyModernStyle(dgvUsuarios);
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn { Name = "Nombre",   HeaderText = "NOMBRE",   DataPropertyName = "NombreCompleto", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn { Name = "Usuario",  HeaderText = "USUARIO",  DataPropertyName = "NombreUsuario",  Width = 130 });
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn { Name = "DNI",      HeaderText = "DNI",      DataPropertyName = "DNIFormateado",  Width = 110 });
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn { Name = "Email",    HeaderText = "EMAIL",    DataPropertyName = "Correo",         Width = 200 });
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn { Name = "Telefono", HeaderText = "TELÉFONO", DataPropertyName = "Telefono",       Width = 130 });
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn { Name = "Rol",      HeaderText = "ROL",      DataPropertyName = "Rol",            Width = 120 });
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn { Name = "Estado",   HeaderText = "ESTADO",   DataPropertyName = "Estado",         Width = 110 });

            // Edición: doble-click en la fila abre el modal (no se usa columna Acciones).
            dgvUsuarios.CellFormatting  += DgvUsuarios_CellFormatting;
            dgvUsuarios.CellDoubleClick += DgvUsuarios_CellDoubleClick;
        }

        private void DgvUsuarios_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.CellStyle == null) return;
            string col = dgvUsuarios.Columns[e.ColumnIndex].Name;

            if (col == "Estado")
            {
                bool activo = e.Value?.ToString()?.Contains("Activo") == true;
                e.Value              = activo ? "Activo" : "Inactivo";
                e.CellStyle.ForeColor = activo ? UiTheme.StatusActiveFore : Color.FromArgb(183, 28, 28);
                e.CellStyle.Font     = new Font(dgvUsuarios.Font, FontStyle.Bold);
                e.FormattingApplied  = true;
            }
            else if (col == "Nombre")
            {
                e.CellStyle.ForeColor = UiTheme.TextPrimary;
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }
            else if (col == "Email")
            {
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }
        }

        private void DgvUsuarios_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvUsuarios.Rows[e.RowIndex].DataBoundItem is UsuarioViewModel vm) AbrirModal(vm.Source);
        }

        private void ConfigurarUI()
        {
            CargarComboRoles();

            var timer = new System.Windows.Forms.Timer { Interval = 350 };
            timer.Tick += (s, e) => { timer.Stop(); AplicarFiltros(); };
            txtBuscar.TextChanged += (s, e) => { timer.Stop(); timer.Start(); };

            btnActivos.Click   += (s, e) => AplicarFiltros();
            btnInactivos.Click += (s, e) => AplicarFiltros();
            cboFiltroRol.SelectedIndexChanged += (s, e) => AplicarFiltros();
            btnNuevo.Click     += (s, e) => AbrirModal(null);

            BackColor                = UiTheme.PageBackground;
            pnlPrincipal.BackColor   = UiTheme.PageBackground;
            pnlTop.BackColor         = UiTheme.PageBackground;
            pnlFiltros.BackColor     = UiTheme.PageBackground;
            pnlGrid.BackColor        = UiTheme.PageBackground;

            lblTitulo.Font      = new Font(UiTheme.FontFamily, 22F, FontStyle.Bold);   // ← unificado
            lblTitulo.ForeColor = UiTheme.TextPrimary;
            lblCounts.Visible   = false;

            btnNuevo.Anchor = AnchorStyles.None;
            AjustarBotonesTop();
            AjustarFiltros();
            pnlTop.SizeChanged     += (s, e) => AjustarBotonesTop();
            pnlFiltros.SizeChanged += (s, e) => AjustarFiltros();
            this.Shown             += (s, e) => { AjustarBotonesTop(); AjustarFiltros(); };
        }

        private void AjustarFiltros()
        {
            pnlEstadoToggle.Location = new Point(
                pnlFiltros.Width - pnlEstadoToggle.Width - 32,
                pnlEstadoToggle.Location.Y);
        }

        private void AjustarBotonesTop()
        {
            int right = pnlTop.Width - pnlTop.Padding.Right;
            btnNuevo.Location = new Point(right - btnNuevo.Width, (pnlTop.Height - btnNuevo.Height) / 2);
        }

        private void CargarComboRoles()
        {
            try
            {
                var roles = _usuarioService.ListarRoles();
                cboFiltroRol.Items.Clear();
                cboFiltroRol.Items.Add("Todos los roles");
                foreach (var r in roles) cboFiltroRol.Items.Add(r.Name);
                cboFiltroRol.SelectedIndex = 0;
            }
            catch { }
        }

        private void CargarDatos()
        {
            try
            {
                _usuariosCache = _usuarioService.BuscarUsuarios("", true);
                AplicarFiltros();
            }
            catch (Exception ex) { MessageBox.Show("Error al cargar usuarios: " + ex.Message); }
        }

        private void AplicarFiltros()
        {
            var filtered = _usuariosCache.AsEnumerable();

            string q = txtBuscar.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(q))
                filtered = filtered.Where(u => u.FullName.ToLower().Contains(q) || u.Username.ToLower().Contains(q) || u.Email.ToLower().Contains(q) || u.DNI.Contains(q) || (u.PhoneNumber != null && u.PhoneNumber.Contains(q)));

            if (btnInactivos.Checked) filtered = filtered.Where(u => !u.IsActive);
            else filtered = filtered.Where(u => u.IsActive);

            string? rolFiltro = cboFiltroRol.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(rolFiltro) && rolFiltro != "Todos los roles")
                filtered = filtered.Where(u => u.Role?.Name == rolFiltro);

            var list = filtered.ToList();
            lblCounts.Text = $"{list.Count(u => u.IsActive)} activos · {list.Count} total";

            var vms = list.OrderBy(u => u.FullName).Select(u => new UsuarioViewModel(u)).ToList();
            dgvUsuarios.DataSource = vms;
        }

        private void AbrirModal(User? u)
        {
            using var frm = new frmCargaUsuario(_usuarioService);
            if (u != null) frm.CargarDatos(u);
            if (ModalHelper.ShowDimmed(this, frm) == DialogResult.OK) { CargarDatos(); }
        }

        private class UsuarioViewModel
        {
            public User   Source         { get; }
            public string NombreCompleto { get; }
            public string NombreUsuario  { get; }
            public string DNIFormateado  { get; }
            public string Correo         { get; }
            public string Telefono       { get; }
            public string Rol            { get; }
            public string Estado         { get; }

            public UsuarioViewModel(User u)
            {
                Source         = u;
                NombreCompleto = u.FullName      ?? "";
                NombreUsuario  = u.Username      ?? "";
                DNIFormateado  = FormatearDNI(u.DNI);
                Correo         = u.Email         ?? "";
                Telefono       = u.PhoneNumber   ?? "";
                Rol            = u.Role?.Name    ?? "Sin rol";
                Estado         = u.IsActive ? "Activo" : "Inactivo";
            }

            private static string FormatearDNI(string? dni)
            {
                if (string.IsNullOrWhiteSpace(dni)) return "—";
                var d = dni.Replace(".", "").Replace("-", "").Trim();
                if (d.Length == 8) return $"{d[..2]}.{d[2..5]}.{d[5..]}";
                if (d.Length == 7) return $"{d[..1]}.{d[1..4]}.{d[4..]}";
                return dni;
            }
        }
    }
}