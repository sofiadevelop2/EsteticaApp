using CapaDeNegocio;
using CapaDeNegocio.Services;
using CapaEntidad;
using CapaEntidad.Enums;
using CapaPresentacionUI.Base;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace CapaPresentacionUI
{
    public partial class frmAgenda : SecureForm
    {
        private readonly ReservationService          _reservaService;
        private readonly ProfessionalService         _profService;
        private readonly ProfessionalScheduleService _scheduleService;
        private readonly IServiceProvider            _sp;

        private DateTime              _fecha       = DateTime.Today;
        private List<Professional>    _profesionales = new();
        private List<Reservation>     _citas         = new();
        private Dictionary<int, int>  _mapCol        = new();
        private bool                  _refrescando   = false;

        // Hover popup
        private Panel _pnlPopup     = null!;
        private System.Windows.Forms.Timer _popupTimer = null!;
        private DatoCelda? _popupDato;

        // Rango de horas dinámico (se recalcula en cada refresh con config + reservas existentes)
        private int _horaInicio = 6;
        private int _horaFin    = 21;
        private int _totalSlots = 30;
        private const int SlotMins = 30;
        private const int ColHoraW = 64;

        private void RecalcularRangoHoras()
        {
            // Base: configuración del negocio
            var cfg = CapaEntidad.Config.ConfigManager.Load();
            int aperturaH = TimeSpan.TryParse(cfg.HoraApertura, out var ta) ? ta.Hours : 9;
            int cierreH   = TimeSpan.TryParse(cfg.HoraCierre,   out var tc) ? (tc.Minutes > 0 ? tc.Hours + 1 : tc.Hours) : 20;

            // Extender el rango si hay reservas fuera de la franja de configuración
            int minRes = aperturaH;
            int maxRes = cierreH;
            if (_citas.Count > 0)
            {
                minRes = _citas.Min(c => c.Date.Hour);
                maxRes = _citas.Max(c => c.EndDate.Hour + (c.EndDate.Minute > 0 ? 1 : 0));
            }

            _horaInicio = Math.Min(aperturaH, minRes);
            _horaFin    = Math.Max(cierreH,   maxRes);
            if (_horaFin <= _horaInicio) _horaFin = _horaInicio + 1;
            _totalSlots = (_horaFin - _horaInicio) * 60 / SlotMins;
        }

        private static readonly Dictionary<string, (Color bg, Color bar, Color badgeBg, Color badgeFg)> EstadoColores = new()
        {
            ["Pendiente"]  = (Color.FromArgb(255, 243, 224), Color.FromArgb(245, 124, 0),
                              Color.FromArgb(255, 243, 224), Color.FromArgb(140, 80, 0)),
            ["En curso"]   = (Color.FromArgb(237, 232, 253), Color.FromArgb(94, 53, 177),
                              Color.FromArgb(237, 232, 253), Color.FromArgb(73, 50, 140)),
            ["Completado"] = (Color.FromArgb(232, 245, 233), Color.FromArgb(46, 125, 50),
                              Color.FromArgb(232, 245, 233), Color.FromArgb(27, 94, 32)),
            ["Confirmado"] = (Color.FromArgb(214, 236, 250), Color.FromArgb(30, 136, 229),
                              Color.FromArgb(214, 236, 250), Color.FromArgb(21, 101, 192)),
            ["Cancelado"]  = (Color.FromArgb(253, 232, 240), Color.FromArgb(216, 27, 96),
                              Color.FromArgb(253, 232, 240), Color.FromArgb(136, 14, 79)),
        };

        private static readonly Dictionary<string, Color> EstadoDot = new()
        {
            ["Pendiente"]  = Color.FromArgb(245, 124, 0),
            ["En curso"]   = Color.FromArgb(94, 53, 177),
            ["Completado"] = Color.FromArgb(46, 125, 50),
            ["Confirmado"] = Color.FromArgb(30, 136, 229),
            ["Cancelado"]  = Color.FromArgb(216, 27, 96),
        };
        private static string NormalizarEstado(string? estado)
        {
            if (string.IsNullOrWhiteSpace(estado)) return "Pendiente";
            var s = estado.Trim().ToLowerInvariant();
            if (s == "en curso" || s == "en_curso") return "En curso";
            // "pagada"/"pagado" son legacy: ahora el único estado final es "Completado".
            if (s == "completado" || s == "pagada" || s == "pagado") return "Completado";
            if (s == "confirmado") return "Confirmado";
            if (s == "cancelado" || s == "cancelada") return "Cancelado";
            return "Pendiente";
        }

        public frmAgenda(ReservationService rs, ProfessionalService ps, ProfessionalScheduleService scs, IServiceProvider sp, PermissionService permissionService)
            : base(permissionService)
        {
            _reservaService  = rs;
            _profService     = ps;
            _scheduleService = scs;
            _sp              = sp;

            InitializeComponent();
            InicializarPopup();
            ConfigurarEventos();
            Load += (s, e) =>
            {
                pnlTopBar.Width = this.Width;
                RefrescarTodo();
            };

            _reservaService.OnReservasChanged  += RefrescarGrillaDesdeEvento;
            _scheduleService.OnHorariosChanged += RefrescarGrillaDesdeEvento;
            HandleDestroyed += (s, e) =>
            {
                _reservaService.OnReservasChanged  -= RefrescarGrillaDesdeEvento;
                _scheduleService.OnHorariosChanged -= RefrescarGrillaDesdeEvento;
            };
        }

        // â”€â”€ Popup de hover â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

        private void InicializarPopup()
        {
            _pnlPopup = new Panel
            {
                Size        = new Size(430, 10),
                BackColor   = Color.Transparent,
                Visible     = false,
                BorderStyle = BorderStyle.None,
            };
            _pnlPopup.Paint   += PintarBordePopup;
            _pnlPopup.MouseLeave += (_, _) => IniciarOcultarPopup();

            _popupTimer = new System.Windows.Forms.Timer { Interval = 180 };
            _popupTimer.Tick += (_, _) => { _popupTimer.Stop(); OcultarPopup(); };

            this.Controls.Add(_pnlPopup);
            _pnlPopup.BringToFront();
        }

        private void PintarBordePopup(object? sender, PaintEventArgs e)
        {
            var g    = e.Graphics;
            var rect = new Rectangle(0, 0, _pnlPopup.Width - 1, _pnlPopup.Height - 1);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = RoundedRect(rect, 10);
            using var brush = new SolidBrush(UiTheme.InputFill);
            using var pen = new Pen(UiTheme.BorderLight, 1);
            g.FillPath(brush, path);
            g.DrawPath(pen, path);
            g.SmoothingMode = SmoothingMode.Default;
        }

        private void MostrarPopup(DatoCelda dato, int row, int col)
        {
            _popupTimer.Stop();
            if (_popupDato?.Reserva.ReservationId == dato.Reserva.ReservationId && _pnlPopup.Visible)
                return;

            _popupDato = dato;
            ConstruirContenidoPopup(dato);

            // Popup centrado en la zona visible para que no quede oculto en los extremos.
            var cellRect = dgvAgenda.GetCellDisplayRectangle(col, row, true);
            int centerX  = dgvAgenda.Left + (dgvAgenda.Width - _pnlPopup.Width) / 2;
            int desiredY = dgvAgenda.Top + cellRect.Top - (_pnlPopup.Height / 2);
            int minY     = pnlProfHeaders.Bottom + 8;
            int maxY     = ClientSize.Height - _pnlPopup.Height - 8;
            int centerY  = Math.Max(minY, Math.Min(maxY, desiredY));

            _pnlPopup.Location = new Point(Math.Max(8, centerX), Math.Max(8, centerY));
            _pnlPopup.BringToFront();
            _pnlPopup.Visible = true;
        }

        private void IniciarOcultarPopup() => _popupTimer.Start();
        private void OcultarPopup()
        {
            _pnlPopup.Visible = false;
            _popupDato        = null;
        }

        private void ConstruirContenidoPopup(DatoCelda dato)
        {
            _pnlPopup.Controls.Clear();

            var r      = dato.Reserva;
            int pad    = 18;
            int y      = pad;
            int width  = _pnlPopup.Width - pad * 2;

            var estado = NormalizarEstado(r.Status);
            EstadoColores.TryGetValue(estado, out var colEstado);
            if (colEstado.bg == default) colEstado = EstadoColores["Pendiente"];

            var lblNombre = new Label
            {
                Text      = r.ClienteNombre ?? "Sin cliente",
                Font      = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(38, 38, 38),
                AutoSize  = false,
                Size      = new Size(width, 24),
                Location  = new Point(pad, y)
            };
            _pnlPopup.Controls.Add(lblNombre);
            y += 25;

            if (!string.IsNullOrEmpty(r.ServicioNombre))
            {
                var lblServ = new Label
                {
                    Text      = r.ServicioNombre,
                    Font      = new Font("Segoe UI", 9.5F),
                    ForeColor = Color.FromArgb(66, 66, 66),
                    AutoSize  = false,
                    Size      = new Size(width, 22),
                    Location  = new Point(pad, y)
                };
                _pnlPopup.Controls.Add(lblServ);
                y += 26;
            }

            var chip = new Label
            {
                Text = estado,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = colEstado.badgeFg,
                BackColor = colEstado.badgeBg,
                AutoSize = true,
                Padding = new Padding(9, 2, 9, 2),
                Location = new Point(pad, y)
            };
            _pnlPopup.Controls.Add(chip);
            y += 32;

            var sep1 = new Panel { BackColor = Color.FromArgb(222, 222, 222), Size = new Size(width, 1), Location = new Point(pad, y) };
            _pnlPopup.Controls.Add(sep1);
            y += 12;

            string horaStr = $"{r.Date:HH:mm} — {r.EndDate:HH:mm} hs";
            AgregarLineaPopup(ref y, pad, width, horaStr);
            if (!string.IsNullOrEmpty(r.ProfesionalNombre))
                AgregarLineaPopup(ref y, pad, width, r.ProfesionalNombre);
            if (r.AgreedPrice > 0)
                AgregarLineaPopup(ref y, pad, width, $"${r.AgreedPrice:N0}", Color.FromArgb(56, 119, 35));

            y += pad - 2;
            _pnlPopup.Height = y;
        }

        private void AgregarLineaPopup(ref int y, int pad, int width, string texto, Color? colorTexto = null)
        {
            var pnl = new Panel { BackColor = Color.Transparent, Size = new Size(width, 24), Location = new Point(pad, y) };
            var lblTxt = new Label
            {
                Text      = texto,
                Font      = new Font("Segoe UI", 9.5F),
                ForeColor = colorTexto ?? Color.FromArgb(33, 33, 33),
                AutoSize  = false,
                Size      = new Size(width, 24),
                Location  = new Point(0, 1)
            };
            pnl.Controls.Add(lblTxt);
            _pnlPopup.Controls.Add(pnl);
            y += 32;
        }
        // Refresco y navegaciÃ³n â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

        private void RefrescarGrillaDesdeEvento()
        {
            if (IsHandleCreated && !IsDisposed)
                BeginInvoke(new Action(RefrescarGrilla));
        }

        private void ConfigurarEventos()
        {
            btnNuevaCita.Click += (s, e) => AbrirNueva();
            btnBloquear.Click  += (s, e) => AbrirBloqueo();
            btnPrev.Click      += (s, e) => { _fecha = _fecha.AddDays(-1); RefrescarTodo(); };
            btnNext.Click      += (s, e) => { _fecha = _fecha.AddDays(1);  RefrescarTodo(); };
            btnHoy.Click       += (s, e) => { _fecha = DateTime.Today;     RefrescarTodo(); };

            cboProfesionales.SelectedIndexChanged += (s, e) => RefrescarGrilla();

            dtpCalendario.ValueChanged += (s, e) =>
            {
                _fecha = dtpCalendario.Value.Date;
                RefrescarTodo();
            };

            dgvAgenda.CellDoubleClick  += Dgv_CellDoubleClick;
            dgvAgenda.CellClick        += Dgv_CellClick;
            dgvAgenda.CellMouseClick   += Dgv_CellMouseClick;
            dgvAgenda.CellMouseEnter   += Dgv_CellMouseEnter;
            dgvAgenda.CellMouseLeave   += Dgv_CellMouseLeave;

            this.KeyDown += (s, e) =>
            {
                if (e.Control && e.KeyCode == Keys.Left)  { _fecha = _fecha.AddDays(-1); RefrescarTodo(); }
                if (e.Control && e.KeyCode == Keys.Right) { _fecha = _fecha.AddDays(1);  RefrescarTodo(); }
            };
        }

        private void RefrescarTodo()
        {
            if (_refrescando) return;
            _refrescando = true;
            try
            {
                lblTitulo.Text = "Agenda del Día";
                dtpCalendario.Value = _fecha;

                _profesionales = _profService.ListarActivos();
                if (_userRole == UserRole.Profesional)
                {
                    int userId = _currentUser.UserId;
                    _profesionales = _profesionales.Where(p => p.UserId == userId).ToList();
                }

                cboProfesionales.Items.Clear();
                cboProfesionales.Items.Add("Todos los profesionales");
                foreach (var p in _profesionales)
                    cboProfesionales.Items.Add(p.FullName);
                cboProfesionales.SelectedIndex = 0;

                RefrescarGrilla();
            }
            finally { _refrescando = false; }
        }

        private void RefrescarGrilla()
        {
            var profsVisibles = FiltrarProfesionales();
            try
            {
                _citas = _reservaService.ObtenerPorFecha(_fecha);
            }
            catch
            {
                // Fallback visual: no romper la Agenda si falla la consulta.
                _citas = new List<Reservation>();
            }

            RecalcularRangoHoras();
            ConfigurarColumnas(profsVisibles);
            CargarFilas(profsVisibles);

            BeginInvoke(new Action(() => pnlProfHeaders.Invalidate()));
        }

        private List<Professional> FiltrarProfesionales()
        {
            if (cboProfesionales.SelectedIndex <= 0) return _profesionales;
            var nombre = cboProfesionales.SelectedItem?.ToString();
            return _profesionales.Where(p => p.FullName == nombre).ToList();
        }

        private void ConfigurarColumnas(List<Professional> profs)
        {
            dgvAgenda.Columns.Clear();
            _mapCol.Clear();

            dgvAgenda.Columns.Add(new DataGridViewTextBoxColumn
            {
                Width    = ColHoraW,
                ReadOnly = true,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.TopCenter }
            });

            for (int i = 0; i < profs.Count; i++)
            {
                var p   = profs[i];
                int col = i + 1;
                _mapCol[p.ProfessionalId] = col;

                dgvAgenda.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Tag          = p,
                    Width        = 180,
                    MinimumWidth = 180,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                    ReadOnly     = true
                });
            }

            // Alto del header según la letra real, para que respete la escala de Windows.
            using (var fN = new Font("Segoe UI", 10.5F, FontStyle.Bold))
            using (var fE = new Font("Segoe UI", 9F))
                pnlProfHeaders.Height = 10 + fN.Height + 6 + fE.Height * 2 + 16;
        }

        private void CargarFilas(List<Professional> profs)
        {
            dgvAgenda.Rows.Clear();

            var mapa = new Dictionary<(int profId, int slot), Reservation>();
            foreach (var c in _citas)
            {
                int ini = SlotDe(c.Date);
                int fin = SlotDe(c.EndDate);
                for (int s = ini; s < fin; s++)
                    mapa[(c.ProfessionalId, s)] = c;
            }

            // Deuda real por cliente (fuente única: ventas pendientes + reservas vencidas sin
            // pagar), batcheada para evitar N+1 en el render. La deuda se calcula del ledger,
            // no se lee de una columna almacenada (que quedaría desincronizada).
            var deudas = new Dictionary<int, DeudaDetalleDTO>();
            var clienteService = _sp.GetService<ClienteService>();
            if (clienteService != null)
            {
                var clientIds = _citas.Where(c => !c.IsBlock && c.ClientId.HasValue)
                                      .Select(c => c.ClientId!.Value).Distinct().ToList();
                if (clientIds.Count > 0)
                    deudas = clienteService.ObtenerDeudaDetalladaBatch(clientIds);
            }

            for (int s = 0; s < _totalSlots; s++)
            {
                var row = new DataGridViewRow();
                row.CreateCells(dgvAgenda);
                row.Height = 84;

                var ts = TimeSpan.FromMinutes(_horaInicio * 60 + s * SlotMins);
                row.Cells[0].Value = ts.Minutes == 0 ? ts.ToString(@"hh\:mm") : "";

                for (int i = 0; i < profs.Count; i++)
                {
                    int col  = i + 1;
                    var prof = profs[i];

                    if (mapa.TryGetValue((prof.ProfessionalId, s), out var cita))
                    {
                        bool esPrimero  = s == SlotDe(cita.Date);
                        int  durSlots   = SlotDe(cita.EndDate) - SlotDe(cita.Date);
                        bool conDeuda   = cita.ClientId.HasValue
                            && deudas.TryGetValue(cita.ClientId.Value, out var _d) && _d.Total > 0;
                        bool conAlergia = !string.IsNullOrEmpty(cita.Client?.Allergies);

                        row.Cells[col].Tag = new DatoCelda(cita, esPrimero, durSlots, conDeuda, conAlergia);
                    }
                }

                dgvAgenda.Rows.Add(row);
            }
        }

        private int SlotDe(DateTime dt)
        {
            int mins = (dt.Hour - _horaInicio) * 60 + dt.Minute;
            return Math.Max(0, Math.Min(_totalSlots - 1, mins / SlotMins));
        }

        // â”€â”€ Painting â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

        private void PintarHeadersProfesionales(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Color.White);

            if (dgvAgenda.Columns.Count > 1 &&
                dgvAgenda.GetColumnDisplayRectangle(1, false).Width == 0)
            {
                BeginInvoke(new Action(() => pnlProfHeaders.Invalidate()));
                return;
            }

            using var fNombre = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            using var fEsp    = new Font("Segoe UI", 9F);
            int hNombre = fNombre.Height + 4;      // alto según la letra real (respeta la escala de Windows)
            int hEsp    = fEsp.Height * 2 + 4;     // dos renglones completos

            for (int c = 1; c < dgvAgenda.Columns.Count; c++)
            {
                var prof = dgvAgenda.Columns[c].Tag as Professional;
                if (prof == null) continue;

                var colRect = dgvAgenda.GetColumnDisplayRectangle(c, false);
                int x = colRect.X;
                int w = colRect.Width;

                TextRenderer.DrawText(g, prof.FullName, fNombre,
                    new Rectangle(x + 12, 10, w - 20, hNombre),
                    Color.FromArgb(17, 24, 39),
                    TextFormatFlags.Left | TextFormatFlags.EndEllipsis);

                var servicios    = prof.Services ?? new List<Service>();
                var especialidades = servicios.Any()
                    ? string.Join(", ", servicios.Select(s => s.Name).Take(2))
                    : "Sin especialidad";
                TextRenderer.DrawText(g, especialidades, fEsp,
                    new Rectangle(x + 12, 10 + hNombre + 2, w - 20, hEsp),
                    Color.FromArgb(107, 114, 128),
                    TextFormatFlags.Left | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);

            }
        }

        private void PintarCelda(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            e.Handled = true;
            e.PaintBackground(e.CellBounds, false);
            if (e.ColumnIndex == 0)
            {
                var txt = e.FormattedValue?.ToString() ?? "";
                if (!string.IsNullOrEmpty(txt))
                    TextRenderer.DrawText(e.Graphics, txt,
                        new Font("Segoe UI", 9F),
                        e.CellBounds,
                        Color.FromArgb(156, 163, 175),
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.NoPadding);

                return;
            }

            var dato = dgvAgenda.Rows[e.RowIndex].Cells[e.ColumnIndex].Tag as DatoCelda;
            if (dato == null || !dato.EsPrimero) return;
            var paintState = e.Graphics.Save();
            try
            {
                e.Graphics.SetClip(dgvAgenda.DisplayRectangle);
                var rectMultiSlot = ObtenerRectMultiSlot(e.RowIndex, e.ColumnIndex, dato.DurSlots);
                DibujarTarjeta(e.Graphics, rectMultiSlot, dato);
            }
            finally
            {
                e.Graphics.Restore(paintState);
            }
        }

        private Rectangle ObtenerRectMultiSlot(int rowIndex, int colIndex, int durSlots)
        {
            var primerRect = dgvAgenda.GetCellDisplayRectangle(colIndex, rowIndex, true);
            if (durSlots <= 1) return primerRect;

            int lastRow    = Math.Min(dgvAgenda.Rows.Count - 1, rowIndex + durSlots - 1);
            var ultimoRect = dgvAgenda.GetCellDisplayRectangle(colIndex, lastRow, true);
            return Rectangle.FromLTRB(primerRect.Left, primerRect.Top, primerRect.Right, ultimoRect.Bottom);
        }

        private void DibujarTarjeta(Graphics g, Rectangle cellRect, DatoCelda dato)
        {
            var r      = dato.Reserva;
            int height = 68;
            int width  = cellRect.Width - 12;
            if (width > 360) width = 360;
            if (width < 160) width = cellRect.Width - 12;

            var rect = new Rectangle(cellRect.X + 6, cellRect.Y + 8, width, height);
            if (rect.Height < 16 || rect.Width < 20) return;

            if (r.IsBlock) { DibujarBloqueo(g, rect, r); return; }

            var estado = NormalizarEstado(r.Status);
            if (!EstadoColores.TryGetValue(estado, out var colores))
                colores = EstadoColores["Pendiente"];

            var (bgColor, barColor, _, _) = colores;

            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Fondo con bordes más redondeados
            using var pathBg  = RoundedRect(rect, 12);
            using var brushBg = new SolidBrush(bgColor);
            g.FillPath(brushBg, pathBg);

            // Barra lateral más prominente
            var barRect = new Rectangle(rect.X, rect.Y, 5, rect.Height);
            using var pathBar  = RoundedRectLeft(barRect, 12);
            using var brushBar = new SolidBrush(barColor);
            g.FillPath(brushBar, pathBar);

            g.SmoothingMode = SmoothingMode.Default;

            int cx = rect.X + 14;
            int cy = rect.Y + 8;
            int cw = rect.Width - 28;

            // Badges de deuda/alergia (esquina superior derecha). Reservamos su ancho para
            // achicar el nombre: un nombre largo corta con "…" antes de tocar los badges.
            const int badgeD = 16;
            int nBadges = (dato.ConDeuda ? 1 : 0) + (dato.ConAlergia ? 1 : 0);
            int badgeArea = nBadges > 0 ? nBadges * badgeD + (nBadges - 1) * 4 + 8 : 0;

            // Nombre del cliente - más grande y legible
            TextRenderer.DrawText(g, r.ClienteNombre ?? "",
                new Font("Segoe UI", 9.5F, FontStyle.Bold),
                new Rectangle(cx, cy, cw - badgeArea, 22),
                Color.FromArgb(17, 24, 39),
                TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter);

            // Deuda ($, ámbar) más a la derecha; alergia (!, rojo) a su izquierda.
            if (nBadges > 0)
            {
                int by = cy + (22 - badgeD) / 2;
                int bx = rect.Right - 8 - badgeD;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                if (dato.ConDeuda)
                {
                    DibujarBadge(g, bx, by, badgeD, Color.FromArgb(217, 119, 6), "$");
                    bx -= badgeD + 4;
                }
                if (dato.ConAlergia)
                    DibujarBadge(g, bx, by, badgeD, Color.FromArgb(220, 38, 38), "!");
                g.SmoothingMode = SmoothingMode.Default;
            }

            // Servicio con mejor espaciado
            if (rect.Height > 38 && !string.IsNullOrEmpty(r.ServicioNombre))
            {
                TextRenderer.DrawText(g, r.ServicioNombre,
                    new Font("Segoe UI", 8.5F),
                    new Rectangle(cx, cy + 28, cw, 20),
                    Color.FromArgb(75, 85, 99),
                    TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter);
            }
        }

        // Badge circular con glifo centrado (deuda/alergia). Sigue el vocabulario visual
        // de la leyenda de estados (círculos pequeños).
        private static void DibujarBadge(Graphics g, int x, int y, int d, Color color, string glifo)
        {
            using var brush = new SolidBrush(color);
            g.FillEllipse(brush, x, y, d, d);
            TextRenderer.DrawText(g, glifo, new Font("Segoe UI", 8.5F, FontStyle.Bold),
                new Rectangle(x, y, d, d), Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        private void DibujarBloqueo(Graphics g, Rectangle rect, Reservation r)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var path  = RoundedRect(rect, 12);
            using var brush = new SolidBrush(Color.FromArgb(243, 244, 246));
            using var pen   = new Pen(Color.FromArgb(209, 213, 219), 1.5f);
            g.FillPath(brush, path);
            g.DrawPath(pen, path);
            g.SmoothingMode = SmoothingMode.Default;

            int cx = rect.X + 12;
            int cy = rect.Y + 10;
            int cw = rect.Width - 24;

            // Escape Unicode explícito (U+2298 = "⊘"): el glifo se genera desde el
            // codepoint, no depende del encoding con el que se guarde este archivo.
            // Antes decía "âŠ˜" — corrupción típica UTF-8 → Windows-1252 de esos bytes.
            TextRenderer.DrawText(g, "⊘  Bloqueado",
                new Font("Segoe UI", 9F, FontStyle.Bold),
                new Rectangle(cx, cy, cw, 20),
                Color.FromArgb(107, 114, 128),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

            if (rect.Height > 38 && !string.IsNullOrEmpty(r.BlockReason))
                TextRenderer.DrawText(g, r.BlockReason,
                    new Font("Segoe UI", 8.5F),
                    new Rectangle(cx, cy + 26, cw, 20),
                    Color.FromArgb(156, 163, 175),
                    TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter);
        }

        private static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, radius * 2, radius * 2, 180, 90);
            path.AddArc(r.Right - radius * 2, r.Y, radius * 2, radius * 2, 270, 90);
            path.AddArc(r.Right - radius * 2, r.Bottom - radius * 2, radius * 2, radius * 2, 0, 90);
            path.AddArc(r.X, r.Bottom - radius * 2, radius * 2, radius * 2, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static GraphicsPath RoundedRectLeft(Rectangle r, int radius)
        {
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, radius * 2, radius * 2, 180, 90);
            path.AddLine(r.Right, r.Y, r.Right, r.Bottom);
            path.AddLine(r.Right, r.Bottom, r.X + radius, r.Bottom);
            path.AddArc(r.X, r.Bottom - radius * 2, radius * 2, radius * 2, 90, 90);
            path.CloseFigure();
            return path;
        }

        // â”€â”€ Eventos del DGV â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

        private void Dgv_CellMouseEnter(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 1) return;
            var dato = dgvAgenda.Rows[e.RowIndex].Cells[e.ColumnIndex].Tag as DatoCelda;
            if (dato == null || !dato.EsPrimero) return;
            _popupTimer.Stop();
            MostrarPopup(dato, e.RowIndex, e.ColumnIndex);
        }

        private void Dgv_CellMouseLeave(object? sender, DataGridViewCellEventArgs e)
        {
            IniciarOcultarPopup();
        }

        private void Dgv_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 1) return;
            OcultarPopup();

            var dato = dgvAgenda.Rows[e.RowIndex].Cells[e.ColumnIndex].Tag as DatoCelda;
            if (dato != null)
            {
                AbrirEditar(dato.Reserva);
                return;
            }

            // Celda vacÃ­a â†’ nueva reserva con hora pre-cargada
            var prof = dgvAgenda.Columns[e.ColumnIndex].Tag as Professional;
            if (prof == null) return;

            var mins      = _horaInicio * 60 + e.RowIndex * SlotMins;
            var fechaHora = _fecha.Date.AddMinutes(mins);

            AbrirNuevaConFechaHora(prof.ProfessionalId, fechaHora);
        }

        private void Dgv_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            dgvAgenda.ClearSelection();
        }

        private void Dgv_CellMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right) return;
            if (e.RowIndex < 0 || e.ColumnIndex < 1) return;

            var dato = dgvAgenda.Rows[e.RowIndex].Cells[e.ColumnIndex].Tag as DatoCelda;
            if (dato == null || dato.Reserva.IsBlock) return;

            var menu    = new ContextMenuStrip();
            var itemWsp = new ToolStripMenuItem("ðŸ“± Enviar recordatorio WhatsApp");
            itemWsp.Click += async (_, __) =>
            {
                var recordatorio = _sp.GetRequiredService<RecordatorioService>();
                bool ok = await recordatorio.EnviarManual(dato.Reserva);
                MessageBox.Show(
                    ok ? "âœ“ Recordatorio enviado correctamente."
                       : "No se pudo enviar. VerificÃ¡ la configuraciÃ³n de WhatsApp.",
                    ok ? "Enviado" : "Error",
                    MessageBoxButtons.OK,
                    ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            };

            menu.Items.Add(itemWsp);
            menu.Show(dgvAgenda, dgvAgenda.PointToClient(Cursor.Position));
        }

        // â”€â”€ Abrir formularios â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

        private void AbrirEditar(Reservation reserva)
        {
            if (reserva.IsBlock)
            {
                AbrirEditarBloqueo(reserva);
                return;
            }

            bool abrirOtra = false;
            Reservation? reservaACobrar = null;

            using var frm = _sp.GetRequiredService<frmNuevaReserva>();
            frm.CargarParaEditar(reserva);
            var resultado = ModalHelper.ShowDimmed(this, frm);

            if (resultado == DialogResult.OK)
            {
                abrirOtra = frm.AbrirOtraReserva;
                RefrescarTodo();
            }
            else if (resultado == DialogResult.Yes)
            {
                reservaACobrar = frm.ReservaParaCobrar;
            }

            if (reservaACobrar != null)
                Inicio.Instance?.Navigation.NavigateTo<frmVentaCarrito>(f => f.CargarDesdeReserva(reservaACobrar));

            if (abrirOtra)
                AbrirNuevaConFechaHora(reserva.ProfessionalId, reserva.Date);
        }

        private void AbrirNueva()
        {
            AbrirNuevaConFechaHora(0, _fecha);
        }

        private void AbrirNuevaConFechaHora(int professionalId, DateTime fechaHora)
        {
            try
            {
                bool abrirOtra;
                do
                {
                    abrirOtra = false;
                    using var frm = _sp.GetRequiredService<frmNuevaReserva>();
                    frm.CargarParaNueva(professionalId, fechaHora);
                    var resultado = ModalHelper.ShowDimmed(this, frm);
                    if (resultado == DialogResult.OK)
                    {
                        abrirOtra = frm.AbrirOtraReserva;
                        RefrescarTodo();
                    }
                } while (abrirOtra);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al abrir cita", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AbrirBloqueo()
        {
            try
            {
                using var frm = _sp.GetRequiredService<frmNuevoBloqueo>();
                frm.CargarParaNuevo(0, _fecha);
                if (ModalHelper.ShowDimmed(this, frm) == DialogResult.OK) RefrescarTodo();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al abrir bloqueo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AbrirEditarBloqueo(Reservation bloqueo)
        {
            try
            {
                using var frm = _sp.GetRequiredService<frmNuevoBloqueo>();
                frm.CargarParaEditar(bloqueo);
                if (ModalHelper.ShowDimmed(this, frm) == DialogResult.OK) RefrescarTodo();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al editar bloqueo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // â”€â”€ Clase interna â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€

        private class DatoCelda
        {
            public Reservation Reserva    { get; }
            public bool        EsPrimero  { get; }
            public int         DurSlots   { get; }
            public bool        ConDeuda   { get; }
            public bool        ConAlergia { get; }

            public DatoCelda(Reservation r, bool esPrimero, int durSlots,
                             bool conDeuda, bool conAlergia)
            {
                Reserva    = r;
                EsPrimero  = esPrimero;
                DurSlots   = durSlots;
                ConDeuda   = conDeuda;
                ConAlergia = conAlergia;
            }
        }

        protected override Module GetCurrentModule() => Module.Agenda;
    }
}







