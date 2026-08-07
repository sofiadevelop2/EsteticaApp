using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace CapaPresentacionUI.Base
{
    /// <summary>
    /// Formulario base para pantallas ABM (Altas, Bajas, Modificaciones)
    /// Proporciona funcionalidad común para todos los formularios de mantenimiento
    /// </summary>
    public partial class FrmBaseABM : Form
    {
        #region Controles del formulario base

        protected Guna2Button btnGuardar = null!;
        protected Guna2Button btnEliminar = null!;
        protected Guna2Button btnLimpiar = null!;
        protected Guna2Button btnBuscar = null!;
        protected Guna2TextBox txtBuscar = null!;
        protected Guna2DataGridView dgvDatos = null!;
        protected Guna2Panel panelBotonera = null!;

        #endregion

        #region Eventos del formulario base

        public event EventHandler? OnGuardarClick;
        public event EventHandler? OnEliminarClick;
        public event EventHandler? OnLimpiarClick;
        public event EventHandler? OnBuscarClick;

        #endregion

        public FrmBaseABM()
        {
            InitializeComponent();
            ConfigurarControlesBase();
        }

        #region Inicialización y configuración

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Configuración del formulario
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Formulario ABM";
            this.BackColor = ColorTranslator.FromHtml("#F8F8F6");

            // Panel de botonera (fijo en la parte inferior)
            panelBotonera = new Guna2Panel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                BackColor = Color.White,
                BorderColor = ColorTranslator.FromHtml("#E5E7EB"),
                BorderThickness = 1
            };

            // Panel de búsqueda (opcional, en la parte superior)
            var panelBusqueda = new Guna2Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.White,
                BorderColor = ColorTranslator.FromHtml("#E5E7EB"),
                BorderThickness = 1
            };

            txtBuscar = new Guna2TextBox
            {
                Location = new Point(10, 10),
                Size = new Size(300, 30),
                PlaceholderText = "Buscar...",
                Font = new Font("Segoe UI", 9F),
                BorderColor = Color.FromArgb(200, 200, 200),
                BorderThickness = 1
            };

            btnBuscar = new Guna2Button
            {
                Location = new Point(320, 10),
                Size = new Size(80, 30),
                Text = "Buscar",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FillColor = ColorTranslator.FromHtml("#111111"),
                ForeColor = Color.White,
                Animated = true,
                BorderRadius = 5
            };
            btnBuscar.Click += (s, e) => OnBuscarClick?.Invoke(this, e);

            panelBusqueda.Controls.Add(txtBuscar);
            panelBusqueda.Controls.Add(btnBuscar);

            // Botones de acción (en el panel inferior)
            btnLimpiar = new Guna2Button
            {
                Location = new Point(10, 15),
                Size = new Size(100, 30),
                Text = "Limpiar",
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                FillColor = Color.White,
                ForeColor = ColorTranslator.FromHtml("#374151"),
                BorderColor = ColorTranslator.FromHtml("#D1D5DB"),
                BorderThickness = 1,
                Animated = true,
                BorderRadius = 5
            };
            btnLimpiar.Click += (s, e) => OnLimpiarClick?.Invoke(this, e);

            btnGuardar = new Guna2Button
            {
                Location = new Point(120, 15),
                Size = new Size(100, 30),
                Text = "Guardar",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FillColor = ColorTranslator.FromHtml("#111111"),
                ForeColor = Color.White,
                Animated = true,
                BorderRadius = 5
            };
            btnGuardar.Click += (s, e) => OnGuardarClick?.Invoke(this, e);

            btnEliminar = new Guna2Button
            {
                Location = new Point(230, 15),
                Size = new Size(100, 30),
                Text = "Eliminar",
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                FillColor = Color.White,
                ForeColor = ColorTranslator.FromHtml("#374151"),
                BorderColor = ColorTranslator.FromHtml("#D1D5DB"),
                BorderThickness = 1,
                Animated = true,
                BorderRadius = 5
            };
            btnEliminar.Click += (s, e) => OnEliminarClick?.Invoke(this, e);

            panelBotonera.Controls.Add(btnLimpiar);
            panelBotonera.Controls.Add(btnGuardar);
            panelBotonera.Controls.Add(btnEliminar);

            // DataGridView para datos (opcional, en el centro)
            dgvDatos = new Guna2DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
                RowTemplate = { Height = 30 },
                Font = new Font("Segoe UI", 9F)
            };

            // Agregar controles al formulario
            this.Controls.Add(panelBusqueda);
            this.Controls.Add(dgvDatos);
            this.Controls.Add(panelBotonera);

            this.ResumeLayout(false);
        }

        protected virtual void ConfigurarControlesBase()
        {
            // Configuraciones adicionales si son necesarias
            // Las clases hijas pueden sobreescribir este método
        }

        #endregion

        #region Métodos públicos para las clases hijas

        /// <summary>
        /// Establece el texto del botón Guardar
        /// </summary>
        protected void TextoBotonGuardar(string texto)
        {
            btnGuardar.Text = texto;
        }

        /// <summary>
        /// Establece el texto del botón Eliminar
        /// </summary>
        protected void TextoBotonEliminar(string texto)
        {
            btnEliminar.Text = texto;
        }

        /// <summary>
        /// Establece el color del botón Guardar
        /// </summary>
        protected void ColorBotonGuardar(Color color)
        {
            btnGuardar.FillColor = color;
        }

        /// <summary>
        /// Establece el color del botón Eliminar
        /// </summary>
        protected void ColorBotonEliminar(Color color)
        {
            btnEliminar.FillColor = color;
        }

        /// <summary>
        /// Oculta o muestra el botón Eliminar
        /// </summary>
        protected void VisibleBotonEliminar(bool visible)
        {
            btnEliminar.Visible = visible;
        }

        /// <summary>
        /// Habilita o deshabilita el botón Guardar
        /// </summary>
        protected void HabilitarBotonGuardar(bool habilitado)
        {
            btnGuardar.Enabled = habilitado;
        }

        /// <summary>
        /// Limpia todos los TextBox del formulario
        /// </summary>
        protected void LimpiarTodosTextBox()
        {
            LimpiarControlesRecursivo(this.Controls);
        }

        private static void LimpiarControlesRecursivo(Control.ControlCollection controles)
        {
            foreach (Control control in controles)
            {
                if (control is Guna2TextBox textBox)
                {
                    textBox.Clear();
                }
                else if (control is Guna2ComboBox comboBox)
                {
                    comboBox.SelectedIndex = -1;
                }
                else if (control is Guna2NumericUpDown numericUpDown)
                {
                    numericUpDown.Value = numericUpDown.Minimum;
                }

                if (control.HasChildren)
                {
                    LimpiarControlesRecursivo(control.Controls);
                }
            }
        }

        /// <summary>
        /// Obtiene el texto de búsqueda
        /// </summary>
        protected string ObtenerTextoBusqueda()
        {
            return txtBuscar.Text.Trim();
        }

        /// <summary>
        /// Limpia el texto de búsqueda
        /// </summary>
        protected void LimpiarBusqueda()
        {
            txtBuscar.Clear();
        }

        #endregion

        #region Métodos privados

        // Eliminado LimpiarTextBoxEnPanel redundante ya que LimpiarControlesRecursivo lo maneja de forma genérica.

        #endregion

        #region Métodos virtuales (sobreescribibles)

        /// <summary>
        /// Método virtual para personalizar la configuración inicial
        /// </summary>
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
        }

        #endregion
    }
}
