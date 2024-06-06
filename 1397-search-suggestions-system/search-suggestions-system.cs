public class Solution
{
    public IList<IList<string>> SuggestedProducts(string[] products, string searchWord)
    {
        Array.Sort(products);

        var result = new List<IList<string>>();
        var comparer = Comparer<string>.Create((a,b) => string.CompareOrdinal(a, b));
        var prefix = string.Empty;

        foreach (var ch in searchWord)
        {
            prefix += ch;
            var i1 = Array.BinarySearch(products, prefix, comparer);
            i1 = i1 < 0 ? ~i1 : i1;
            var i2 = Array.BinarySearch(products, prefix + '|', comparer);
            i2 = i2 < 0 ? ~i2 : i2;
            //Console.WriteLine($"prefix={prefix} i1={i1} i2={i2}");
            i2 = Math.Min(i2, i1 + 3);

            result.Add(products[i1..i2]);
        }

        return result;
    }
}

public static class Extensions
{
    public static int BinarySearch<T>(this IList<T> list, Predicate<T> predicate)
    {
        var left = 0;
        var right = list.Count;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (predicate(list[mid]))
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}
