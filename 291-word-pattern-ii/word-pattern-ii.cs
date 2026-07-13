public class Solution
{
    public bool WordPatternMatch(string pattern, string s)
    {
        var mapping = new Dictionary<char, string>();
        var matches = new HashSet<string>();
        return Search(0, 0);

        bool Search(int indexP, int indexS)
        {
            if (indexP == pattern.Length || indexS == s.Length)
                return indexP == pattern.Length && indexS == s.Length;

            var chr = pattern[indexP];

            if (mapping.TryGetValue(chr, out var match))
            {
                if (string.CompareOrdinal(match, 0, s, indexS, match.Length) == 0)
                    return Search(indexP + 1, indexS + match.Length);
                else
                    return false;
            }

            for (var nextS = indexS + 1; nextS <= s.Length; nextS++)
            {
                var candidate = s[indexS..nextS];
                if (matches.Contains(candidate))
                    continue;

                matches.Add(candidate);
                mapping.Add(chr, candidate);

                if (Search(indexP + 1, nextS))
                    return true;

                matches.Remove(candidate);
                mapping.Remove(chr);
            }

            return false;
        }
    }
}