public class Solution
{
    public bool WordPatternMatch(string pattern, string s)
    {
        var matches = new HashSet<string>();
        var map = new Dictionary<char, string>();
        var found = Search(indexP: 0, indexS: 0);
        return found;

        bool Search(int indexP, int indexS)
        {
            if (indexP == pattern.Length || indexS == s.Length)
                return indexP == pattern.Length && indexS == s.Length;

            var chr = pattern[indexP];

            if (map.TryGetValue(chr, out var match))
            {
                if (string.CompareOrdinal(match, 0, s, indexS, match.Length) == 0)
                    return Search(indexP + 1, indexS + match.Length);
                else
                    return false;
            }

            for (var end = indexS; end < s.Length; end++)
            {
                var candidate = s[indexS..(end + 1)];
                if (matches.Contains(candidate))
                    continue;

                map[chr] = candidate;
                matches.Add(candidate);

                if (Search(indexP + 1, end + 1))
                    return true;

                matches.Remove(candidate);
                map.Remove(chr);
            }

            return false;
        }
    }
}