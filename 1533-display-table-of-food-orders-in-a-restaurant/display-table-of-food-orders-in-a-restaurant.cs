public class Solution
{
    static IComparer<string> numericalComparer =
        Comparer<string>.Create((a, b) =>
            int.Parse(a) - int.Parse(b));

    public IList<IList<string>> DisplayTable(IList<IList<string>> orders)
    {
        var result = new List<IList<string>>();
        var rows = new SortedSet<string>(numericalComparer);
        var cols = new SortedSet<string>(StringComparer.Ordinal);

        foreach (var order in orders)
        {
            rows.Add(order[1]);
            cols.Add(order[2]);
        }

        var cells = orders
            .GroupBy(order => (order[1], order[2]))
            .ToDictionary(gr => gr.Key, gr => gr.Count());

        AddTableHeader("Table");
        foreach (var row in rows)
            AddTableRow(row);

        return result;

        void AddTableHeader(string tableName)
        {
            var row = new List<string>(cols.Count + 1);
            row.Add(tableName);

            foreach (var col in cols)
                row.Add(col);

            result.Add(row);
        }

        void AddTableRow(string tableName)
        {
            var row = new List<string>(cols.Count + 1);
            row.Add(tableName);

            foreach (var col in cols)
            {
                var key = (tableName, col);
                var amount = cells.GetValueOrDefault(key);
                row.Add(amount.ToString());
            }

            result.Add(row);
        }
    }
}