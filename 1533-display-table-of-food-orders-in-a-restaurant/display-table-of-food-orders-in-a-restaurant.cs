public class Solution
{
    static IComparer<string> comparer = Comparer<string>.Create(
        (a, b) => int.Parse(a) - int.Parse(b));

    public IList<IList<string>> DisplayTable(IList<IList<string>> orders)
    {
        var result = new List<List<string>>();
        var rows = new SortedSet<string>(comparer);
        var cols = new SortedSet<string>(StringComparer.Ordinal);

        foreach (var order in orders)
        {
            rows.Add(order[1]);
            cols.Add(order[2]);
        }

        var cells = orders
            .GroupBy(o => (o[1], o[2]))
            .ToDictionary(gr => gr.Key, gr => gr.Count());

        result.Add(new List<string>());
        result[^1].Add("Table");
        result[^1].AddRange(cols);

        foreach (var row in rows)
        {
            result.Add(new List<string>());
            result[^1].Add(row);

            foreach (var col in cols)
            {
                var key = (row, col);
                var amount = cells.GetValueOrDefault(key);
                result[^1].Add(amount.ToString());
            }
        }

        return result.ToList<IList<string>>();
    }
}