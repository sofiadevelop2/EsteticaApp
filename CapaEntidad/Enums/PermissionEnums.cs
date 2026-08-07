using System.ComponentModel;

namespace CapaEntidad.Enums
{
    /// <summary>
    /// Niveles de permisos CRUD por módulo
    /// </summary>
    public enum PermissionLevel
    {
        [Description("Ningún acceso")]
        None = 0,
        
        [Description("Solo lectura")]
        Read = 1,
        
        [Description("Leer y crear")]
        Create = 2,
        
        [Description("Leer, crear y editar")]
        Update = 3,
        
        [Description("Control total (CRUD completo)")]
        Full = 4
    }

    /// <summary>
    /// Módulos del sistema para permisos
    /// </summary>
    public enum Module
    {
        Agenda = 1,
        Clientes = 2,
        Servicios = 3,
        Inventario = 4,
        Ventas = 5,
        Finanzas = 6,
        Reportes = 7,
        GestionUsuarios = 8,
        GestionProfesionales = 9,
        Auditoria = 10
    }

    /// <summary>
    /// Roles del sistema con sus permisos específicos
    /// </summary>
    public enum UserRole
    {
        [Description("Administrador General")]
        Administrador = 1,
        
        [Description("Recepcionista")]
        Recepcionista = 2,
        
        [Description("Profesional/Staff")]
        Profesional = 3
    }

    /// <summary>
    /// Tipos de eliminación para control de seguridad
    /// </summary>
    public enum DeletionType
    {
        [Description("Desactivar (baja lógica)")]
        Deactivate = 1,
        
        [Description("Eliminar permanentemente (baja física)")]
        Delete = 2
    }
}
