using Microsoft.AspNetCore.Http;

namespace ElectronicInventoryManagementSystem.Helpers
{
    public static class AuthHelper
    {
        public static bool IsAdmin(HttpContext context)
        {
            var role = context.Session.GetString("UserRole");

            return role == RoleConstants.Admin;
        }

        public static bool HasPermission(
            HttpContext context,
            string permission)
        {
            var role = context.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(role))
                return false;

            if (!RolePermissions.RolePermissionMap.ContainsKey(role))
                return false;

            return RolePermissions
                    .RolePermissionMap[role]
                    .Contains(permission);
        }
    }
}