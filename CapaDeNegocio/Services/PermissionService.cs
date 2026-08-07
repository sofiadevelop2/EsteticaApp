using CapaEntidad;
using CapaEntidad.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CapaDeNegocio.Services
{
    /// <summary>
    /// Servicio de gestión de permisos basado en roles
    /// Implementa la matriz de permisos definida en la arquitectura de seguridad
    /// </summary>
    public class PermissionService
    {
        private Dictionary<UserRole, Dictionary<Module, PermissionLevel>> _permissionMatrix;
        private Dictionary<UserRole, List<Module>> _visibleModules;

        public PermissionService()
        {
            InitializePermissionMatrix();
            InitializeVisibleModules();
        }

        #region Inicialización de Permisos

        private void InitializePermissionMatrix()
        {
            _permissionMatrix = new Dictionary<UserRole, Dictionary<Module, PermissionLevel>>();

            // ADMINISTRADOR GENERAL - Control total
            _permissionMatrix[UserRole.Administrador] = new Dictionary<Module, PermissionLevel>
            {
                { Module.Agenda, PermissionLevel.Full },
                { Module.Clientes, PermissionLevel.Full },
                { Module.Servicios, PermissionLevel.Full },
                { Module.Inventario, PermissionLevel.Full },
                { Module.Ventas, PermissionLevel.Full },
                { Module.Finanzas, PermissionLevel.Full },
                { Module.Reportes, PermissionLevel.Full },
                { Module.GestionUsuarios, PermissionLevel.Full },
                { Module.GestionProfesionales, PermissionLevel.Full },
                { Module.Auditoria, PermissionLevel.Read } // Solo lectura - inalterable
            };

            // RECEPCIONISTA - Operativo
            _permissionMatrix[UserRole.Recepcionista] = new Dictionary<Module, PermissionLevel>
            {
                { Module.Agenda, PermissionLevel.Update }, // Puede ver y reprogramar
                { Module.Clientes, PermissionLevel.Update }, // Puede crear/editar, pero no desactivar/eliminar (controlado en UI)
                { Module.Servicios, PermissionLevel.Read }, // Solo puede ver la lista de precios
                { Module.Inventario, PermissionLevel.Read }, // Solo puede ver el stock, no alterarlo manualmente
                { Module.Ventas, PermissionLevel.Update }, // Solo día actual
                { Module.Finanzas, PermissionLevel.Create }, // Solo cobros
                { Module.Reportes, PermissionLevel.Read },
                { Module.GestionUsuarios, PermissionLevel.None },
                { Module.GestionProfesionales, PermissionLevel.None },
                { Module.Auditoria, PermissionLevel.None }
            };

            // PROFESIONAL - Ejecución
            _permissionMatrix[UserRole.Profesional] = new Dictionary<Module, PermissionLevel>
            {
                { Module.Agenda, PermissionLevel.Read }, // Solo ver su agenda
                { Module.Clientes, PermissionLevel.None },
                { Module.Servicios, PermissionLevel.Read }, // Solo ver
                { Module.Inventario, PermissionLevel.Create }, // Para registrar consumo interno de insumos
                { Module.Ventas, PermissionLevel.Create }, // Para registrar consumo interno (que es una venta a costo cero)
                { Module.Finanzas, PermissionLevel.None },
                { Module.Reportes, PermissionLevel.None },
                { Module.GestionUsuarios, PermissionLevel.None },
                { Module.GestionProfesionales, PermissionLevel.None },
                { Module.Auditoria, PermissionLevel.None }
            };
        }

        private void InitializeVisibleModules()
        {
            _visibleModules = new Dictionary<UserRole, List<Module>>();

            // Administrador: ve todo
            _visibleModules[UserRole.Administrador] = Enum.GetValues<Module>().ToList();

            // Recepcionista: ve menos módulos
            _visibleModules[UserRole.Recepcionista] = new List<Module>
            {
                Module.Agenda,
                Module.Clientes,
                Module.Servicios,
                Module.Inventario,
                Module.Ventas,
                Module.Finanzas,
                Module.Reportes
            };

            // Profesional: ve lo mínimo
            _visibleModules[UserRole.Profesional] = new List<Module>
            {
                Module.Agenda,
                Module.Servicios, // Para consultar
                Module.Inventario, // Para consultar stock de insumos
                Module.Ventas // Para registrar consumo interno
            };
        }

        #endregion

        #region Validación de Permisos

        /// <summary>
        /// Verifica si un rol tiene acceso a un módulo
        /// </summary>
        public bool HasModuleAccess(UserRole role, Module module)
        {
            return _visibleModules.ContainsKey(role) && _visibleModules[role].Contains(module);
        }

        /// <summary>
        /// Verifica si un rol tiene un nivel de permiso específico para un módulo
        /// </summary>
        public bool HasPermission(UserRole role, Module module, PermissionLevel requiredLevel)
        {
            if (!_permissionMatrix.ContainsKey(role) || !_permissionMatrix[role].ContainsKey(module))
                return false;

            var userLevel = _permissionMatrix[role][module];
            return userLevel >= requiredLevel;
        }

        /// <summary>
        /// Obtiene el nivel de permiso de un usuario para un módulo específico
        /// </summary>
        public PermissionLevel GetPermissionLevel(UserRole role, Module module)
        {
            if (!_permissionMatrix.ContainsKey(role) || !_permissionMatrix[role].ContainsKey(module))
                return PermissionLevel.None;

            return _permissionMatrix[role][module];
        }

        /// <summary>
        /// Verifica si un usuario puede eliminar registros de un módulo
        /// </summary>
        public bool CanDelete(UserRole role, Module module)
        {
            // Solo el administrador puede eliminar permanentemente
            if (role != UserRole.Administrador)
                return false;

            // El administrador no puede eliminar auditoría
            if (module == Module.Auditoria)
                return false;

            return HasPermission(role, module, PermissionLevel.Full);
        }

        /// <summary>
        /// Verifica si un usuario puede desactivar registros de un módulo
        /// </summary>
        public bool CanDeactivate(UserRole role, Module module)
        {
            return HasPermission(role, module, PermissionLevel.Update);
        }

        /// <summary>
        /// Verifica si un usuario puede editar ventas de días anteriores
        /// </summary>
        public bool CanEditPastSales(UserRole role)
        {
            // Solo el administrador puede editar ventas de días anteriores
            return role == UserRole.Administrador;
        }

        /// <summary>
        /// Verifica si un usuario puede realizar operaciones de caja
        /// </summary>
        public bool CanOperateCashRegister(UserRole role)
        {
            return HasPermission(role, Module.Finanzas, PermissionLevel.Create);
        }

        /// <summary>
        /// Verifica si un usuario puede ver la agenda completa
        /// </summary>
        public bool CanViewFullAgenda(UserRole role)
        {
            return role == UserRole.Administrador || role == UserRole.Recepcionista;
        }

        /// <summary>
        /// Verifica si un usuario puede ver solo su propia agenda
        /// </summary>
        public bool CanViewOwnAgendaOnly(UserRole role)
        {
            return role == UserRole.Profesional;
        }

        /// <summary>
        /// Verifica si un usuario puede gestionar stock
        /// </summary>
        public bool CanManageStock(UserRole role)
        {
            return HasPermission(role, Module.Inventario, PermissionLevel.Update);
        }

        /// <summary>
        /// Verifica si un usuario puede realizar ventas con stock negativo
        /// </summary>
        public bool CanSellWithNegativeStock(UserRole role)
        {
            // Solo el administrador puede autorizar ventas con stock negativo
            return role == UserRole.Administrador;
        }

        #endregion

        #region Métodos de Auditoría

        /// <summary>
        /// Registra una acción de auditoría
        /// </summary>
        public void LogAction(int userId, string action, Module module, string? details = null)
        {
            // Aquí se implementaría el logging de auditoría
            // Por ahora, solo mostramos en consola para debug
            Console.WriteLine($"[AUDITORÍA] Usuario {userId} - {action} en {module}: {details}");
        }

        /// <summary>
        /// Verifica si una acción requiere aprobación del administrador
        /// </summary>
        public bool RequiresAdminApproval(UserRole role, Module module, string action)
        {
            // El recepcionista necesita aprobación para editar ventas de días anteriores
            if (role == UserRole.Recepcionista && module == Module.Ventas && action.Contains("editar") && action.Contains("anterior"))
                return true;

            // El profesional necesita aprobación para cualquier operación fuera de lo normal
            if (role == UserRole.Profesional && (module == Module.Ventas || module == Module.Inventario))
                return true;

            return false;
        }

        #endregion
    }
}
