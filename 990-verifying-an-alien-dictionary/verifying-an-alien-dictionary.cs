public class Solution
{
    public bool IsAlienSorted(string[] words, string order)
    {
        var dict = Enumerable.Range(0, order.Length).ToDictionary(i => order[i]);
        var comparator = Comparer<string>.Create((a, b) =>
        {
            for (var i = 0; i < Math.Min(a.Length, b.Length); i++)
            {
                var comp = dict[a[i]] - dict[b[i]];
                if (comp != 0)
                    return comp;
            }

            return a.Length.CompareTo(b.Length);
        });

        return words.Skip(1).Zip(words).All(p => comparator.Compare(p.First, p.Second) >= 0);
    }
}