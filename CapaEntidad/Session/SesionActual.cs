using System;

namespace CapaEntidad
{
    public static class SesionActual
    {
        private static User? _usuario;

        public static void Iniciar(User usuario)
        {
            _usuario = usuario ?? throw new ArgumentNullException(nameof(usuario));
        }

        public static void Cerrar()
        {
            _usuario = null;
        }

        public static User Usuario
        {
            get
            {
                if (_usuario == null)
                    throw new InvalidOperationException("No hay sesión activa.");
                return _usuario;
            }
        }

        public static bool HaySesion => _usuario != null;
    }
}
