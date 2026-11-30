namespace InventorySystem.Models {
    public class InventoryReport {
        public string Name = "";
        public string Category = "";
        public DateTime From;
        public DateTime To;
        public List<InventoryRow> Rows = new List<InventoryRow>();

        public decimal TotalIn
        {
            get {
                decimal total = 0;
                for (int i = 0; i < Rows.Count; i++) {
                    total = total + Rows[i].StockIn;
                }
                return total;
            }
        }

        public decimal TotalOut
        {
            get {
                decimal total = 0;
                for (int i = 0; i < Rows.Count; i++) {
                    total = total + Rows[i].StockOut;
                }
                return total;
            }
        }

        public int LowStockCount
        {
            get {
                int count = 0;
                for (int i = 0; i < Rows.Count; i++) {
                    if (Rows[i].IsLowStock) {
                        count++;
                    }
                }
                return count;
            }
        }

        public Dictionary<string, int> GetStatusCounts()
        {
            Dictionary<string, int> counts = new Dictionary<string, int>();
            for (int i = 0; i < Rows.Count; i++) {
                string status = Rows[i].Status;
                if (counts.ContainsKey(status)) {
                    counts[status]++;
                }
                else {
                    counts.Add(status, 1);
                }
            }
            return counts;
        }
    }
}
