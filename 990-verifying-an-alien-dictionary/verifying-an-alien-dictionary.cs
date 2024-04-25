public class Solution
{
    public bool IsAlienSorted(string[] words, string order)
    {
        var dict = Enumerable
            .Range(0, order.Length)
            .ToDictionary(i => order[i]);

        var comp = Comparer<string>.Create((a, b) =>
        {
            var result = a.Zip(b)
                .Select(p => dict[p.First] - dict[p.Second])
                .FirstOrDefault(r => r != 0);

            return result != 0 ? result : a.Length - b.Length;
        });

        return words.OrderBy(word => word, comp).SequenceEqual(words);
    }
}