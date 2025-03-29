public class Solution
{
    public IList<string> GeneratePalindromes(string s)
    {
        if (!CheckForPalindrome(s, out var mid))
            return [];

        var chars = s.Order().ToList();
        for (var i = 0; i < s.Length; i += 2)
            chars.RemoveAt(i / 2);

        var head = new List<char>();
        var result = new List<string>();
        var visited = new bool[chars.Count];
        Search();
        return result;

        void Search()
        {
            if (head.Count == chars.Count)
            {
                var res = new StringBuilder();
                var tail = head.ToArray();
                Array.Reverse(tail);
                res.AppendJoin("", head);
                res.AppendJoin("", mid);
                res.AppendJoin("", tail);
                result.Add(res.ToString());
                return;
            }

            for (int i = 0, prev = '\0'; i < chars.Count; i++)
            {
                if (!visited[i] && chars[i] != prev)
                {
                    prev = chars[i];
                    visited[i] = true;
                    head.Add(chars[i]);
                    Search();
                    head.RemoveAt(head.Count - 1);
                    visited[i] = false;
                }
            }
        }

        bool CheckForPalindrome(string s, out char[] mid)
        {
            mid = [];
            var odds = 0;
            Span<int> freq = stackalloc int['z' + 1];

            foreach (var c in s)
                odds += int.IsOddInteger(++freq[c]) ? +1 : -1;

            for (var i = 'a'; i <= 'z'; i++)
                if (int.IsOddInteger(freq[i]))
                    mid = [i];

            return odds <= 1;
        }
    }
}