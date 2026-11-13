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
        result.Add(["Table", ..cols]);
        result.AddRange(rows.Select(BuildTableRow));
        return result;

        List<string> BuildTableRow(string tableNumber)
        {
            var row = new List<string>(cols.Count + 1);
            row.Add(tableNumber);

            foreach (var col in cols)
            {
                var key = (tableNumber, col);
                var amount = vals.GetValueOrDefault(key);
                row.Add(amount.ToString());
            }

            return row;
        }
    }

    static IComparer<string> NumericalComparer =
        Comparer<string>.Create((a, b) =>
            int.Parse(a) - int.Parse(b));
}