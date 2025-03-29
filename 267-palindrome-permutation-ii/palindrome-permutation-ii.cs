public class Solution
{
    public IList<string> GeneratePalindromes(string s)
    {
        var mid = GetCharsWithOddFrequency(s);
        if (mid.Length > 1)
            return [];

        var chars = s.Order()
            .Where((c, i) => int.IsOddInteger(i))
            .ToArray();

        var result = new List<string>();
        var picked = new bool[chars.Length];
        Search(string.Empty, string.Empty);
        return result;

        void Search(string head, string tail)
        {
            if (head.Length == chars.Length)
            {
                result.Add(head + mid + tail);
                return;
            }

            char? prev = null;

            for (var i = 0; i < chars.Length; i++)
            {
                if (prev != chars[i] && !picked[i])
                {
                    picked[i] = true;
                    Search(head + chars[i], chars[i] + tail);
                    picked[i] = false;
                    prev = chars[i];
                }
            }
        }

        string GetCharsWithOddFrequency(string s)
        {
            var set = new HashSet<char>();
            s.All(c => set.Add(c) || set.Remove(c));
            return string.Concat(set);
        }
    }
}