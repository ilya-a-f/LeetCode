public class Solution
{
    public IList<string> GeneratePalindromes(string s)
    {
        var mid = FindCharsWithOddFrequency(s);
        if (mid.Length > 1)
            return [];

        var chars = s.Order().ToList();
        for (var i = 0; i < (s.Length + 1) / 2; i++)
            chars.RemoveAt(i);

        var result = new List<string>();
        var picked = new bool[chars.Count];
        Search(string.Empty, string.Empty);
        return result;

        void Search(string head, string tail)
        {
            if (head.Length == chars.Count)
            {
                result.Add(head + mid + tail);
                return;
            }

            for (int i = 0, prev = 0; i < chars.Count; i++)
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

        string FindCharsWithOddFrequency(string s)
        {
            var set = new HashSet<char>();
            s.All(c => set.Add(c) || set.Remove(c));
            return string.Concat(set);
        }
    }
}