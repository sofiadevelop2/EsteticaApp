using CapaDeNegocio.Services;
using CapaEntidad;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CapaPresentacionUI
{
    public partial class frmHorarioProfesional : Form
    {
        private readonly ProfessionalScheduleService _scheduleService;
        private readonly Professional _profesional;
        private readonly List<DayScheduleRow> _dayRows = new();
        private FlowLayoutPanel _rowsHost = null!;

        public frmHorarioProfesional(ProfessionalScheduleService scheduleService, Professional profesional)
        {
            InitializeComponent();
            _scheduleService = scheduleService ?? throw new ArgumentNullException(nameof(scheduleService));
            _profesional = profesional ?? throw new ArgumentNullException(nameof(profesional));

            BuildUI();
            CargarHorarios();
            // Ensure Lunes (day 1) is always visible after data loads
            _rowsHost.AutoScrollPosition = new Point(0, 0);
        }

        private void BuildUI()
        {
            Text = $"Horario - {_profesional.FullName}";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.None;
            int modalHeight = Math.Min(860, Screen.PrimaryScreen?.WorkingArea.Height - 20 ?? 860);
            Size = new Size(720, modalHeight);
            BackColor = Color.White;
            Controls.Clear();

            var shell = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                BorderRadius = 12,
                FillColor = Color.White,
                Padding = new Padding(0)
            };
            Controls.Add(shell);

            var lblTitulo = new Label
            {
                AutoSize = true,
                Text = "Horario profesional",
                Font = new Font(UiTheme.FontFamily, 18F, FontStyle.Bold),
                ForeColor = UiTheme.TextPrimary,
                Location = new Point(36, 38)
            };
            shell.Controls.Add(lblTitulo);

            var body = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(36, 96, 36, 10)
            };
            shell.Controls.Add(body);

            _rowsHost = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = false,
                BackColor = Color.White,
                Padding = new Padding(0)
            };
            body.Controls.Add(_rowsHost);

            for (int day = 1; day <= 7; day++)
            {
                var row = new DayScheduleRow(day, _scheduleService.ObtenerNombreDia(day));
                _dayRows.Add(row);
                _rowsHost.Controls.Add(row);
            }

            var footer = new Guna2Panel
            {
                Dock = DockStyle.Bottom,
                Height = 126,
                FillColor = UiTheme.GhostWhite
            };
            shell.Controls.Add(footer);

            var btnCancelar = new Guna2Button
            {
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                BorderColor = UiTheme.ButtonOutlineBorder,
                BorderRadius = 12,
                BorderThickness = 1,
                Cursor = Cursors.Hand,
                FillColor = UiTheme.ButtonOutlineFill,
                Font = new Font(UiTheme.FontFamily, 11F, FontStyle.Bold),
                ForeColor = UiTheme.ButtonSecondaryFg,
                Text = "Cancelar",
                Location = new Point(223, 27),
                Size = new Size(180, 72)
            };
            btnCancelar.Click += (s, e) => Close();
            footer.Controls.Add(btnCancelar);

            var btnGuardar = new Guna2Button
            {
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                BorderRadius = 12,
                FillColor = UiTheme.ButtonPrimary,
                HoverState = { FillColor = UiTheme.AccentPrimaryHover },
                Font = new Font(UiTheme.FontFamily, 11F, FontStyle.Bold),
                ForeColor = UiTheme.ButtonPrimaryText,
                Text = "Guardar",
                Location = new Point(427, 27),
                Size = new Size(265, 72)
            };
            btnGuardar.Click += BtnGuardar_Click;
            footer.Controls.Add(btnGuardar);

            lblTitulo.BringToFront();
        }

        private void CargarHorarios()
        {
            var horarios = _scheduleService.ObtenerHorariosPorProfesional(_profesional.ProfessionalId);
            foreach (var horario in horarios)
            {
                var row = _dayRows.FirstOrDefault(r => r.DayOfWeekValue == horario.DayOfWeek);
                row?.SetData(horario.IsWorkingDay, horario.StartTime, horario.EndTime);
            }
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            try
            {
                var horarios = _dayRows.Select(r => new ProfessionalSchedule
                {
                    ProfessionalId = _profesional.ProfessionalId,
                    DayOfWeek = r.DayOfWeekValue,
                    IsWorkingDay = r.IsWorkingDay,
                    StartTime = r.IsWorkingDay ? r.StartTime : TimeSpan.Zero,
                    EndTime = r.IsWorkingDay ? r.EndTime : TimeSpan.Zero
                }).ToList();

                _scheduleService.GuardarHorariosProfesional(_profesional.ProfessionalId, horarios);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                // Mostrar la excepción más interna para diagnóstico preciso
                var inner = ex.InnerException?.InnerException ?? ex.InnerException ?? ex;
                MessageBox.Show($"No se pudo guardar el horario: {inner.Message}",
                    "Horario", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }

    public sealed class DayScheduleRow : Guna2Panel
    {
        public int DayOfWeekValue { get; }

        private readonly Guna2ToggleSwitch _toggle;
        private readonly Guna2TextBox _start;
        private readonly Guna2TextBox _end;
        private readonly Label _status;

        public bool IsWorkingDay => _toggle.Checked;
        public TimeSpan StartTime => ParseHora(_start.Text);
        public TimeSpan EndTime => ParseHora(_end.Text);

        public DayScheduleRow(int dayOfWeek, string dayName)
        {
            DayOfWeekValue = dayOfWeek;
            Size = new Size(648, 76);
            Margin = new Padding(0, 0, 0, 7);
            BackColor = Color.White;
            FillColor = Color.White;
            BorderRadius = 8;
            BorderColor = Color.FromArgb(220, 220, 220);
            BorderThickness = 1;
            ShadowDecoration.Enabled = false;

            var lblDay = new Label
            {
                Text = dayName,
                Font = new Font(UiTheme.FontFamily, 12F, FontStyle.Bold),
                ForeColor = UiTheme.TextPrimary,
                Location = new Point(20, 22),
                Size = new Size(150, 32),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft
            };
            Controls.Add(lblDay);

            _toggle = new Guna2ToggleSwitch
            {
                CheckedState = { FillColor = Color.FromArgb(24, 24, 42), InnerColor = Color.White },
                UncheckedState = { FillColor = Color.FromArgb(219, 219, 219), InnerColor = Color.White },
                Location = new Point(176, 20),
                Size = new Size(52, 30),
                Checked = true
            };
            _toggle.CheckedChanged += (s, e) => UpdateState();
            Controls.Add(_toggle);

            _status = new Label
            {
                Font = new Font(UiTheme.FontFamily, 10F, FontStyle.Bold),
                ForeColor = UiTheme.TextSecondary,
                Location = new Point(234, 22),
                Size = new Size(50, 26),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft
            };
            Controls.Add(_status);

            _start = CrearHoraInput(new Point(272, 14));
            _start.Text = "09:00";
            Controls.Add(_start);

            _end = CrearHoraInput(new Point(456, 14));
            _end.Text = "18:00";
            Controls.Add(_end);

            UpdateState();
        }

        public void SetData(bool isWorking, TimeSpan start, TimeSpan end)
        {
            _toggle.Checked = isWorking;
            _start.Text = FormatearHora(start == TimeSpan.Zero ? TimeSpan.FromHours(9) : start);
            _end.Text = FormatearHora(end == TimeSpan.Zero ? TimeSpan.FromHours(18) : end);
            UpdateState();
        }

        private void UpdateState()
        {
            bool enabled = _toggle.Checked;
            _start.Enabled = enabled;
            _end.Enabled = enabled;
            _status.Text = enabled ? "Sí" : "No";
            _status.ForeColor = enabled ? UiTheme.TextPrimary : UiTheme.TextSecondary;
            _start.ForeColor = enabled ? UiTheme.TextPrimary : Color.FromArgb(170, 170, 170);
            _end.ForeColor = enabled ? UiTheme.TextPrimary : Color.FromArgb(170, 170, 170);
            _start.FillColor = Color.White;
            _end.FillColor = Color.White;
        }

        private static Guna2TextBox CrearHoraInput(Point location)
        {
            var input = new Guna2TextBox
            {
                Location = location,
                Size = new Size(172, 48),
                BorderRadius = 7,
                BorderColor = Color.FromArgb(220, 220, 220),
                BorderThickness = 1,
                FillColor = Color.White,
                Font = new Font(UiTheme.FontFamily, 12F, FontStyle.Regular),
                ForeColor = UiTheme.TextPrimary,
                Margin = new Padding(0),
                MaxLength = 5,
                TextOffset = new Point(6, 1)
            };

            input.DisabledState.FillColor = Color.White;
            input.DisabledState.ForeColor = Color.FromArgb(170, 170, 170);
            input.DisabledState.BorderColor = Color.FromArgb(235, 235, 235);

            return input;
        }

        private static string FormatearHora(TimeSpan hora)
        {
            return $"{(int)hora.TotalHours:00}:{hora.Minutes:00}";
        }

        private static TimeSpan ParseHora(string value)
        {
            if (TimeSpan.TryParseExact(value.Trim(), @"hh\:mm", null, out var hora))
                return hora;

            throw new FormatException("Use el formato HH:mm para los horarios.");
        }
    }
}
