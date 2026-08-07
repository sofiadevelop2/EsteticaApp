using CapaDeNegocio;
using CapaDeNegocio.Services;
using CapaEntidad;
using CapaEntidad.Entities;
using CapaEntidad.Enums;
using CapaPresentacionUI.Base;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace CapaPresentacionUI
{
    public partial class frmAuditoria : SecureForm
    {
        private readonly AuditService _auditService;
        private readonly UsuarioService _usuarioService;

        private List<AuditLogVM> _logsCargados = new();

        public frmAuditoria(AuditService auditService, UsuarioService usuarioService, PermissionService permissionService)
            : base(permissionService)
        {
            InitializeComponent();
            _auditService   = auditService;
            _usuarioService = usuarioService;

            ConfigurarUI();
            ConfigurarGrilla();

            this.Load += (s, e) => { this.Dock = DockStyle.Fill; CargarLogs(); };
        }

        private void ConfigurarUI()
        {
            cboModulo.Items.Clear();
            cboModulo.Items.AddRange(new object[]
            {
                "Todos", "Punto de Venta", "Inventario", "Control de Caja",
                "Servicios", "Seguridad", "Clientes", "Agenda"
            });
            cboModulo.SelectedIndex = 0;

            var timer = new System.Windows.Forms.Timer { Interval = 400 };
            timer.Tick                        += (s, e) => { timer.Stop(); CargarLogs(); };
            txtBuscar.TextChanged             += (s, e) => { timer.Stop(); timer.Start(); };
            cboModulo.SelectedIndexChanged    += (s, e) => CargarLogs();
        }

        private void ConfigurarGrilla()
        {
            dgvAuditoria.AutoGenerateColumns = false;
            dgvAuditoria.Columns.Clear();
            DataGridViewStyler.ApplyModernStyle(dgvAuditoria);
            dgvAuditoria.RowTemplate.Height = 62;

            dgvAuditoria.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "Timestamp", HeaderText = "TIMESTAMP", DataPropertyName = "FechaStr", Width = 160 });

            dgvAuditoria.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "Usuario", HeaderText = "USUARIO", DataPropertyName = "UserName", Width = 180 });

            dgvAuditoria.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "Accion", HeaderText = "ACCIÓN", DataPropertyName = "Accion", Width = 160,
              DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } });

            dgvAuditoria.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "Modulo", HeaderText = "MÓDULO", DataPropertyName = "Modulo", Width = 150 });

            dgvAuditoria.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "Detalle", HeaderText = "DETALLE", DataPropertyName = "Detalles",
              AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });

            dgvAuditoria.CellFormatting += DgvAuditoria_CellFormatting;
            dgvAuditoria.CellPainting   += DgvAuditoria_CellPainting;
            dgvAuditoria.CellToolTipTextNeeded += DgvAuditoria_CellToolTipTextNeeded;
        }

        private void DgvAuditoria_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string colName = dgvAuditoria.Columns[e.ColumnIndex].Name;

            if (colName == "Timestamp")
                e.CellStyle!.ForeColor = Color.FromArgb(156, 163, 175);

            if (colName == "Accion")
            {
                string val = e.Value?.ToString() ?? "";
                (Color bg, Color fg) = GetAccionColors(val);
                e.CellStyle!.BackColor  = bg;
                e.CellStyle.ForeColor  = fg;
                e.CellStyle.SelectionBackColor = bg;
                e.CellStyle.SelectionForeColor = fg;
                e.CellStyle.Font       = new Font(UiTheme.FontFamily ?? "Segoe UI", 8.5F, FontStyle.Bold);
            }
        }

        private static (Color bg, Color fg) GetAccionColors(string accion)
        {
            if (accion.Contains("VENTA") || accion.Contains("CREAR") || accion.Contains("ABRIR"))
                return (Color.FromArgb(240, 253, 244), Color.FromArgb(21, 128, 61));
            if (accion.Contains("ELIMINAR") || accion.Contains("CERRAR") || accion.Contains("ANULAR"))
                return (Color.FromArgb(254, 242, 242), Color.FromArgb(185, 28, 28));
            if (accion.Contains("AJUSTE") || accion.Contains("EDITAR") || accion.Contains("MODIFICAR"))
                return (Color.FromArgb(255, 251, 235), Color.FromArgb(180, 83, 9));
            return (Color.FromArgb(243, 244, 246), Color.FromArgb(75, 85, 99));
        }

        private void DgvAuditoria_CellToolTipTextNeeded(object? sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvAuditoria.Columns[e.ColumnIndex].Name != "Detalle") return;
            if (_logsCargados.Count <= e.RowIndex) return;

            string detalle = _logsCargados[e.RowIndex].Detalles;
            if (!string.IsNullOrEmpty(detalle))
                e.ToolTipText = detalle;
        }

        private void DgvAuditoria_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvAuditoria.Columns[e.ColumnIndex].Name != "Usuario") return;
            if (_logsCargados.Count <= e.RowIndex) return;

            var vm = _logsCargados[e.RowIndex];

            e.Paint(e.ClipBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);

            bool selected = (e.State & DataGridViewElementStates.Selected) != 0;
            var bg = selected ? e.CellStyle!.SelectionBackColor : Color.White;
            using var bgBrush = new SolidBrush(bg);
            e.Graphics!.FillRectangle(bgBrush, e.CellBounds);

            // Name (bold)
            using var nameFont = new Font(UiTheme.FontFamily, 9.5F, FontStyle.Bold);
            using var roleFont = new Font("Segoe UI", 8F);
            using var nameBrush = new SolidBrush(Color.FromArgb(38, 49, 63));
            using var roleBrush = new SolidBrush(Color.FromArgb(156, 163, 175));

            int x = e.CellBounds.X + 12;
            int yName = e.CellBounds.Y + 12;
            int yRole = yName + 20;

            e.Graphics.DrawString(vm.UserName, nameFont, nameBrush, x, yName);
            e.Graphics.DrawString(vm.RoleName, roleFont, roleBrush, x, yRole);

            e.Handled = true;
        }

        private void CargarLogs()
        {
            try
            {
                var desde  = DateTime.Today.AddDays(-60);
                var hasta  = DateTime.Now;
                string? modulo = cboModulo.SelectedItem?.ToString() == "Todos"
                    ? null : cboModulo.SelectedItem?.ToString();

                var logs = _auditService.ObtenerLogs(desde, hasta, null, txtBuscar.Text.Trim());

                if (!string.IsNullOrEmpty(modulo))
                    logs = logs.Where(l => l.Modulo?.Contains(modulo, StringComparison.OrdinalIgnoreCase) == true).ToList();

                _logsCargados = logs.OrderByDescending(l => l.Fecha).Select(l => new AuditLogVM
                {
                    FechaStr  = l.Fecha.ToString("yyyy-MM-dd HH:mm:ss"),
                    UserName  = l.UserNameSnapshot ?? l.User?.Username ?? "Sistema",
                    RoleName  = l.User?.Role?.Name ?? "Sistema",
                    Accion    = l.Accion ?? "",
                    Modulo    = l.Modulo ?? "",
                    Detalles  = l.Detalles ?? ""
                }).ToList();

                dgvAuditoria.DataSource = _logsCargados;
            }
            catch { }
        }

        private class AuditLogVM
        {
            public string FechaStr { get; set; } = "";
            public string UserName  { get; set; } = "";
            public string RoleName  { get; set; } = "";
            public string Accion    { get; set; } = "";
            public string Modulo    { get; set; } = "";
            public string Detalles  { get; set; } = "";
        }

        protected override Module GetCurrentModule() => Module.Auditoria;
    }
}
