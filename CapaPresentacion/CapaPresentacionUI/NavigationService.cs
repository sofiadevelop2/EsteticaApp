using CapaEntidad;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CapaPresentacionUI
{
    public class NavigationService : INavigationService
    {
        private readonly IServiceProvider _sp;
        private readonly Panel _contentPanel;
        private readonly Dictionary<Type, Button> _formToButton = new();
        private Button? _activeButton;
        private IServiceScope? _currentScope;

        private class NavEntry
        {
            public string Label      { get; }
            public Type?  DirectForm { get; }
            public (string Sub, Type Form, Action<Form>? Setup)[] Subs { get; }
            public bool HasSubs => Subs.Length > 0;

            public NavEntry(string label, Type directForm)
            {
                Label = label; DirectForm = directForm;
                Subs  = Array.Empty<(string, Type, Action<Form>?)>();
            }
            public NavEntry(string label, params (string Sub, Type Form, Action<Form>? Setup)[] subs)
            {
                Label = label; DirectForm = null; Subs = subs;
            }
        }

        private static readonly NavEntry[] NavItems =
        {
            new("Agenda",    typeof(frmAgenda)),
            new("Clientes",  typeof(frmClientes)),
            new("Servicios",       typeof(frmServicios)),
            new("Productos",
                ("Inventario",   typeof(frmProductos),  null),
                ("Mov. de Stock", typeof(frmMovimientos), null)),
            new("Ventas",
                ("Nueva Venta",  typeof(frmVentaCarrito),    null),
                ("Historial",    typeof(frmVentasFacturadas), null)),
            new("Caja",
                ("Caja",         typeof(frmCaja),            null),
                ("Historial",    typeof(frmHistorialCaja),   null)),
            new("Configuración",
                ("Usuarios",     typeof(frmUsuarios),        null),
                ("Profesionales", typeof(frmProfesionales),  null),
                ("Sistema",      typeof(frmConfiguracion),   null)),
            new("Seguridad",
                ("Auditoría",    typeof(frmAuditoria),       null)),
            new("Reportes",  typeof(frmReportes)),
        };

        public NavigationService(IServiceProvider sp, Panel contentPanel)
        {
            _sp           = sp;
            _contentPanel = contentPanel;
        }

        public void RegisterMainMenu(Panel menuPanel, User loggedUser)
        {
            int x = 20;
            int roleId = loggedUser?.RoleId ?? RolIds.StaffProfesional;

            foreach (var entry in NavItems)
            {
                if (!EsVisibleParaRol(entry.Label, roleId)) continue;

                string label = entry.HasSubs ? entry.Label + " ▾" : entry.Label;
                int w = Math.Max(80, TextRenderer.MeasureText(
                    label, new Font("Segoe UI", 9F)).Width + 24);

                var btn = new Button
                {
                    Text      = label,
                    FlatStyle = FlatStyle.Flat,
                    Font      = new Font("Segoe UI", 9F),
                    ForeColor = UiTheme.TextSecondary,
                    BackColor = Color.Transparent,
                    Cursor    = Cursors.Hand,
                    Size      = new Size(w, 58),
                    Location  = new Point(x, 0),
                };
                btn.FlatAppearance.BorderSize           = 0;
                btn.FlatAppearance.MouseOverBackColor   = Color.FromArgb(245, 245, 248);

                if (entry.HasSubs)
                {
                    foreach (var (_, ft, _) in entry.Subs)
                        _formToButton[ft] = btn;

                    var capturedEntry = entry;
                    btn.Click += (s, e) => MostrarDropdown(btn, capturedEntry, roleId);
                }
                else
                {
                    _formToButton[entry.DirectForm!] = btn;
                    var capturedType = entry.DirectForm!;
                    btn.Click += (s, e) => NavigateTo(capturedType, btn);
                }

                menuPanel.Controls.Add(btn);
                x += w;
            }
        }

        private void MostrarDropdown(Button parentBtn, NavEntry entry, int roleId)
        {
            var strip = new ContextMenuStrip
            {
                BackColor       = Color.White,
                Font            = new Font("Segoe UI", 9.5F),
                ShowImageMargin = false,
                Padding         = new Padding(0, 4, 0, 4),
            };
            strip.Renderer = new ToolStripProfessionalRenderer(new NavDropdownColors());

            foreach (var (sub, formType, setup) in entry.Subs)
            {
                if (!EsSubVisibleParaRol(entry.Label, sub, roleId)) continue;

                var capturedType  = formType;
                var capturedSetup = setup;
                var item = new ToolStripMenuItem(sub)
                {
                    BackColor = Color.White,
                    ForeColor = UiTheme.TextSecondary,
                    Font      = new Font("Segoe UI", 9.5F),
                    Padding   = new Padding(16, 6, 24, 6),
                };
                item.Click += (s, e) => NavigateTo(capturedType, parentBtn, capturedSetup);
                strip.Items.Add(item);
            }

            strip.Show(parentBtn, new Point(0, parentBtn.Height));
        }

        public void NavigateTo<TForm>() where TForm : Form
        {
            _formToButton.TryGetValue(typeof(TForm), out var btn);
            NavigateTo(typeof(TForm), btn);
        }

        public void NavigateTo<TForm>(Action<TForm> setup) where TForm : Form
        {
            _formToButton.TryGetValue(typeof(TForm), out var btn);
            NavigateTo(typeof(TForm), btn, form => setup((TForm)form));
        }

        private void NavigateTo(Type formType, Button? sourceButton, Action<Form>? setup = null)
        {
            // Disponer el scope anterior si existe, liberando recursos y DbContext viejo
            _currentScope?.Dispose();
            
            // Crear un nuevo scope para el nuevo formulario
            _currentScope = _sp.CreateScope();
            
            var form = (Form)_currentScope.ServiceProvider.GetRequiredService(formType);
            setup?.Invoke(form);
            MostrarForm(form, sourceButton);
        }

        private void MostrarForm(Form form, Button? sourceButton)
        {
            foreach (Control c in _contentPanel.Controls)
            {
                c.Hide();
                c.Dispose(); // Importante para limpiar el formulario anterior de memoria
            }
            _contentPanel.Controls.Clear();

            form.TopLevel        = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock            = DockStyle.Fill;
            _contentPanel.Controls.Add(form);
            form.Show();

            if (_activeButton != null)
            {
                _activeButton.ForeColor = UiTheme.TextSecondary;
                _activeButton.Font      = new Font("Segoe UI", 9F);
            }
            if (sourceButton != null)
            {
                sourceButton.ForeColor = UiTheme.TextPrimary;
                sourceButton.Font      = new Font(UiTheme.FontFamily, 9F);
            }
            _activeButton = sourceButton;
        }

        private static bool EsSubVisibleParaRol(string parentLabel, string subLabel, int roleId)
        {
            if (roleId == RolIds.AdministradorGeneral) return true;
            bool esRecepcion = roleId == RolIds.Recepcionista;
            // Profesional no ve Historial de Ventas (vería ventas de todo el negocio)
            if (parentLabel == "Ventas" && subLabel == "Historial") return esRecepcion;
            return true;
        }

        private static bool EsVisibleParaRol(string label, int roleId)
        {
            if (roleId == RolIds.AdministradorGeneral) return true;
            bool esRecepcion = roleId == RolIds.Recepcionista;
            return label switch
            {
                "Agenda"        => true,
                "Clientes"      => esRecepcion,
                "Servicios"     => true,
                "Productos"     => true,
                "Ventas"        => true,
                "Caja"          => esRecepcion,
                "Configuración" => false,
                "Seguridad"     => false,
                "Reportes"      => esRecepcion,
                _               => true
            };
        }

        private sealed class NavDropdownColors : ProfessionalColorTable
        {
            public override Color MenuBorder                          => Color.FromArgb(228, 225, 218);
            public override Color MenuItemBorder                      => Color.Transparent;
            public override Color MenuItemSelected                    => Color.FromArgb(232, 237, 248);
            public override Color MenuItemSelectedGradientBegin       => Color.FromArgb(232, 237, 248);
            public override Color MenuItemSelectedGradientEnd         => Color.FromArgb(232, 237, 248);
            public override Color ToolStripDropDownBackground         => Color.White;
            public override Color ImageMarginGradientBegin            => Color.White;
            public override Color ImageMarginGradientMiddle           => Color.White;
            public override Color ImageMarginGradientEnd              => Color.White;
            public override Color MenuItemPressedGradientBegin        => Color.FromArgb(220, 226, 240);
            public override Color MenuItemPressedGradientEnd          => Color.FromArgb(220, 226, 240);
        }
    }
}
