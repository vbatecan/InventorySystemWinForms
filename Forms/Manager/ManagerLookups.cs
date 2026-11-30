using InventorySystem.Models;
using InventorySystem.Services;

namespace InventorySystem.Forms.Manager {
    internal static class ManagerLookups {
        public static List<LookupOption> Categories(bool includeAll = false)
        {
            List<LookupOption> categories = new CategoryService().All()
                .OrderBy(category => category.CategoryName)
                .Select(category => new LookupOption(category.CategoryId, category.CategoryName)).ToList();
            if (includeAll) {
                categories.Insert(0, new LookupOption(0, "All Categories"));
            }
            return categories;
        }

        public static void Bind(ComboBox box, List<LookupOption> items)
        {
            box.DataSource = null;
            box.DisplayMember = "Name";
            box.ValueMember = "Id";
            box.DataSource = new List<LookupOption>(items);
            box.SelectedIndex = -1;
        }
    }
}
