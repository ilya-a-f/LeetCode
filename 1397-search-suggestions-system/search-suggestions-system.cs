public class Solution
{
    public IList<IList<string>> SuggestedProducts(string[] products, string searchWord)
    {
        Array.Sort(products);

        //Console.WriteLine(string.Join(",", products));

        var result = new List<IList<string>>();

        for (var i = 1; i <= searchWord.Length; i++)
        {
            var prefix = searchWord[..i];
            var i1 = products.BinarySearch(w => w.CompareTo(prefix) >= 0);
            var i2 = products.BinarySearch(w => w.CompareTo(prefix + 'z') >= 0);
            //Console.WriteLine($"prefix={prefix} i1={i1} i2={i2}");

            result.Add(new List<string>());

            for (var j = i1; j < products.Length; j++)
            {
                if (result[^1].Count >= 3 || !products[j].StartsWith(prefix))
                    break;

                result[^1].Add(products[j]);
            }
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
