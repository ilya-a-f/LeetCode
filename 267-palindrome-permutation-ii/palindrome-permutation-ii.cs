public class Solution
{
    public IList<string> GeneratePalindromes(string s)
    {
        if (!CheckForPalindrome(s, out var mid))
            return [];

        var chars = s.Order().ToList();
        for (var i = 0; i < s.Length; i += 2)
            chars.RemoveAt(i / 2);

        var visited = new bool[chars.Count];
        var result = new List<string>();
        var current = new List<char>();
        Search();
        return result;

        void Search()
        {
            if (current.Count == chars.Count)
            {
                var tail = ((IEnumerable<char>)current).Reverse();
                result.Add(string.Concat([..current, ..mid, ..tail]));
                return;
            }
            
            char? prev = null;
            for (var j = 0; j < chars.Count; j++)
            {
                if (!visited[j] && chars[j] != prev)
                {
                    visited[j] = true;
                    current.Add(chars[j]);
                    Search();
                    current.RemoveAt(current.Count - 1);
                    visited[j] = false;
                    prev = chars[j];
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