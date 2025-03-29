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
                result.Add(BuildResultString(head, mid));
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

        bool CheckForPalindrome(string s, out List<char> mid)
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

        string BuildResultString(List<char> head, List<char> mid)
        {
            var res = new StringBuilder();

            for (var i = 0; i < head.Count; i++)
                res.Append(head[i]);

            for (var i = 0; i < mid.Count; i++)
                res.Append(mid[i]);

            for (var i = 1; i <= head.Count; i++)
                res.Append(head[^i]);

            return res.ToString();
        }
    }
}