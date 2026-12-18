using System;
namespace InventoryManagementSystem
{
    public class Product
    {
        public string ProductCode, ProductName, Category, Status;
        public int Quantity;
        public decimal PurchasePrice, SalePrice;
        public DateTime AddedDate;
        public DateTime? ExpiryDate;
    }

    // Two AI-assisted additions: low stock and expiration alerts.
    public static class InventoryAlerts
    {
        public const int LowStockLimit = 5;
        public const int ExpiryWarningDays = 30;
        public static bool IsLowStock(int quantity) { return quantity <= LowStockLimit; }
        public static bool IsExpiring(DateTime? expiry, DateTime today)
        { return expiry.HasValue && expiry.Value.Date <= today.Date.AddDays(ExpiryWarningDays); }
        public static string ExpiryLabel(DateTime expiry, DateTime today)
        {
            if (expiry.Date < today.Date) return "Expired";
            if (expiry.Date == today.Date) return "Expires today";
            if (IsExpiring(expiry, today)) return "Expires soon";
            return "Valid";
        }
    }
}
