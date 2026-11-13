public class Solution
{
    static IComparer<string> NumericalComparer =
        Comparer<string>.Create((a, b) =>
            int.Parse(a) - int.Parse(b));

    public IList<IList<string>> DisplayTable(IList<IList<string>> orders)
    {
        var result = new List<IList<string>>();
        var rows = new SortedSet<string>(NumericalComparer);
        var cols = new SortedSet<string>(StringComparer.Ordinal);

        foreach (var order in orders)
        {
            rows.Add(order[1]);
            cols.Add(order[2]);
        }

        var values = orders
            .GroupBy(order => (order[1], order[2]))
            .ToDictionary(gr => gr.Key, gr => gr.Count());

        result.EnsureCapacity(rows.Count + 1);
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

        void AddTableRow(string tableName)
        {
            result.Add(new List<string>(cols.Count + 1));
            result[^1].Add(tableName);

            foreach (var col in cols)
            {
                var key = (tableName, col);
                var amount = values.GetValueOrDefault(key);
                result[^1].Add(amount.ToString());
            }
        }
    }
}