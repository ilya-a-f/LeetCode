public class Solution
{
    public IList<IList<string>> SuggestedProducts(string[] products, string searchWord)
    {
        Array.Sort(products);

        var prefix = string.Empty;
        var result = new List<IList<string>>();
        var comparer = Comparer<string>.Create(string.CompareOrdinal);

        foreach (var ch in searchWord)
        {
            prefix += ch;
            var beg = Array.BinarySearch(products, prefix, comparer);
            var end = Array.BinarySearch(products, prefix + '|', comparer);

            beg = beg < 0 ? ~beg : beg;
            end = end < 0 ? ~end : end;
            end = Math.Min(beg + 3, end);
            result.Add(products[beg..end]);
        }

        return result;
    }
}
