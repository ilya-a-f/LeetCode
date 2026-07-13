public class Solution
{
    public bool WordPatternMatch(string pattern, string s)
    {
        var mapping = new Dictionary<char, string>();
        var matches = new HashSet<string>();
        return Search(pattern, s);

        bool Search(ReadOnlySpan<char> p, ReadOnlySpan<char> s)
        {
            if (p.IsEmpty || s.IsEmpty)
                return p.IsEmpty && s.IsEmpty;

            var character = p[0];

            if (mapping.TryGetValue(character, out var match))
            {
                if (match.Length > s.Length)
                    return false;

                if (!s[..match.Length].SequenceEqual(match))
                    return false;

                return Search(p.Slice(1), s.Slice(match.Length));
            }

            for (var len = 1; len <= s.Length; len++)
            {
                var candidate = new string(s.Slice(0, len));
                if (matches.Contains(candidate))
                    continue;

                matches.Add(candidate);
                mapping.Add(character, candidate);

                if (Search(p.Slice(1), s.Slice(len)))
                    return true;

                matches.Remove(candidate);
                mapping.Remove(character);
            }

            return false;
        }
    }
}