public class Solution
{
    public IList<string> GeneratePalindromes(string s)
    {
        var set = new HashSet<char>();
        s.All(c => set.Add(c) || set.Remove(c));
        if (set.Count > 1)
            return [];

        var chars = s.Order()
            .Where((c, i) => int.IsOddInteger(i))
            .ToArray();

        var mid = string.Concat(set);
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

            for (int prev = 0, i = 0; i < chars.Length; i++)
            {
                if (prev != chars[i] && !picked[i])
                {
                    prev = chars[i];
                    picked[i] = true;
                    Search(head + chars[i], chars[i] + tail);
                    picked[i] = false;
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