public class Solution
{
    public bool IsAlienSorted(string[] words, string order)
    {
        var dict = Enumerable
            .Range(0, order.Length)
            .ToDictionary(i => order[i]);

        var comparer = Comparer<string>.Create((a, b) =>
        {
            var result = 0;

            for (var i = 0; i < Math.Min(a.Length, b.Length); i++)
                if ((result = dict[a[i]] - dict[b[i]]) != 0)
                    return result;

            return a.Length - b.Length;
        });

        return words.OrderBy(word => word, comparer).SequenceEqual(words);
    }
}