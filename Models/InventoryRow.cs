namespace InventorySystem.Models {
    public class InventoryRow {
        public const int LowStockLevel = 20;
        public string Sku = "";
        public string ProductName = "";
        public string Category = "";
        public int CategoryId;
        public decimal ReorderLevel;
        public decimal OpeningStock;
        public decimal StockIn;
        public decimal StockOut;
        public int MovementCount;
        public DateTime? LastMovement;

        public decimal CurrentStock
        {
            get { return OpeningStock + StockIn - StockOut; }
        }

        public bool IsLowStock
        {
            get { return CurrentStock < LowStockLevel; }
        }

        public string Status
        {
            get {
                if (CurrentStock <= 0) {
                    return "Out of Stock";
                }
                if (IsLowStock) {
                    return "Low Stock";
                }
                return "In Stock";
            }
        }
    }
}
