public class Solution
{
    public IList<IList<string>> DisplayTable(IList<IList<string>> orders)
    {
        var cols = new SortedSet<string>(StringComparer.Ordinal);
        var rows = new SortedSet<string>(NumericalComparer);
        var vals = new Dictionary<(string, string), int>();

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
        AddTableHeader("Table");

        foreach (var row in rows)
            AddTableRow(row);

        return result;

        void AddTableHeader(string tableName)
        {
            result.Add(new List<string>(cols.Count + 1));
            result[^1].Add(tableName);

            foreach (var col in cols)
                result[^1].Add(col);
        }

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