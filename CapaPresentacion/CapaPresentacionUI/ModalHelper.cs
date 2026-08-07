using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace CapaPresentacionUI
{
    public static class ModalHelper
    {
        /// <summary>
        /// Oculta todos los Guna2ControlBox (X) del form y sus paneles hijos.
        /// El usuario usa el botón Cancelar para cerrar — no necesita la X.
        /// </summary>
        public static void HideCloseBoxes(Control root)
        {
            if (root == null) return;
            foreach (Control c in root.Controls)
            {
                if (c is Guna2ControlBox) c.Visible = false;
                if (c.HasChildren) HideCloseBoxes(c);
            }
        }

        /// <summary>
        /// Muestra un modal con un scrim de atenuacion detras (dimming del fondo). Crea un form
        /// borderless oscuro semi-transparente que cubre la ventana del shell, lo muestra como
        /// owned (sin bloquear) y corre modal.ShowDialog() encima. Al cerrar el modal descarta el
        /// scrim. Devuelve el DialogResult del modal.
        /// </summary>
        public static DialogResult ShowDimmed(Control owner, Form modal, double opacity = 0.20)
        {
            // owner suele ser un lanzador EMBEBIDO (TopLevel=false); su Bounds esta en coords del
            // content panel, NO de pantalla. TopLevelControl sube al shell (unica ventana top-level),
            // cuyos Bounds ya vienen en coords de escritorio virtual -> scrim en el monitor correcto.
            Form host = (owner?.TopLevelControl as Form) ?? Form.ActiveForm;
            if (host == null) return modal.ShowDialog();   // sin host no hay donde anclar el scrim

            using var scrim = new Form
            {
                FormBorderStyle = FormBorderStyle.None,
                StartPosition   = FormStartPosition.Manual,
                ShowInTaskbar   = false,
                BackColor       = Color.FromArgb(15, 23, 42),   // slate-900 (oscuro), no gris plano
                Opacity         = opacity,
                Bounds          = host.Bounds,
            };

            scrim.Show(host);                       // owned + no bloquea -> queda sobre el shell
            try
            {
                return modal.ShowDialog(host);      // el modal queda encima del scrim
            }
            finally
            {
                scrim.Close();
            }
        }
    }
}
