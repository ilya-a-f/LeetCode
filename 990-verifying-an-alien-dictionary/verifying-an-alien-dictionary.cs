public class Solution
{
    public bool IsAlienSorted(string[] words, string order)
    {
        var dict = new Dictionary<char, int>();
        for (var i = 0; i < order.Length; i++)
            dict.Add(order[i], i);

        var comparer = Comparer<string>.Create((a, b) =>
        {
            var result = 0;

            for (var i = 0; i < Math.Min(a.Length, b.Length); i++)
                if ((result = dict[a[i]] - dict[b[i]]) != 0)
                    return result;

            return a.Length - b.Length;
        });

        for (var i = 0; i < words.Length - 1; i++)
            if (comparer.Compare(words[i], words[i + 1]) > 0)
                return false;

        return true;
    }
}