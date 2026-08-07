using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CapaDeNegocio;
using Guna.UI2.WinForms;

namespace CapaPresentacionUI
{
    public partial class frmGestionProductosAuxiliares : Form
    {
        private readonly ProductoService _productoService;
        private string _tipoActual = "Categoría";
        private int? _idSeleccionado;
        private bool _cargandoDatos = false;
        private bool _seteandoTextoProgramaticamente = false;

        private static readonly Color NearBlack = Color.FromArgb(38, 49, 63);

        private Label lblTitulo;
        private Label lblNombreCaption;
        private Guna2DataGridView dgvDatos;
        private Guna2Button btnTabCategorias;
        private Guna2Button btnTabMarcas;
        private Guna2Button btnTabFormatos;
        private Guna2Button btnGuardar;
        private Guna2Button btnEliminar;
        private Guna2TextBox txtNombre;

        public frmGestionProductosAuxiliares(ProductoService productoService)
        {
            _productoService = productoService ?? throw new ArgumentNullException(nameof(productoService));
            InitializeComponent();
        }

        public void SetTipoInicial(string tipo)
        {
            // Solo guarda el tipo; el render (título, estilo de tabs, carga de datos)
            // ocurre en OnLoad cuando el handle ya existe.
            _tipoActual = tipo;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "Gestión de Datos Auxiliares de Productos";
            this.ClientSize = new Size(640, 540);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = UiTheme.CardWhite;
            this.Font = new Font(UiTheme.FontFamily, 9.5F);

            // ── Header (título) ───────────────────────────────────────────────
            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = UiTheme.CardWhite, Padding = new Padding(24, 16, 24, 0) };
            lblTitulo = new Label
            {
                Text = "Gestión de Categorías",
                Font = new Font(UiTheme.FontFamily, 14F, FontStyle.Bold),
                ForeColor = UiTheme.TextPrimary,
                AutoSize = true,
                Location = new Point(24, 18)
            };
            pnlHeader.Controls.Add(lblTitulo);

            // ── Tabs ──────────────────────────────────────────────────────────
            var pnlTabs = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = UiTheme.CardWhite, Padding = new Padding(24, 0, 24, 12) };
            // x centrados: grupo de 3 tabs (~380px) en un modal de 640 -> arranca en (640-380)/2 = 130
            btnTabCategorias = CrearTab("Categorías", 130);
            btnTabMarcas = CrearTab("Marcas", 260);
            btnTabFormatos = CrearTab("Formatos", 390);
            btnTabCategorias.Click += (s, e) => CambiarTab("Categoría");
            btnTabMarcas.Click += (s, e) => CambiarTab("Marca");
            btnTabFormatos.Click += (s, e) => CambiarTab("Formato");
            pnlTabs.Controls.AddRange(new Control[] { btnTabCategorias, btnTabMarcas, btnTabFormatos });

            // ── Form (Nombre + botones) ───────────────────────────────────────
            var pnlForm = new Panel { Dock = DockStyle.Top, Height = 130, BackColor = UiTheme.CardWhite, Padding = new Padding(24, 8, 24, 8) };

            lblNombreCaption = new Label
            {
                Text = "Nombre:",
                Font = new Font(UiTheme.FontFamily, 9.5F, FontStyle.Bold),
                ForeColor = UiTheme.TextSecondary,
                AutoSize = true,
                Location = new Point(24, 4)
            };

            txtNombre = new Guna2TextBox
            {
                Location = new Point(24, 28),
                Size = new Size(592, 42),
                BorderRadius = 8,
                Font = new Font(UiTheme.FontFamily, 10F),
                FillColor = UiTheme.InputFill,
                BorderColor = UiTheme.BorderLight,
                FocusedState = { BorderColor = UiTheme.FocusBorder },
                PlaceholderText = "Escribí el nombre…"
            };
            txtNombre.TextChanged += (s, e) =>
            {
                // Si el usuario VACÍA el campo manualmente, salir de "editar fila seleccionada"
                // y volver a "crear nuevo". Editar el texto (sin vaciarlo) preserva la edición.
                if (!_seteandoTextoProgramaticamente
                    && _idSeleccionado.HasValue
                    && string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    _idSeleccionado = null;
                    dgvDatos.ClearSelection();
                }
                ActualizarEstadoBotones();
            };

            btnGuardar = new Guna2Button
            {
                Text = "Guardar",
                Size = new Size(140, 40),
                Location = new Point(24, 80),
                BorderRadius = 10,
                FillColor = NearBlack,
                HoverState = { FillColor = Color.FromArgb(20, 28, 40) },
                ForeColor = Color.White,
                Font = new Font(UiTheme.FontFamily, 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnGuardar.Click += BtnGuardar_Click;

            btnEliminar = new Guna2Button
            {
                Text = "Eliminar",
                Size = new Size(140, 40),
                Location = new Point(172, 80),
                BorderRadius = 10,
                BorderThickness = 1,
                BorderColor = Color.FromArgb(254, 202, 202),
                FillColor = Color.White,
                HoverState = { FillColor = Color.FromArgb(254, 226, 226) },
                ForeColor = Color.FromArgb(153, 27, 27),
                Font = new Font(UiTheme.FontFamily, 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnEliminar.Click += (s, e) => EliminarSeleccionado();

            pnlForm.Controls.AddRange(new Control[] { lblNombreCaption, txtNombre, btnGuardar, btnEliminar });

            // ── DataGridView ──────────────────────────────────────────────────
            var pnlGrid = new Panel { Dock = DockStyle.Fill, BackColor = UiTheme.CardWhite, Padding = new Padding(24, 8, 24, 12) };
            dgvDatos = new Guna2DataGridView { Dock = DockStyle.Fill };
            DataGridViewStyler.ApplyModernStyle(dgvDatos);
            dgvDatos.AutoGenerateColumns = false;
            dgvDatos.MultiSelect = false;
            dgvDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDatos.SelectionChanged += (s, e) => CargarSeleccionEnForm();
            // WinForms auto-selecciona la primera fila al bindear datos. El SelectionChanged que dispara
            // ese auto-select puede llegar DESPUÉS de DataBindingComplete, así que diferimos el reset con
            // BeginInvoke para garantizar que el flag _cargandoDatos siga true cuando llegue ese evento.
            dgvDatos.DataBindingComplete += (s, e) =>
            {
                if (!_cargandoDatos) return;
                BeginInvoke(new Action(() =>
                {
                    dgvDatos.ClearSelection();
                    _idSeleccionado = null;
                    txtNombre.Text = "";
                    ActualizarEstadoBotones();
                    _cargandoDatos = false;
                }));
            };
            pnlGrid.Controls.Add(dgvDatos);

            // ── Footer (Cerrar) ───────────────────────────────────────────────
            var pnlFooter = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = UiTheme.GhostWhite, Padding = new Padding(24, 10, 24, 10) };
            var btnCerrar = new Guna2Button
            {
                Text = "Cerrar",
                Size = new Size(120, 40),
                BorderRadius = 10,
                BorderThickness = 1,
                BorderColor = UiTheme.BorderLight,
                FillColor = Color.White,
                ForeColor = UiTheme.TextSecondary,
                Font = new Font(UiTheme.FontFamily, 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnCerrar.Location = new Point(pnlFooter.Width - 144, 10);
            btnCerrar.Click += (s, e) => this.Close();
            pnlFooter.Controls.Add(btnCerrar);
            pnlFooter.Resize += (s, e) => { btnCerrar.Location = new Point(pnlFooter.Width - btnCerrar.Width - 24, 10); };

            // ── Ensamblado (orden de dock importa) ────────────────────────────
            this.Controls.Add(pnlGrid);
            this.Controls.Add(pnlForm);
            this.Controls.Add(pnlTabs);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlFooter);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        protected override void OnLoad(EventArgs e)
        {
            // Diferir CargarDatos al Load para que el handle de ventana ya exista cuando
            // DataBindingComplete intente hacer BeginInvoke al limpiar la auto-selección.
            base.OnLoad(e);
            string nombreTab = _tipoActual switch
            {
                "Categoría" => "Categorías",
                "Marca"     => "Marcas",
                "Formato"   => "Formatos",
                _           => _tipoActual + "s"
            };
            lblTitulo.Text = $"Gestión de {nombreTab}";
            EstilarTabs();
            CargarDatos();
        }

        private Guna2Button CrearTab(string texto, int x)
        {
            return new Guna2Button
            {
                Text = texto,
                Size = new Size(120, 36),
                Location = new Point(x, 4),
                BorderRadius = 10,
                Font = new Font(UiTheme.FontFamily, 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        private void CambiarTab(string tipo)
        {
            _tipoActual = tipo;
            string nombreTab = tipo switch
            {
                "Categoría" => "Categorías",
                "Marca" => "Marcas",
                "Formato" => "Formatos",
                _ => tipo + "s"
            };
            lblTitulo.Text = $"Gestión de {nombreTab}";
            EstilarTabs();
            LimpiarForm();
            CargarDatos();
        }

        private void EstilarTabs()
        {
            EstilarTab(btnTabCategorias, _tipoActual == "Categoría");
            EstilarTab(btnTabMarcas, _tipoActual == "Marca");
            EstilarTab(btnTabFormatos, _tipoActual == "Formato");
        }

        private void EstilarTab(Guna2Button btn, bool activo)
        {
            if (activo)
            {
                btn.FillColor = NearBlack;
                btn.ForeColor = Color.White;
                btn.BorderThickness = 0;
            }
            else
            {
                btn.FillColor = Color.White;
                btn.ForeColor = UiTheme.TextSecondary;
                btn.BorderThickness = 1;
                btn.BorderColor = UiTheme.BorderLight;
            }
        }

        private void LimpiarForm()
        {
            _idSeleccionado = null;
            txtNombre.Text = "";
            dgvDatos.ClearSelection();
            ActualizarEstadoBotones();
        }

        private void ActualizarEstadoBotones()
        {
            btnGuardar.Enabled = !string.IsNullOrWhiteSpace(txtNombre.Text);
            btnEliminar.Enabled = _idSeleccionado.HasValue;
        }

        private void CargarSeleccionEnForm()
        {
            if (_cargandoDatos) return;
            if (dgvDatos.SelectedRows.Count == 0)
            {
                _idSeleccionado = null;
                ActualizarEstadoBotones();
                return;
            }
            var row = dgvDatos.SelectedRows[0];
            _idSeleccionado = Convert.ToInt32(row.Cells["Id"].Value);
            _seteandoTextoProgramaticamente = true;
            txtNombre.Text = row.Cells["Nombre"].Value?.ToString() ?? "";
            _seteandoTextoProgramaticamente = false;
            ActualizarEstadoBotones();
        }

        // ── Datos ────────────────────────────────────────────────────────────

        private void CargarDatos()
        {
            try
            {
                _cargandoDatos = true; // se baja en DataBindingComplete después de auto-clear
                dgvDatos.DataSource = null;
                dgvDatos.Columns.Clear();

                dgvDatos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", DataPropertyName = "Id", Visible = false });
                dgvDatos.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "Nombre",
                    DataPropertyName = "Nombre",
                    HeaderText = $"NOMBRE DE {_tipoActual.ToUpper()}",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                    DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0) }
                });

                object data = _tipoActual switch
                {
                    "Categoría" => _productoService.ObtenerCategoriasProductos().Select(c => new { Id = c.CategoryId, Nombre = c.Name }).ToList(),
                    "Marca" => _productoService.ObtenerMarcas().Select(m => new { Id = m.BrandId, Nombre = m.Name }).ToList(),
                    "Formato" => _productoService.ObtenerFormatos().Select(f => new { Id = f.FormatId, Nombre = f.Name }).ToList(),
                    _ => null
                };
                dgvDatos.DataSource = data;
            }
            catch (Exception ex)
            {
                _cargandoDatos = false;
                MessageBox.Show($"Error al cargar datos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Acciones ─────────────────────────────────────────────────────────

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Ingresá un nombre.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            try
            {
                switch (_tipoActual)
                {
                    case "Categoría":
                        if (_idSeleccionado.HasValue) _productoService.ActualizarCategoria(_idSeleccionado.Value, nombre);
                        else _productoService.CrearCategoria(nombre, false);
                        break;
                    case "Marca":
                        if (_idSeleccionado.HasValue) _productoService.ActualizarMarca(_idSeleccionado.Value, nombre);
                        else _productoService.CrearMarca(nombre);
                        break;
                    case "Formato":
                        if (_idSeleccionado.HasValue) _productoService.ActualizarFormato(_idSeleccionado.Value, nombre);
                        else _productoService.CrearFormato(nombre);
                        break;
                }

                LimpiarForm();
                CargarDatos();
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException?.InnerException?.Message ?? ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show($"Error al guardar: {msg}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EliminarSeleccionado()
        {
            if (!_idSeleccionado.HasValue) return;

            string nombre = txtNombre.Text.Trim();
            if (MessageBox.Show($"¿Eliminar '{nombre}'?\nEsta acción no se puede deshacer.",
                    "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                switch (_tipoActual)
                {
                    case "Categoría": _productoService.EliminarCategoria(_idSeleccionado.Value); break;
                    case "Marca": _productoService.EliminarMarca(_idSeleccionado.Value); break;
                    case "Formato": _productoService.EliminarFormato(_idSeleccionado.Value); break;
                }
                LimpiarForm();
                CargarDatos();
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException?.InnerException?.Message ?? ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show($"No se pudo eliminar: {msg}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
