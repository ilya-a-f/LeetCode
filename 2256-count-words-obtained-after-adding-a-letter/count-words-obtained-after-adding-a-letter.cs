public class Solution
{
    public int WordCount(string[] startWords, string[] targetWords)
    {
        var dict = new Dictionary<int, HashSet<int>>();

        foreach (var word in startWords)
        {
            var letters = Mask(word);

            if (!dict.TryGetValue(word.Length, out var set))
                dict[word.Length] = set = new();

            for (int i = 'a'; i <= 'z'; i += 1)
                set.Add(letters | 1 << i);
        }

        var result = 0;

        foreach (var word in targetWords)
        {
            if (dict.TryGetValue(word.Length - 1, out var set) &&
                set.Contains(Mask(word)))
                result += 1;
        }

        return result;

        int Mask(string s)
        {
            var mask = 0;

            foreach (var c in s)
                mask |= 1 << c;

            return mask;
        }
    }
}