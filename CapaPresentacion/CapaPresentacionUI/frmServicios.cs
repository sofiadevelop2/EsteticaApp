using CapaDeNegocio;
using CapaDeNegocio.Services;
using CapaEntidad;
using CapaEntidad.Enums;
using CapaPresentacionUI.Base;
using CapaPresentacionUI.Common;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CapaPresentacionUI
{
    public partial class frmServicios : SecureForm
    {
        private readonly ServicioService _servicioService;
        private readonly CapaDeDatos.Repositories.ServiceProductRepository _serviceProductRepo;
        private bool _filtroEstado = false; // false=Activos, true=Inactivos
        private string _categoriaFiltro = "Todos";
        private readonly Action _onServiciosCambiados;

        // Category dot colors — palette-aligned
        private static readonly Dictionary<string, Color> _catColors = new()
        {
            { "Corte",       UiTheme.Strawberry   },
            { "Color",       UiTheme.Tangerine     },
            { "Tratamiento", UiTheme.MatchaFloat   },
            { "Uñas",        Color.FromArgb(220, 150, 170) },
            { "Facial",      UiTheme.AliceBlue     },
            { "Depilación",  UiTheme.MistySteel    },
            { "Maquillaje",  Color.FromArgb(180, 170, 210) },
        };

        public frmServicios(ServicioService servicioService, PermissionService permissionService, CapaDeDatos.Repositories.ServiceProductRepository serviceProductRepo)
            : base(permissionService)
        {
            InitializeComponent();
            _servicioService = servicioService ?? throw new ArgumentNullException(nameof(servicioService));
            _serviceProductRepo = serviceProductRepo ?? throw new ArgumentNullException(nameof(serviceProductRepo));

            _onServiciosCambiados = () =>
            {
                if (InvokeRequired) Invoke(CargarDatos);
                else CargarDatos();
            };
            _servicioService.OnServiciosChanged += _onServiciosCambiados;

            ConfigurarUI();
            this.Load += (s, e) => { this.Dock = DockStyle.Fill; pnlPrincipal.PerformLayout(); CargarDatos(); };
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _servicioService.OnServiciosChanged -= _onServiciosCambiados;
            base.OnFormClosed(e);
        }

        // ── Setup ────────────────────────────────────────────────────────────

        private void ConfigurarUI()
        {
            AplicarTema();
            ConfigurarGrilla();
            ConfigurarBotones();
            CrearChipsCategorias();
            AjustarLayoutFiltros();
            AjustarBotonesTop();
            pnlFiltros.SizeChanged += (s, e) => AjustarLayoutFiltros();
            pnlTop.SizeChanged     += (s, e) => AjustarBotonesTop();
            this.Shown             += (s, e) => { AjustarLayoutFiltros(); AjustarBotonesTop(); };

            var lblAyuda = new Label
            {
                Text = "Doble clic en una fila para editar",
                ForeColor = Color.Gray,
                Font  = new Font("Segoe UI", 8, FontStyle.Italic),
                Dock  = DockStyle.Bottom,
                Height= 22
            };
            this.Controls.Add(lblAyuda);

            var timer = new System.Windows.Forms.Timer { Interval = 350 };
            timer.Tick += (s, e) => { timer.Stop(); CargarDatos(); };
            txtBuscar.TextChanged += (s, e) => { timer.Stop(); timer.Start(); };
        }

        private void AjustarBotonesTop()
        {
            int right = pnlTop.Width - pnlTop.Padding.Right;
            int btnY  = (pnlTop.Height - btnNuevo.Height) / 2;
            btnNuevo.Location      = new Point(right - btnNuevo.Width, btnY);
            btnCategorias.Location = new Point(btnNuevo.Left - 8 - btnCategorias.Width, btnY);
        }

        private void AplicarTema()
        {
            // Backgrounds de panels (Designer-level no los maneja por dock)
            BackColor              = UiTheme.GhostWhite;
            pnlPrincipal.BackColor = UiTheme.GhostWhite;
            pnlTop.BackColor       = UiTheme.GhostWhite;
            pnlFiltros.BackColor   = UiTheme.GhostWhite;
            pnlGrid.BackColor      = UiTheme.GhostWhite;

            // Anchor None para reposicionar manualmente desde AjustarBotonesTop / AjustarLayoutFiltros
            btnNuevo.Anchor      = AnchorStyles.None;
            btnCategorias.Anchor = AnchorStyles.None;
            pnlEstado.Anchor     = AnchorStyles.None;
            // Estilos visuales: definidos en Designer vía factories — no sobreescribir aquí.
        }

        private void AjustarLayoutFiltros()
        {
            pnlChips.WrapContents = true;   // antes false: los chips que no entran pasan a una 2da fila
            pnlEstado.Location = new Point(
                pnlFiltros.Width - pnlEstado.Width - 32,
                pnlEstado.Location.Y);
            int anchoDisponible = pnlEstado.Left - 12 - pnlChips.Left;
            pnlChips.Width = Math.Max(80, anchoDisponible);

            // Alto real que ocupan los chips a ese ancho (con wrap). Crecemos pnlChips y pnlFiltros
            // para acomodar la 2da fila; pnlGrid (Dock=Fill) reflowa solo hacia abajo. El guard evita
            // la recursion del SizeChanged de pnlFiltros que vuelve a llamar este metodo.
            int chipsH = pnlChips.GetPreferredSize(new Size(pnlChips.Width, 0)).Height;
            pnlChips.Height = chipsH;

            int nuevoH = Math.Max(62, pnlChips.Top + chipsH + 13);
            if (pnlFiltros.Height != nuevoH) pnlFiltros.Height = nuevoH;
        }

        private void ConfigurarGrilla()
        {
            dgvServicios.Columns.Clear();
            if (dgvServicios is Guna.UI2.WinForms.Guna2DataGridView gunaDgv)
                DataGridViewStyler.ApplyModernStyle(gunaDgv);

            dgvServicios.Columns.Add(new DataGridViewTextBoxColumn { Name = "Servicio",       HeaderText = "SERVICIO",       DataPropertyName = "Name",            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvServicios.Columns.Add(new DataGridViewTextBoxColumn { Name = "Descripcion",    HeaderText = "DESCRIPCIÓN",    DataPropertyName = "Description",      Width = 260 });
            dgvServicios.Columns.Add(new DataGridViewTextBoxColumn { Name = "Categoria",      HeaderText = "CATEGORÍA",      DataPropertyName = "CategoryName",     Width = 110 });
            dgvServicios.Columns.Add(new DataGridViewTextBoxColumn { Name = "Duracion",       HeaderText = "DURACIÓN",       DataPropertyName = "DurationMinutes",  Width =  90 });
            dgvServicios.Columns.Add(new DataGridViewTextBoxColumn { Name = "Precio",         HeaderText = "PRECIO",         DataPropertyName = "Price",            Width =  90, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter } });
            dgvServicios.Columns.Add(new DataGridViewTextBoxColumn { Name = "Consentimiento", HeaderText = "CONSENTIMIENTO", DataPropertyName = "RequiresConsent",  Width = 120 });
            dgvServicios.Columns.Add(new DataGridViewTextBoxColumn { Name = "Estado",         HeaderText = "ESTADO",         DataPropertyName = "IsActive",         Width =  110 });

            dgvServicios.CellFormatting  += DgvServicios_CellFormatting;
            dgvServicios.CellDoubleClick += (s, e) => {
                if (_currentUser.RoleId == RolIds.StaffProfesional
                    || _currentUser.RoleId == RolIds.Recepcionista) return;
                if (e.RowIndex >= 0 && dgvServicios.Rows[e.RowIndex].DataBoundItem is Service service)
                    AbrirModal(service);
            };
        }

        private void ConfigurarBotones()
        {
            btnNuevo.Click += (s, e) => AbrirModal(null);
            btnCategorias.Click += (s, e) => AbrirModalCategorias();

            // false=solo activos, true=solo inactivos
            btnActivos.Click     += (s, e) => { _filtroEstado = false; CargarDatos(); };
            btnInactivos.Click   += (s, e) => { _filtroEstado = true;  CargarDatos(); };
        }

        private void CrearChipsCategorias()
        {
            pnlChips.Controls.Clear();
            var categorias = new List<string> { "Todos" };
            try { categorias.AddRange(_servicioService.ListarCategorias().Select(c => c.Name)); }
            catch { }

            foreach (var cat in categorias)
            {
                var font = new Font("Segoe UI", 9F);
                int textWidth = TextRenderer.MeasureText(cat, font).Width;
                var btn = ButtonFactory.ChipNeutral(cat, radioMode: true);
                btn.Size = new Size(textWidth + 32, 32);
                btn.BorderRadius = 16;
                btn.Font = font;
                btn.Tag = cat;
                btn.Margin = new Padding(0, 0, 8, 6);   // 6px abajo: separa filas cuando hay wrap

                if (cat == "Todos") btn.Checked = true;

                btn.Click += (s, e) => {
                    _categoriaFiltro = cat;
                    CargarDatos();
                };
                pnlChips.Controls.Add(btn);
            }

            AjustarLayoutFiltros();   // recomputar alto del panel (wrap) cuando cambian las categorias
        }

        private void SincronizarChip(string categoria)
        {
            foreach (Control c in pnlChips.Controls)
                if (c is Guna.UI2.WinForms.Guna2Button b && b.Tag?.ToString() == categoria)
                    b.Checked = true;
        }

        // ── Datos ────────────────────────────────────────────────────────────

        private void AbrirModal(Service s)
        {
            using var frm = new frmCargaServicio(_servicioService, _serviceProductRepo);
            if (s != null) frm.CargarDatos(s);
            if (ModalHelper.ShowDimmed(this, frm) == DialogResult.OK)
            {
                CrearChipsCategorias();
                CargarDatos();
            }
        }

        private void AbrirModalCategorias()
        {
            using var frm = new frmGestionCategoriaServicio(_servicioService);
            ModalHelper.ShowDimmed(this, frm);
            CrearChipsCategorias();
            CargarDatos();
        }

        private void CargarDatos()
        {
            try
            {
                var lista = _servicioService.BuscarServicios(txtBuscar.Text.Trim(), _filtroEstado);

                if (_categoriaFiltro != "Todos")
                    lista = lista.Where(s => s.CategoryName == _categoriaFiltro).ToList();

                dgvServicios.DataSource = null;
                dgvServicios.DataSource = lista.OrderBy(l => l.Name).ToList();
                lblEstadoVacio.Visible = (lista.Count == 0);
                dgvServicios.ClearSelection();
            }
            catch (Exception ex) { MessageBox.Show("Error al cargar: " + ex.Message); }
        }

        // ── Formato Visual ───────────────────────────────────────────────────

        private void DgvServicios_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvServicios.Rows[e.RowIndex].DataBoundItem is not Service s) return;

            switch (dgvServicios.Columns[e.ColumnIndex].Name)
            {
                case "Precio":
                    e.Value = $"$ {Convert.ToDecimal(e.Value):N0}";
                    e.FormattingApplied = true;
                    break;

                case "Duracion":
                    e.Value = $"{s.DurationMinutes} min";
                    e.CellStyle!.ForeColor = Color.Gray;
                    e.FormattingApplied = true;
                    break;

                case "Categoria":
                    e.Value = s.CategoryName;
                    e.FormattingApplied = true;
                    break;

                case "Consentimiento":
                    e.Value = s.RequiresConsent ? "Requerido" : "No";
                    if (s.RequiresConsent)
                    {
                        e.CellStyle!.BackColor = Color.FromArgb(255, 247, 237);
                        e.CellStyle!.ForeColor = Color.FromArgb(180, 83, 9);
                        e.CellStyle!.Font      = new Font(dgvServicios.Font ?? DefaultFont, FontStyle.Bold);
                    }
                    else
                    {
                        e.CellStyle!.ForeColor = UiTheme.TextInactive;
                    }
                    e.FormattingApplied = true;
                    break;

                case "Estado":
                    e.Value = s.IsActive ? "Activo" : "Inactivo";
                    e.CellStyle!.ForeColor = s.IsActive ? UiTheme.StatusActiveFore : Color.FromArgb(183, 28, 28);
                    e.CellStyle!.Font = new Font(dgvServicios.Font ?? Control.DefaultFont, FontStyle.Bold);
                    e.FormattingApplied = true;
                    break;
            }

            if (!s.IsActive)
            {
                e.CellStyle!.BackColor = UiTheme.RowInactiveBackground;
                if (dgvServicios.Columns[e.ColumnIndex].Name != "Estado")
                    e.CellStyle.Font = new Font(dgvServicios.Font ?? DefaultFont, FontStyle.Italic);
            }
        }

        protected override Module GetCurrentModule() => Module.Servicios;

        protected override void ConfigureUIByPermissions()
        {
            base.ConfigureUIByPermissions();
            if (_currentUser.RoleId == RolIds.StaffProfesional
                || _currentUser.RoleId == RolIds.Recepcionista)
            {
                btnNuevo.Visible      = false;
                btnCategorias.Visible = false;
            }
        }
    }
}
