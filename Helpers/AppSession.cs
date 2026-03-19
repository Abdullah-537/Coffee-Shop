using CoffeeShop.Models;

namespace CoffeeShop.Helpers
{
    public static class AppSession
    {
        public static Employee? CurrentUser { get; set; }
        public static bool IsLoggedIn => CurrentUser != null;

        // Role helpers
        public static string Role => CurrentUser?.Role ?? "";
        public static bool IsManager  => Role == "Manager";
        public static bool IsBarista  => Role == "Barista";
        public static bool IsCashier  => Role == "Cashier";
        public static bool IsWaiter   => Role == "Waiter";
        public static bool IsKitchen  => Role == "Kitchen";

        // Permission groups
        public static bool CanManageMenu       => IsManager;
        public static bool CanManageEmployees  => IsManager;
        public static bool CanViewReports      => IsManager;
        public static bool CanManageInventory  => IsManager || IsBarista;
        public static bool CanManageCustomers  => IsManager || IsCashier;
        public static bool CanPlaceOrders      => IsManager || IsBarista || IsCashier || IsWaiter;
        public static bool CanManageTables     => IsManager || IsWaiter;
        public static bool CanMarkPaid         => IsManager || IsCashier;

        public static void Logout() => CurrentUser = null;
    }
}
