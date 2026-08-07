using CapaDeNegocio.Services;
using CapaEntidad;
using CapaEntidad.Enums;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CapaPresentacionUI.Base
{
    /// <summary>
    /// Clase base para formularios con control de permisos
    /// Implementa la arquitectura de seguridad granular por rol
    /// </summary>
    public abstract class SecureForm : Form
    {
        protected readonly PermissionService _permissionService;
        protected User _currentUser;
        protected UserRole _userRole;

        protected SecureForm(PermissionService permissionService)
        {
            _permissionService = permissionService ?? throw new ArgumentNullException(nameof(permissionService));
            _currentUser = SesionActual.Usuario;
            _userRole = GetUserRole(_currentUser);
        }

        #region Métodos de Validación de Permisos

        /// <summary>
        /// Obtiene el rol del usuario a partir de su rol asignado
        /// </summary>
        protected UserRole GetUserRole(User user)
        {
            // Mapeo por RoleId (escalar directo en User), NO por nombre del rol.
            // Antes se comparaba user.Role.Name como string: renombrar un rol en la BD
            // (o una variación de mayúsculas) degradaba silenciosamente al usuario al rol
            // más restrictivo. Ahora el fallback solo dispara ante un RoleId nulo o fuera
            // de rango — una anomalía real, no una variación de texto (fail-closed).
            return user.RoleId switch
            {
                RolIds.AdministradorGeneral => UserRole.Administrador,  // 1
                RolIds.Recepcionista        => UserRole.Recepcionista,  // 2
                RolIds.StaffProfesional     => UserRole.Profesional,    // 3
                _ => UserRole.Profesional
            };
        }

        /// <summary>
        /// Verifica si el usuario actual tiene acceso a un módulo específico
        /// </summary>
        protected bool HasModuleAccess(Module module)
        {
            return _permissionService.HasModuleAccess(_userRole, module);
        }

        /// <summary>
        /// Verifica si el usuario actual tiene un nivel de permiso específico
        /// </summary>
        protected bool HasPermission(Module module, PermissionLevel requiredLevel)
        {
            return _permissionService.HasPermission(_userRole, module, requiredLevel);
        }

        /// <summary>
        /// Verifica si el usuario puede eliminar registros
        /// </summary>
        protected bool CanDelete(Module module)
        {
            return _permissionService.CanDelete(_userRole, module);
        }

        /// <summary>
        /// Verifica si el usuario puede desactivar registros
        /// </summary>
        protected bool CanDeactivate(Module module)
        {
            return _permissionService.CanDeactivate(_userRole, module);
        }

        /// <summary>
        /// Verifica si el usuario puede editar ventas de días anteriores
        /// </summary>
        protected bool CanEditPastSales()
        {
            return _permissionService.CanEditPastSales(_userRole);
        }

        /// <summary>
        /// Verifica si el usuario puede operar caja
        /// </summary>
        protected bool CanOperateCashRegister()
        {
            return _permissionService.CanOperateCashRegister(_userRole);
        }

        /// <summary>
        /// Verifica si el usuario puede ver la agenda completa
        /// </summary>
        protected bool CanViewFullAgenda()
        {
            return _permissionService.CanViewFullAgenda(_userRole);
        }

        /// <summary>
        /// Verifica si el usuario solo puede ver su propia agenda
        /// </summary>
        protected bool CanViewOwnAgendaOnly()
        {
            return _permissionService.CanViewOwnAgendaOnly(_userRole);
        }

        /// <summary>
        /// Verifica si el usuario puede gestionar stock
        /// </summary>
        protected bool CanManageStock()
        {
            return _permissionService.CanManageStock(_userRole);
        }

        /// <summary>
        /// Verifica si el usuario puede vender con stock negativo
        /// </summary>
        protected bool CanSellWithNegativeStock()
        {
            return _permissionService.CanSellWithNegativeStock(_userRole);
        }

        #endregion

        #region Métodos de Auditoría

        /// <summary>
        /// Registra una acción de auditoría
        /// </summary>
        protected void LogAction(string action, Module module, string? details = null)
        {
            var userId = _currentUser.UserId > 0 ? _currentUser.UserId : 0;
            _permissionService.LogAction(userId, action, module, details);
        }

        /// <summary>
        /// Verifica si una acción requiere aprobación del administrador
        /// </summary>
        protected bool RequiresAdminApproval(Module module, string action)
        {
            return _permissionService.RequiresAdminApproval(_userRole, module, action);
        }

        /// <summary>
        /// Muestra mensaje de acción no permitida
        /// </summary>
        protected void ShowAccessDeniedMessage(string action)
        {
            MessageBox.Show(
                $"No tiene permisos para {action}.\n\nRol actual: {_currentUser.Role?.Name}\nContacte al administrador si necesita acceso.",
                "Acceso Denegado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }

        /// <summary>
        /// Muestra mensaje de acción que requiere aprobación
        /// </summary>
        protected void ShowApprovalRequiredMessage(string action)
        {
            MessageBox.Show(
                $"La acción '{action}' requiere aprobación del administrador.\n\nPor favor, contacte al administrador para realizar esta operación.",
                "Aprobación Requerida",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        #endregion

        #region Métodos de Configuración de UI

        /// <summary>
        /// Configura los controles del formulario según los permisos del usuario
        /// </summary>
        protected virtual void ConfigureUIByPermissions()
        {
            // Las clases hijas deben sobreescribir este método
            // para configurar sus controles específicos
        }

        /// <summary>
        /// Habilita/deshabilita un control según el permiso
        /// </summary>
        protected void SetControlPermission(Control control, Module module, PermissionLevel requiredLevel)
        {
            if (control != null)
            {
                control.Enabled = HasPermission(module, requiredLevel);
            }
        }

        /// <summary>
        /// Muestra/oculta un control según el permiso
        /// </summary>
        protected void SetControlVisibility(Control control, Module module, PermissionLevel requiredLevel)
        {
            if (control != null)
            {
                control.Visible = HasPermission(module, requiredLevel);
            }
        }

        /// <summary>
        /// Configura un botón de eliminación según los permisos
        /// </summary>
        protected void ConfigureDeleteButton(Button button, Module module)
        {
            if (button == null) return;

            if (CanDelete(module))
            {
                button.Text = "Eliminar";
                button.BackColor = Color.FromArgb(220, 53, 69); // Rojo para eliminación permanente
            }
            else if (CanDeactivate(module))
            {
                button.Text = "Desactivar";
                button.BackColor = Color.FromArgb(255, 193, 7); // Amarillo para desactivación
            }
            else
            {
                button.Enabled = false;
                button.Text = "Sin permisos";
            }
        }

        #endregion

        #region Validaciones de Negocio

        /// <summary>
        /// Valida si una venta puede ser editada según su fecha
        /// </summary>
        protected bool CanEditSaleByDate(DateTime saleDate)
        {
            if (CanEditPastSales())
                return true;

            // Solo puede editar ventas del día actual
            return saleDate.Date == DateTime.Today;
        }

        /// <summary>
        /// Valida si un producto puede ser vendido con el stock actual
        /// </summary>
        protected bool CanSellProduct(int currentStock, bool allowNegative = false)
        {
            if (allowNegative && CanSellWithNegativeStock())
                return true;

            return currentStock > 0;
        }

        /// <summary>
        /// Valida si una operación de caja es permitida según el estado
        /// </summary>
        protected bool CanPerformCashOperation(CashRegisterStatus cashStatus)
        {
            if (!CanOperateCashRegister())
                return false;

            return cashStatus == CashRegisterStatus.Abierta;
        }

        #endregion

        #region Métodos del Formulario

        protected override void OnLoad(EventArgs e)
        {
            if (!HasModuleAccess(GetCurrentModule()))
            {
                MessageBox.Show(
                    "No tenés permisos para acceder a este módulo.",
                    "Acceso denegado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                this.BeginInvoke(new Action(() => this.Close()));
                return;
            }

            base.OnLoad(e);

            // Configurar la interfaz según los permisos
            ConfigureUIByPermissions();

            // Registrar el acceso al formulario
            LogAction("Accedió al formulario", GetCurrentModule());
        }

        /// <summary>
        /// Las clases hijas deben implementar este método para indicar a qué módulo pertenecen
        /// </summary>
        protected abstract Module GetCurrentModule();

        #endregion
    }
}
