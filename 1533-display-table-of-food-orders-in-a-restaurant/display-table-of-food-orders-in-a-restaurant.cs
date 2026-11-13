public class Solution
{
    static IComparer<string> numericalComparer =
        Comparer<string>.Create((a, b) =>
            int.Parse(a) - int.Parse(b));

    public IList<IList<string>> DisplayTable(IList<IList<string>> orders)
    {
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

        var result = new List<IList<string>>(rows.Count + 1);
        result.Add(new List<string>(cols.Count + 1));
        result[^1].Add("Table");

        foreach (var col in cols)
            result[^1].Add(col);

        foreach (var row in rows)
        {
            result.Add(new List<string>(cols.Count + 1));
            result[^1].Add(row);

            foreach (var col in cols)
            {
                var key = (row, col);
                var amount = cells.GetValueOrDefault(key);
                result[^1].Add(amount.ToString());
            }
        }

        return result;
    }
}