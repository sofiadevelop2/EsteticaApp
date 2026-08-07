using System;
using System.Windows.Forms;

namespace CapaPresentacionUI
{
    public partial class FormBaseConFecha : Form
    {
        protected Guna.UI2.WinForms.Guna2DateTimePicker? dtpFechaPrincipal;
        protected Guna.UI2.WinForms.Guna2Button? btnHoy;

        public FormBaseConFecha()
        {
            InitializeComponent();
        }

        protected virtual void InitializeComponent()
        {
            // Este método será override en las clases hijas
        }

        protected void ConfigurarControlFecha(Guna.UI2.WinForms.Guna2DateTimePicker dtp, Guna.UI2.WinForms.Guna2Button btn)
        {
            dtpFechaPrincipal = dtp;
            btnHoy = btn;

            // Configurar fecha por defecto
            if (dtpFechaPrincipal != null)
            {
                dtpFechaPrincipal.Value = DateTime.Today;
            }

            // Configurar evento del botón Hoy
            if (btnHoy != null)
            {
                btnHoy.Click -= BtnHoy_Click;
                btnHoy.Click += BtnHoy_Click;
            }
        }

        protected virtual void BtnHoy_Click(object? sender, EventArgs e)
        {
            if (dtpFechaPrincipal != null)
            {
                dtpFechaPrincipal.Value = DateTime.Today;
                OnFechaCambiada();
            }
        }

        protected virtual void OnFechaCambiada()
        {
            // Método virtual para que las clases hijas puedan override
            // y ejecutar su lógica específica cuando cambia la fecha
        }

        protected virtual void DtpFecha_ValueChanged(object? sender, EventArgs e)
        {
            OnFechaCambiada();
        }
    }
}
