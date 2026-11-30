namespace InventorySystem.Models {
    public class LookupOption {
        public int Id { get; set; }
        public string Name { get; set; }

        public LookupOption(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}
