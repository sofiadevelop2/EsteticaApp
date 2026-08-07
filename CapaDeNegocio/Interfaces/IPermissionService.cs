using CapaEntidad.Enums;
using System.Collections.Generic;

namespace CapaDeNegocio.Services
{
    public interface IPermissionService
    {
        bool HasModuleAccess(UserRole role, Module module);
        bool HasPermission(UserRole role, Module module, PermissionLevel requiredLevel);
        PermissionLevel GetPermissionLevel(UserRole role, Module module);
        bool CanDelete(UserRole role, Module module);
        bool CanDeactivate(UserRole role, Module module);
        bool CanEditPastSales(UserRole role);
        bool CanOperateCashRegister(UserRole role);
        bool CanViewFullAgenda(UserRole role);
        bool CanViewOwnAgendaOnly(UserRole role);
        bool CanManageStock(UserRole role);
        bool CanSellWithNegativeStock(UserRole role);
        void LogAction(int userId, string action, Module module, string? details = null);
        bool RequiresAdminApproval(UserRole role, Module module, string action);
    }
}
