using MySql.Data.MySqlClient;

namespace InventorySystem.Models {
    public class Product {
        public long ProductId { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int CategoryId { get; set; }
        public short UnitId { get; set; }
        public int? SupplierId { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal ReorderLevel { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public Product()
        {

        }

        public Product(long productId, string sku, string productName, string? description, int categoryId, short unitId, int? supplierId, decimal costPrice,
            decimal sellingPrice, decimal reorderLevel, bool isActive, DateTime createdAt, DateTime updatedAt)
        {
            ProductId = productId;
            Sku = sku;
            ProductName = productName;
            Description = description;
            CategoryId = categoryId;
            UnitId = unitId;
            SupplierId = supplierId;
            CostPrice = costPrice;
            SellingPrice = sellingPrice;
            ReorderLevel = reorderLevel;
            IsActive = isActive;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }

        public static Product FromReader(MySqlDataReader reader)
        {
            return new Product(
                reader.GetInt64("ProductId"),
                reader.GetString("Sku"),
                reader.GetString("ProductName"),
                reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString("Description"),
                reader.GetInt32("CategoryId"),
                reader.GetInt16("UnitId"),
                reader.IsDBNull(reader.GetOrdinal("SupplierId")) ? null : reader.GetInt32("SupplierId"),
                reader.GetDecimal("CostPrice"),
                reader.GetDecimal("SellingPrice"),
                reader.GetDecimal("ReorderLevel"),
                reader.GetBoolean("IsActive"),
                reader.GetDateTime("CreatedAt"),
                reader.GetDateTime("UpdatedAt")
            );
        }

        public override string ToString()
        {
            return ProductName;
        }
    }
}