public class Solution
{
    public int WordCount(string[] startWords, string[] targetWords)
    {
        var dict = new Dictionary<int, HashSet<int>>();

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

        int Mask(string s)
        {
            var mask = 0;

            foreach (var c in s)
                mask |= 1 << c;

            return mask;
        }
    }
}