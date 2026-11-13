public class Solution
{
    public IList<IList<string>> DisplayTable(IList<IList<string>> orders)
    {
        // (tableNumber, foodItem) -> count
        var vals = new Dictionary<(string, string), int>();
        var rows = new SortedSet<string>(NumericalComparer);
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
        result.AddRange(["Table", ..cols]);

        foreach (var row in rows)
            AddTableRow(row);

        return result;

        void AddTableRow(string tableNumber)
        {
            result.Add(new List<string>(cols.Count + 1));
            result[^1].Add(tableNumber);

            foreach (var col in cols)
            {
                var key = (tableNumber, col);
                var amount = vals.GetValueOrDefault(key);
                result[^1].Add(amount.ToString());
            }
        }
    }

    static IComparer<string> NumericalComparer =
        Comparer<string>.Create((a, b) =>
            int.Parse(a) - int.Parse(b));
}