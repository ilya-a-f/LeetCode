public class Solution
{
    public int WordCount(string[] startWords, string[] targetWords)
    {
        var dict = new Dictionary<int, HashSet<int>>();
        int Mask(string s) => s.Aggregate(0, (a, c) => a | 1 << c);

        foreach (var word in startWords)
        {
            var letters = Mask(word);
            dict.TryAdd(word.Length, new());

            for (int i = 'a'; i <= 'z'; i += 1)
                dict[word.Length].Add(letters | 1 << i);
        }

        return targetWords.Count(word =>
            dict.TryGetValue(word.Length - 1, out var set) &&
            set.Contains(Mask(word)));
    }
}