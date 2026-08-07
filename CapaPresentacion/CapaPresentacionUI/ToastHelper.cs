using System;
using System.Drawing;
using System.Windows.Forms;

namespace CapaPresentacionUI
{
    public static class ToastHelper
    {
        public static void ShowSuccess(Control host, string message = "Guardado correctamente")
        {
            if (host == null || host.IsDisposed) return;

            var lbl = new Label
            {
                Text = message,
                Font = new Font(UiTheme.FontFamily, 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(6, 95, 70),
                BackColor = Color.FromArgb(209, 250, 229),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(260, 40),
                BorderStyle = BorderStyle.None,
                Padding = new Padding(16, 8, 16, 8)
            };

            lbl.Location = new Point((host.ClientSize.Width - lbl.Width) / 2, 20);
            lbl.Anchor = AnchorStyles.Top;

            host.Controls.Add(lbl);
            lbl.BringToFront();

            var timer = new System.Windows.Forms.Timer { Interval = 1000 };
            timer.Tick += (s, e) =>
            {
                timer.Stop();
                timer.Dispose();
                if (!lbl.IsDisposed)
                {
                    host.Controls.Remove(lbl);
                    lbl.Dispose();
                }
            };
            timer.Start();
        }
    }
}
