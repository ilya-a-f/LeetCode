public class Solution
{
    public IList<IList<string>> SuggestedProducts(string[] products, string searchWord)
    {
        Array.Sort(products);

        var result = new List<IList<string>>();

        for (var i = 1; i <= searchWord.Length; i++)
        {
            var prefix = searchWord[..i];
            var index = products.BinarySearch(w => w.CompareTo(prefix) >= 0);
            var suggest = products.Skip(index).Where(w => w.StartsWith(prefix)).Take(3).ToList();
            result.Add(suggest);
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
