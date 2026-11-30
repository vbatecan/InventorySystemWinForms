using System.Data;
using InventorySystem.Exceptions;
using InventorySystem.Models;
using InventorySystem.Models.Enums;
using InventorySystem.Shared;
using MySql.Data.MySqlClient;

namespace InventorySystem.Services {
    public class StockMovementService {
        
        public void StockIn(long productId, decimal quantity, string? storageLocation = null, string? referenceNo = null, string? remarks = null, int? createdBy = null)
        {
            RecordMovement(MovementType.In, productId, quantity, storageLocation, referenceNo, remarks, createdBy);
        }
        
        public void StockOut(long productId, decimal quantity, string? storageLocation = null, string? referenceNo = null, string? remarks = null, int? createdBy = null)
        {
            RecordMovement(MovementType.Out, productId, quantity, storageLocation, referenceNo, remarks, createdBy);
        }

        public int CountByCreatedAtRange(DateTime start, DateTime end)
        {
            using (MySqlConnection conn = Connection.GetConnection()) {
                MySqlCommand cmd = new("SELECT COUNT(*) FROM StockMovements WHERE CreatedAt >= @startDate AND CreatedAt < @endDate", conn);
                cmd.Parameters.AddWithValue("@startDate", start);
                cmd.Parameters.AddWithValue("@endDate", end);

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public List<StockMovement> All(int page = 0, int size = 25)
        {
            List<StockMovement> movements = new();
            using (MySqlConnection conn = Connection.GetConnection()) {
                MySqlCommand cmd = new("SELECT * FROM StockMovements LIMIT @page, @size", conn);
                cmd.Parameters.AddWithValue("@page", page);
                cmd.Parameters.AddWithValue("@size", size);
                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read()) {
                    movements.Add(StockMovement.FromReader(reader));
                }
            }

            return movements;
        }

        public decimal GetStockLevel(long productId)
        {
            using MySqlConnection conn = Connection.GetConnection();
            return GetStockLevel(conn, productId);
        }

        public List<StockMovement> GetIncomingMovements()
        {
            using MySqlConnection conn = Connection.GetConnection();
            using MySqlCommand cmd = new MySqlCommand(@"
                SELECT * FROM StockMovements
                WHERE MovementType IN ('In', 'AdjustIn')
                ORDER BY CreatedAt DESC, MovementId DESC", conn);
            using MySqlDataReader reader = cmd.ExecuteReader();
            List<StockMovement> movements = new();
            while (reader.Read()) {
                movements.Add(StockMovement.FromReader(reader));
            }

            return movements;
        }

        public List<StockMovement> GetOutgoingMovements()
        {
            using MySqlConnection conn = Connection.GetConnection();
            using MySqlCommand cmd = new MySqlCommand(@"
                SELECT * FROM StockMovements
                WHERE MovementType IN ('Out', 'AdjustOut')
                ORDER BY CreatedAt DESC, MovementId DESC", conn);
            using MySqlDataReader reader = cmd.ExecuteReader();
            List<StockMovement> movements = new();
            while (reader.Read()) {
                movements.Add(StockMovement.FromReader(reader));
            }

            return movements;
        }

        private static decimal GetStockLevel(MySqlConnection conn, long productId, MySqlTransaction? transaction = null)
        {
            using MySqlCommand cmd = new MySqlCommand(@"
                    SELECT
                        COALESCE(SUM(CASE WHEN MovementType IN ('In', 'AdjustIn') THEN Quantity ELSE 0 END), 0)
                        - COALESCE(SUM(CASE WHEN MovementType IN ('Out', 'AdjustOut') THEN Quantity ELSE 0 END), 0)
                    FROM StockMovements
                    WHERE ProductId = @productId", conn, transaction);
            cmd.Parameters.AddWithValue("@productId", productId);

            return Convert.ToDecimal(cmd.ExecuteScalar());
        }

        private void RecordMovement(MovementType movementType, long productId, decimal quantity, string? storageLocation, string? referenceNo, string? remarks, int? createdBy)
        {
            if (quantity <= 0) {
                throw new OperationFailedException("Quantity must be greater than zero");
            }

            bool isOutgoing = movementType is MovementType.Out or MovementType.AdjustOut;
            if (isOutgoing && decimal.Round(quantity, 3) != quantity) {
                throw new OperationFailedException("Quantity can have at most three decimal places.");
            }

            using (MySqlConnection conn = Connection.GetConnection()) {
                using MySqlTransaction? transaction = isOutgoing ? conn.BeginTransaction(IsolationLevel.ReadCommitted) : null;
                try {
                    if (transaction != null) {
                        // Serialize deductions for this product until the movement commits.
                        using MySqlCommand lockProduct = new MySqlCommand(
                            "SELECT ProductId FROM Products WHERE ProductId = @productId FOR UPDATE", conn, transaction);
                        lockProduct.Parameters.AddWithValue("@productId", productId);
                        if (lockProduct.ExecuteScalar() == null) {
                            throw new OperationFailedException("The selected product is no longer available.");
                        }

                        decimal available = GetStockLevel(conn, productId, transaction);
                        if (quantity > available) {
                            throw new OperationFailedException($"Insufficient stock. Available quantity: {available:0.###}.");
                        }
                    }

                    using MySqlCommand cmd = new MySqlCommand("INSERT INTO StockMovements (ProductId, MovementType, Quantity, StorageLocation, ReferenceNo, Remarks, CreatedBy) VALUES (@productId, @movementType, @quantity, @storageLocation, @referenceNo, @remarks, @createdBy)", conn, transaction);
                    cmd.Parameters.AddWithValue("@productId", productId);
                    cmd.Parameters.AddWithValue("@movementType", movementType.ToString());
                    cmd.Parameters.AddWithValue("@quantity", quantity);
                    cmd.Parameters.AddWithValue("@storageLocation", string.IsNullOrWhiteSpace(storageLocation) ? (object) DBNull.Value : storageLocation);
                    cmd.Parameters.AddWithValue("@referenceNo", string.IsNullOrWhiteSpace(referenceNo) ? (object) DBNull.Value : referenceNo);
                    cmd.Parameters.AddWithValue("@remarks", string.IsNullOrWhiteSpace(remarks) ? (object) DBNull.Value : remarks);
                    cmd.Parameters.AddWithValue("@createdBy", createdBy ?? (object) DBNull.Value);

                    int result = cmd.ExecuteNonQuery();
                    if (result <= 0) {
                        throw new OperationFailedException("Failed to create stock movement");
                    }

                    transaction?.Commit();
                }
                catch {
                    transaction?.Rollback();
                    throw;
                }
            }
        }
        
        public List<StockMovement> Find(string searchTerm, int page = 0, int size = 25)
        {
            List<StockMovement> movements = new();
            using (MySqlConnection conn = Connection.GetConnection()) {
                MySqlCommand cmd = new("SELECT * FROM StockMovements WHERE ReferenceNo LIKE @searchTerm OR Remarks LIKE @searchTerm LIMIT @page, @size", conn);
                cmd.Parameters.AddWithValue("@searchTerm", $"%{searchTerm}%");
                cmd.Parameters.AddWithValue("@page", page);
                cmd.Parameters.AddWithValue("@size", size);
                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read()) {
                    movements.Add(StockMovement.FromReader(reader));
                }
            }

            return movements;
        }

        public List<StockMovement> Find(string searchTerm, MovementType movementType, int page = 0, int size = 25)
        {
            List<StockMovement> movements = new();
            using (MySqlConnection conn = Connection.GetConnection()) {
                MySqlCommand cmd = new(
                    "SELECT * FROM StockMovements WHERE (ReferenceNo LIKE @searchTerm OR Remarks LIKE @searchTerm) AND MovementType = @movementType LIMIT @page, @size",
                    conn
                );
                cmd.Parameters.AddWithValue("@searchTerm", $"%{searchTerm}%");
                cmd.Parameters.AddWithValue("@movementType", movementType.ToString());
                cmd.Parameters.AddWithValue("@page", page);
                cmd.Parameters.AddWithValue("@size", size);
                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read()) {
                    movements.Add(StockMovement.FromReader(reader));
                }
            }

            return movements;
        }

        public DataTable GetStockHistory(string? productSearch = null, int? categoryId = null, string? movementType = null, int? createdBy = null, int page = 0, int size = 100)
        {
            using (MySqlConnection conn = Connection.GetConnection()) {
                string query = @"
                    SELECT 
                        sm.MovementId,
                        sm.CreatedAt,
                        p.ProductName,
                        COALESCE(c.CategoryName, '—') AS CategoryName,
                        sm.MovementType,
                        sm.Quantity,
                        COALESCE(sm.StorageLocation, '') AS StorageLocation,
                        COALESCE(sm.ReferenceNo, '') AS ReferenceNo,
                        COALESCE(sm.Remarks, '') AS Remarks,
                        COALESCE(u.FullName, u.Username, '—') AS CreatedBy
                    FROM StockMovements sm
                    INNER JOIN Products p ON sm.ProductId = p.ProductId
                    LEFT JOIN Categories c ON p.CategoryId = c.CategoryId
                    LEFT JOIN Users u ON sm.CreatedBy = u.UserId
                    WHERE 1=1";

                using (MySqlCommand cmd = new MySqlCommand()) {
                    if (!string.IsNullOrWhiteSpace(productSearch)) {
                        query += " AND (p.ProductName LIKE @productSearch OR sm.ReferenceNo LIKE @productSearch OR sm.Remarks LIKE @productSearch)";
                        cmd.Parameters.AddWithValue("@productSearch", "%" + productSearch.Trim() + "%");
                    }

                    if (categoryId.HasValue && categoryId.Value > 0) {
                        query += " AND p.CategoryId = @categoryId";
                        cmd.Parameters.AddWithValue("@categoryId", categoryId.Value);
                    }

                    if (!string.IsNullOrWhiteSpace(movementType) && movementType != "All" && movementType != "All Types") {
                        query += " AND sm.MovementType = @movementType";
                        cmd.Parameters.AddWithValue("@movementType", movementType.Trim());
                    }

                    if (createdBy.HasValue && createdBy.Value > 0) {
                        query += " AND sm.CreatedBy = @createdBy";
                        cmd.Parameters.AddWithValue("@createdBy", createdBy.Value);
                    }

                    query += " ORDER BY sm.CreatedAt DESC, sm.MovementId DESC";

                    if (size > 0) {
                        int offset = Math.Max(0, page) * size;
                        query += " LIMIT @offset, @size";
                        cmd.Parameters.AddWithValue("@offset", offset);
                        cmd.Parameters.AddWithValue("@size", size);
                    }

                    cmd.CommandText = query;
                    cmd.Connection = conn;

                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd)) {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        return table;
                    }
                }
            }
        }
    }
}
