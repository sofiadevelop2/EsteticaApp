using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CapaDeNegocio;
using CapaEntidad;
using CapaPresentacionUI.Common;
using Guna.UI2.WinForms;

namespace CapaPresentacionUI
{
    public class frmGestionCategoriaServicio : Form
    {
        private readonly ServicioService _servicioService;
        private int? _idSeleccionado;
        private bool _cargandoDatos = false;
        private bool _seteandoTextoProgramaticamente = false;

        private Label             lblTitulo;
        private Label             lblNombreCaption;
        private Guna2DataGridView dgvDatos;
        private Guna2Button       btnGuardar;
        private Guna2Button       btnEliminar;
        private Guna2TextBox      txtNombre;

        public frmGestionCategoriaServicio(ServicioService servicioService)
        {
            _servicioService = servicioService ?? throw new ArgumentNullException(nameof(servicioService));
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text            = "Gestión de Categorías de Servicios";
            this.ClientSize      = new Size(640, 540);
            this.StartPosition   = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor       = UiTheme.CardWhite;
            this.Font            = UiTheme.BodyFont();

            // ── Header ──────────────────────────────────────────────────────
            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = UiTheme.CardWhite, Padding = new Padding(24, 16, 24, 0) };
            lblTitulo = LabelFactory.Heading("Gestión de Categorías de Servicios", new Point(24, 18));
            pnlHeader.Controls.Add(lblTitulo);

            // ── Form (Nombre + botones) ─────────────────────────────────────
            var pnlForm = new Panel { Dock = DockStyle.Top, Height = 130, BackColor = UiTheme.CardWhite, Padding = new Padding(24, 8, 24, 8) };

            lblNombreCaption = LabelFactory.FieldLabel("Nombre:", new Point(24, 4));

            txtNombre = InputFactory.TextBox("Escribí el nombre de la categoría…", new Size(592, 42));
            txtNombre.Location = new Point(24, 28);
            txtNombre.BorderRadius = 8;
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

            btnGuardar = ButtonFactory.Primary("Guardar", new Size(140, 40));
            btnGuardar.Location     = new Point(24, 80);
            btnGuardar.BorderRadius = 10;
            btnGuardar.Click       += BtnGuardar_Click;

            btnEliminar = ButtonFactory.Danger("Eliminar", new Size(140, 40));
            btnEliminar.Location     = new Point(172, 80);
            btnEliminar.BorderRadius = 10;
            btnEliminar.Enabled      = false;
            btnEliminar.Click       += (s, e) => EliminarSeleccionado();

            pnlForm.Controls.AddRange(new Control[] { lblNombreCaption, txtNombre, btnGuardar, btnEliminar });

            // ── DataGridView ────────────────────────────────────────────────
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
                    txtNombre.Text  = "";
                    ActualizarEstadoBotones();
                    _cargandoDatos = false;
                }));
            };
            pnlGrid.Controls.Add(dgvDatos);

            // ── Footer (Cerrar — outline) ───────────────────────────────────
            var pnlFooter = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = UiTheme.GhostWhite, Padding = new Padding(24, 10, 24, 10) };
            var btnCerrar = ButtonFactory.Outline("Cerrar", new Size(120, 40));
            btnCerrar.BorderRadius = 10;
            btnCerrar.Anchor       = AnchorStyles.Top | AnchorStyles.Right;
            btnCerrar.Location     = new Point(pnlFooter.Width - 144, 10);
            btnCerrar.Click       += (s, e) => this.Close();
            pnlFooter.Controls.Add(btnCerrar);
            pnlFooter.Resize += (s, e) => { btnCerrar.Location = new Point(pnlFooter.Width - btnCerrar.Width - 24, 10); };

            // ── Ensamblado ──────────────────────────────────────────────────
            this.Controls.Add(pnlGrid);
            this.Controls.Add(pnlForm);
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
            CargarDatos();
        }

        private void ActualizarEstadoBotones()
        {
            btnGuardar.Enabled  = !string.IsNullOrWhiteSpace(txtNombre.Text);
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
            txtNombre.Text  = row.Cells["Nombre"].Value?.ToString() ?? "";
            _seteandoTextoProgramaticamente = false;
            ActualizarEstadoBotones();
        }

        private void CargarDatos()
        {
            try
            {
                _cargandoDatos = true; // se baja en DataBindingComplete después de auto-clear
                var lista = _servicioService.ListarCategorias()
                    .Select(c => new { Id = c.CategoryId, Nombre = c.Name }).ToList();

                dgvDatos.DataSource = null;
                dgvDatos.Columns.Clear();

                dgvDatos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", DataPropertyName = "Id", Visible = false });
                dgvDatos.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name             = "Nombre",
                    DataPropertyName = "Nombre",
                    HeaderText       = "NOMBRE DE CATEGORÍA",
                    AutoSizeMode     = DataGridViewAutoSizeColumnMode.Fill,
                    DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0) }
                });

                dgvDatos.DataSource = lista;
            }
            catch (Exception ex)
            {
                _cargandoDatos = false;
                MessageBox.Show($"Error al cargar datos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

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
                var cat = _idSeleccionado.HasValue
                    ? _servicioService.ListarCategorias().FirstOrDefault(c => c.CategoryId == _idSeleccionado.Value) ?? new Category()
                    : new Category();

                cat.Name          = nombre;
                cat.IsForServices = true;
                cat.IsActive      = true;

                _servicioService.GuardarCategoria(cat);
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
            if (MessageBox.Show($"¿Eliminar la categoría '{nombre}'?\nEsta acción no se puede deshacer.",
                    "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                _servicioService.EliminarCategoria(_idSeleccionado.Value);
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
