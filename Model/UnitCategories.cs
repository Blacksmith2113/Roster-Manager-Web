namespace WebApp.Model {
    /// <summary>
    /// Single source of truth for unit categories. The order of the list is the
    /// order in which categories are shown on the unit list.
    /// </summary>
    public static class UnitCategories {
        public static readonly IReadOnlyList<string> All = new[] {
            "Character",
            "Battleline",
            "Dedicated Transport",
            "Other Datasheets",
            "Allied Units"
        };

        public static int SortOrder(string? category) {
            int index = category is null ? -1 : All.ToList().IndexOf(category);
            return index >= 0 ? index : int.MaxValue;
        }
    }
}
