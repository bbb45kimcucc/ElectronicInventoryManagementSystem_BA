namespace ElectronicInventoryManagementSystem.Helpers
{
    public static class RolePermissions
    {
        public static readonly Dictionary<string, List<string>> RolePermissionMap
            = new()
            {
            {
                RoleConstants.Admin,
                new()
                {
                    Permissions.ManageUsers,
                    Permissions.ManageProducts,
                    Permissions.ManageOrders,
                    Permissions.ManageInventory,
                    Permissions.ManagePayroll,
                    Permissions.ManageReports
                }
            },

            {
                RoleConstants.Sales,
                new()
                {
                    Permissions.ManageOrders,
                    Permissions.ManageProducts
                }
            },

            {
                RoleConstants.Warehouse,
                new()
                {
                    Permissions.ManageInventory,
                    Permissions.ManageProducts
                }
            },

            {
                RoleConstants.HR,
                new()
                {
                    Permissions.ManageUsers,
                    Permissions.ManagePayroll
                }
            }
            };
    }
}