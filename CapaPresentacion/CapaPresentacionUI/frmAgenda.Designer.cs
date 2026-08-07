using System.Drawing;
using System.Windows.Forms;
using CapaPresentacionUI.Common;

namespace CapaPresentacionUI
{
    partial class frmAgenda
    {
        private Panel pnlTopBar;
        private Label lblTitulo;
        private Guna.UI2.WinForms.Guna2Button btnBloquear;
        private Guna.UI2.WinForms.Guna2Button btnNuevaCita;
        private Guna.UI2.WinForms.Guna2Button btnPrev;
        private Guna.UI2.WinForms.Guna2Button btnHoy;
        private Guna.UI2.WinForms.Guna2Button btnNext;
        private Guna.UI2.WinForms.Guna2ComboBox cboProfesionales;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpCalendario;
        private Panel pnlGridWrapper;
        private Panel pnlProfHeaders;
        private DataGridView dgvAgenda;

        private void InitializeComponent()
        {
            pnlTopBar        = new Panel();
            lblTitulo        = LabelFactory.Title("Agenda del Día");
            btnBloquear      = BotonOutlineGris("⊘  Bloquear", new Size(178, 44), 14, UiTheme.ButtonFont());
            btnNuevaCita     = new Guna.UI2.WinForms.Guna2Button();
            btnPrev          = BotonOutlineGris("‹",   new Size(36, 40), 8, new Font("Segoe UI", 13F));
            btnHoy           = BotonOutlineGris("Hoy", new Size(70, 40), 8, new Font("Segoe UI", 9F, FontStyle.Bold));
            btnNext          = BotonOutlineGris("›",   new Size(36, 40), 8, new Font("Segoe UI", 13F));
            dtpCalendario    = InputFactory.DateTimePicker(new Size(220, 40));
            cboProfesionales = InputFactory.ComboBox(new Size(200, 40));
            pnlGridWrapper   = new Panel();
            pnlProfHeaders   = new Panel();
            dgvAgenda        = new DataGridView();

            // ── TOP BAR ──────────────────────────────────────────────────────
            pnlTopBar.Dock      = DockStyle.Top;
            pnlTopBar.Height    = 70;
            pnlTopBar.BackColor = Color.White;
            pnlTopBar.Padding   = new Padding(24, 12, 24, 12);

            // Botón Nueva Cita (primario azul — único distinto al resto outline)
            btnNuevaCita.Text                 = "+  Nueva Cita";
            btnNuevaCita.Size                 = new Size(178, 44);
            btnNuevaCita.BorderRadius         = 14;
            btnNuevaCita.FillColor            = UiTheme.ButtonPrimary;
            btnNuevaCita.ForeColor            = UiTheme.ButtonPrimaryText;
            btnNuevaCita.Font                 = UiTheme.ButtonFont();
            btnNuevaCita.HoverState.FillColor = UiTheme.AccentPrimaryHover;

            // Ajustes específicos sobre los outputs de las factories (color/font del topbar)
            dtpCalendario.Format          = DateTimePickerFormat.Long;
            dtpCalendario.Font            = new Font("Segoe UI", 9F);
            dtpCalendario.BorderColor     = Color.FromArgb(209, 213, 219);
            dtpCalendario.BorderThickness = 1;

            cboProfesionales.StartIndex      = 0;
            cboProfesionales.Font            = new Font("Segoe UI", 9F);
            cboProfesionales.BorderColor     = Color.FromArgb(209, 213, 219);
            cboProfesionales.BorderThickness = 1;

            // Orden: Titulo > Calendario > < Hoy > > Profesional > Bloquear > Nueva Cita
            pnlTopBar.Controls.Add(lblTitulo);
            pnlTopBar.Controls.Add(dtpCalendario);
            pnlTopBar.Controls.Add(btnPrev);
            pnlTopBar.Controls.Add(btnHoy);
            pnlTopBar.Controls.Add(btnNext);
            pnlTopBar.Controls.Add(cboProfesionales);
            pnlTopBar.Controls.Add(btnBloquear);
            pnlTopBar.Controls.Add(btnNuevaCita);

            // Posicionamiento dinámico
            pnlTopBar.Resize += (s, e) =>
            {
                int y = 13;
                int x = 24;

                lblTitulo.Location = new Point(x, y + 5);
                x = lblTitulo.Right + 24;

                dtpCalendario.Location = new Point(x, y);
                x = dtpCalendario.Right + 12;

                btnPrev.Location = new Point(x, y);
                x = btnPrev.Right + 4;

                btnHoy.Location = new Point(x, y);
                x = btnHoy.Right + 4;

                btnNext.Location = new Point(x, y);
                x = btnNext.Right + 24;

                cboProfesionales.Location = new Point(x, y);

                btnNuevaCita.Location = new Point(pnlTopBar.Width - btnNuevaCita.Width - 24, y);
                btnBloquear.Location  = new Point(btnNuevaCita.Left - btnBloquear.Width - 12, y);
            };

            // ── GRID WRAPPER ──────────────────────────────────────────────────
            pnlGridWrapper.Dock      = DockStyle.Fill;
            pnlGridWrapper.BackColor = Color.FromArgb(249, 250, 251);

            // Header sticky — nunca scrollea
            pnlProfHeaders.Dock      = DockStyle.Top;
            pnlProfHeaders.Height    = 98;
            pnlProfHeaders.BackColor = Color.White;
            pnlProfHeaders.Paint    += PintarHeadersProfesionales;

            // Grid — scrollea solo
            dgvAgenda.Dock                                = DockStyle.Fill;
            dgvAgenda.BackgroundColor                     = Color.FromArgb(249, 250, 251);
            dgvAgenda.BorderStyle                         = BorderStyle.None;
            dgvAgenda.RowHeadersVisible                   = false;
            dgvAgenda.ColumnHeadersVisible                = false;
            dgvAgenda.CellBorderStyle                     = DataGridViewCellBorderStyle.None;
            dgvAgenda.GridColor                           = Color.FromArgb(249, 250, 251);
            dgvAgenda.ScrollBars                          = ScrollBars.Both;
            dgvAgenda.EnableHeadersVisualStyles           = false;
            dgvAgenda.AllowUserToAddRows                  = false;
            dgvAgenda.AllowUserToResizeRows               = false;
            dgvAgenda.ReadOnly                            = true;
            dgvAgenda.SelectionMode                       = DataGridViewSelectionMode.CellSelect;
            dgvAgenda.DefaultCellStyle.SelectionBackColor = Color.Transparent;
            dgvAgenda.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvAgenda.RowTemplate.Height                  = 84;
            dgvAgenda.CellPainting                       += PintarCelda;

            // Repintar header al scrollear para mantener alineación con columnas
            dgvAgenda.Scroll             += (s, e) => pnlProfHeaders.Invalidate();
            dgvAgenda.ColumnWidthChanged += (s, e) => pnlProfHeaders.Invalidate();

            // Orden dentro del wrapper — Fill va primero, Top después
            pnlGridWrapper.Controls.Add(dgvAgenda);
            pnlGridWrapper.Controls.Add(pnlProfHeaders);

            // ── FORM ──────────────────────────────────────────────────────────
            // Orden crítico: Fill → Top
            this.Controls.Add(pnlGridWrapper);
            this.Controls.Add(pnlTopBar);

            this.BackColor       = Color.FromArgb(249, 250, 251);
            this.FormBorderStyle = FormBorderStyle.None;
            this.KeyPreview      = true;
        }

        /// <summary>Botón outline gris claro (fondo blanco, borde #D1D5DB, texto #4B5563). Para topbar de Agenda.</summary>
        private static Guna.UI2.WinForms.Guna2Button BotonOutlineGris(string text, Size size, int radius, Font font)
        {
            return new Guna.UI2.WinForms.Guna2Button
            {
                Text            = text,
                Size            = size,
                BorderRadius    = radius,
                FillColor       = Color.White,
                ForeColor       = Color.FromArgb(75, 85, 99),
                Font            = font,
                BorderColor     = Color.FromArgb(209, 213, 219),
                BorderThickness = 1
            };
        }
    }
}
