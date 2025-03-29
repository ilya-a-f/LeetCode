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
            var mids = s
                .GroupBy(c => c)
                .ToDictionary(g => g.Key, g => g.Count())
                .Where(kv => int.IsOddInteger(kv.Value))
                .Select(kv => kv.Key.ToString())
                .ToList();

            mid = mids.FirstOrDefault("");
            return mids.Count <= 1;
        }
    }
}