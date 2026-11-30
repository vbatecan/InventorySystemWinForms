namespace InventorySystem.Models {
    public class InventoryReport {
        public string Name = "";
        public string Category = "";
        public DateTime From;
        public DateTime To;
        public List<InventoryRow> Rows = new List<InventoryRow>();

        public decimal TotalIn
        {
            get { return Rows.Sum(row => row.StockIn); }
        }

        public decimal TotalOut
        {
            get { return Rows.Sum(row => row.StockOut); }
        }

        public int LowStockCount
        {
            get { return Rows.Count(row => row.IsLowStock); }
        }

        public Dictionary<string, int> GetStatusCounts()
        {
            return Rows.GroupBy(row => row.Status).ToDictionary(group => group.Key, group => group.Count());
        }
    }
}
