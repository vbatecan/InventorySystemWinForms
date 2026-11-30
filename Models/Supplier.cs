using MySql.Data.MySqlClient;

namespace InventorySystem.Models {
    public class Supplier {
        public int SupplierId;
        public string SupplierName = string.Empty;
        public string? ContactPerson;
        public string? Phone;
        public string? Email;
        public string? Address;
        public bool IsActive;

        public Supplier()
        {

        }

        public Supplier(int supplierId, string supplierName, string? contactPerson, string? phone, string? email, string? address, bool isActive)
        {
            SupplierId = supplierId;
            SupplierName = supplierName;
            ContactPerson = contactPerson;
            Phone = phone;
            Email = email;
            Address = address;
            IsActive = isActive;
        }

        public static Supplier FromReader(MySqlDataReader reader)
        {
            return new Supplier(
                reader.GetInt32("SupplierId"),
                reader.GetString("SupplierName"),
                reader["ContactPerson"] as string,
                reader["Phone"] as string,
                reader["Email"] as string,
                reader["Address"] as string,
                reader.GetBoolean("IsActive")
            );
        }
    }
}
