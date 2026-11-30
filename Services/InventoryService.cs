using System.Data;
using InventorySystem.Models;
using InventorySystem.Shared;
using MySql.Data.MySqlClient;

namespace InventorySystem.Services {
    public class InventoryService {
        public List<InventoryRow> GetCurrentInventory()
        {
            return GetInventory(new DateTime(1000, 1, 1), null, 0, false);
        }

        public List<InventoryRow> GetInventory(DateTime start, DateTime? end, int categoryId, bool movementsOnly)
        {
            using MySqlConnection conn = Connection.GetConnection();
            using MySqlCommand cmd = new MySqlCommand("""
                SELECT p.Sku, p.ProductName, p.CategoryId, c.CategoryName, p.ReorderLevel,
                    COALESCE(SUM(CASE WHEN m.CreatedAt < @start AND m.MovementType IN ('In', 'AdjustIn') THEN m.Quantity
                                  WHEN m.CreatedAt < @start THEN -m.Quantity ELSE 0 END), 0) AS OpeningStock,
                    COALESCE(SUM(CASE WHEN m.CreatedAt >= @start AND m.MovementType IN ('In', 'AdjustIn') THEN m.Quantity ELSE 0 END), 0) AS StockIn,
                    COALESCE(SUM(CASE WHEN m.CreatedAt >= @start AND m.MovementType IN ('Out', 'AdjustOut') THEN m.Quantity ELSE 0 END), 0) AS StockOut,
                    SUM(CASE WHEN m.CreatedAt >= @start THEN 1 ELSE 0 END) AS MovementCount,
                    MAX(m.CreatedAt) AS LastMovement
                FROM Products p
                JOIN Categories c ON c.CategoryId = p.CategoryId
                LEFT JOIN StockMovements m ON m.ProductId = p.ProductId AND (@end IS NULL OR m.CreatedAt < @end)
                WHERE (@categoryId = 0 OR p.CategoryId = @categoryId) AND (@end IS NULL OR p.CreatedAt < @end)
                GROUP BY p.ProductId, p.Sku, p.ProductName, p.CategoryId, c.CategoryName, p.ReorderLevel
                HAVING @movementsOnly = 0 OR MovementCount > 0
                ORDER BY p.ProductName, p.ProductId
                """, conn);
            cmd.Parameters.AddWithValue("@start", start);
            cmd.Parameters.Add("@end", MySqlDbType.DateTime).Value = end ?? (object) DBNull.Value;
            cmd.Parameters.AddWithValue("@categoryId", categoryId);
            cmd.Parameters.AddWithValue("@movementsOnly", movementsOnly);

            List<InventoryRow> rows = new List<InventoryRow>();
            using MySqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read()) {
                InventoryRow row = new InventoryRow();
                row.Sku = reader.GetString("Sku");
                row.ProductName = reader.GetString("ProductName");
                row.Category = reader.GetString("CategoryName");
                row.CategoryId = reader.GetInt32("CategoryId");
                row.ReorderLevel = reader.GetDecimal("ReorderLevel");
                row.OpeningStock = reader.GetDecimal("OpeningStock");
                row.StockIn = reader.GetDecimal("StockIn");
                row.StockOut = reader.GetDecimal("StockOut");
                row.MovementCount = reader.GetInt32("MovementCount");
                row.LastMovement = reader["LastMovement"] as DateTime?;
                rows.Add(row);
            }
            return rows;
        }

        public DataTable GetActivity(int limit = 0)
        {
            using MySqlConnection conn = Connection.GetConnection();
            string sql = """
                SELECT m.CreatedAt AS 'Date and Time', m.MovementType AS 'Action',
                    p.ProductName AS 'Product', m.Quantity AS 'Quantity',
                    COALESCE(u.FullName, '') AS 'Performed By'
                FROM StockMovements m
                JOIN Products p ON p.ProductId = m.ProductId
                LEFT JOIN Users u ON u.UserId = m.CreatedBy
                ORDER BY m.CreatedAt DESC, m.MovementId DESC
                """;
            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            if (limit > 0) {
                cmd.CommandText += " LIMIT @limit";
                cmd.Parameters.AddWithValue("@limit", limit);
            }
            using MySqlDataReader reader = cmd.ExecuteReader();
            DataTable table = new DataTable();
            table.Load(reader);
            return table;
        }

        public DataTable GetDailyMovements(DateTime start, DateTime end)
        {
            using MySqlConnection conn = Connection.GetConnection();
            using MySqlCommand cmd = new MySqlCommand("""
                SELECT DATE(CreatedAt) AS MovementDate,
                    SUM(CASE WHEN MovementType IN ('In', 'AdjustIn') THEN Quantity ELSE 0 END) AS StockIn,
                    SUM(CASE WHEN MovementType IN ('Out', 'AdjustOut') THEN Quantity ELSE 0 END) AS StockOut
                FROM StockMovements
                WHERE CreatedAt >= @start AND CreatedAt < @end
                GROUP BY DATE(CreatedAt)
                ORDER BY MovementDate
                """, conn);
            cmd.Parameters.AddWithValue("@start", start);
            cmd.Parameters.AddWithValue("@end", end);
            using MySqlDataReader reader = cmd.ExecuteReader();
            DataTable table = new DataTable();
            table.Load(reader);
            return table;
        }
    }
}
