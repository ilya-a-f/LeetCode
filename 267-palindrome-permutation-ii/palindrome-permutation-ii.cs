public class Solution
{
    public IList<string> GeneratePalindromes(string s)
    {
        if (!CheckForPalindrome(out var mid))
            return [];

        var chars = s.Order().ToList();
        for (var i = 0; i < s.Length; i += 2)
            chars.RemoveAt(i / 2);

        var result = new List<string>();
        var visited = new bool[chars.Count];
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
                if (!visited[i] && chars[i] != prev)
                {
                    prev = chars[i];
                    visited[i] = true;
                    Search(head + chars[i], chars[i] + tail);
                    visited[i] = false;
                }
            }
        }

        bool CheckForPalindrome(out string mid)
        {
            mid = "";
            var freq = new Dictionary<char, int>();
            foreach (var c in s)
                freq[c] = freq.GetValueOrDefault(c) + 1;

            foreach (var (c, f) in freq)
            {
                if (int.IsOddInteger(f))
                {
                    if (mid != "")
                        return false;
                    else
                        mid = c.ToString();
                }
            }

            return true;
        }
    }
}