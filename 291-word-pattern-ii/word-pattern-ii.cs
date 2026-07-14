public class Solution
{
    public bool WordPatternMatch(string pattern, string s)
    {
        var mapping = new Dictionary<char, string>();
        var matches = new HashSet<string>();
        return TryMatch(0, 0);

        bool TryMatch(int pIndex, int sIndex)
        {
            if (pIndex == pattern.Length || sIndex == s.Length)
                return pIndex == pattern.Length && sIndex == s.Length;

            var character = pattern[pIndex];

            if (mapping.TryGetValue(character, out var match))
            {
                if (string.CompareOrdinal(match, 0, s, sIndex, match.Length) == 0)
                    return TryMatch(pIndex + 1, sIndex + match.Length);
                else
                    return false;
            }

            for (var sNext = sIndex + 1; sNext <= s.Length; sNext++)
            {
                var candidate = s[sIndex..sNext];
                if (matches.Contains(candidate))
                    continue;

                matches.Add(candidate);
                mapping.Add(character, candidate);

                if (TryMatch(pIndex + 1, sNext))
                    return true;

                matches.Remove(candidate);
                mapping.Remove(character);
            }

            return false;
        }
    }
}