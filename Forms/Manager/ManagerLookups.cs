using System.Collections.Generic;

using InventorySystem.Models;
using InventorySystem.Services;

namespace InventorySystem.Forms.Manager {
    internal static class ManagerLookups {
        public static List<LookupOption> Categories(bool includeAll = false)
        {
            List<LookupOption> categories = new List<LookupOption>();
            List<Category> allCategories = new CategoryService().All();
            for (int i = 0; i < allCategories.Count; i++) {
                Category category = allCategories[i];
                categories.Add(new LookupOption(category.CategoryId, category.CategoryName));
            }
            categories.Sort(delegate(LookupOption left, LookupOption right) {
                return left.Name.CompareTo(right.Name);
            });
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
