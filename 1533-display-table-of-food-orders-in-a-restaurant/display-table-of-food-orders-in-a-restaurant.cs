public class Solution
{
    public IList<IList<string>> DisplayTable(IList<IList<string>> orders)
    {
        // (tableNumber, foodItem) -> count of items
        var vals = new Dictionary<(string, string), int>();
        var rows = new SortedSet<string>(TableNumberComparer);
        var cols = new SortedSet<string>(StringComparer.Ordinal);

        foreach (var order in orders)
        {
            var tableNumber = order[1];
            rows.Add(tableNumber);

            var foodItem = order[2];
            cols.Add(foodItem);

            var key = (tableNumber, foodItem);
            vals[key] = vals.GetValueOrDefault(key) + 1;
        }

        var result = new List<IList<string>>(rows.Count + 1);
        result.Add(["Table", ..cols]);

        foreach (var tableNumber in rows)
        {
            var row = new List<string>(cols.Count + 1);
            row.Add(tableNumber);
            result.Add(row);

            foreach (var foodItem in cols)
            {
                var key = (tableNumber, foodItem);
                var count = vals.GetValueOrDefault(key);
                row.Add(count.ToString());
            }
        }

        return result;
    }

    static IComparer<string> TableNumberComparer =
        Comparer<string>.Create((a, b) =>
            int.Parse(a) - int.Parse(b));
}