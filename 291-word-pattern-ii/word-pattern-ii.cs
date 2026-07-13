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

            var character = pattern[indexP];

            if (mapping.TryGetValue(character, out var match))
            {
                if (string.CompareOrdinal(match, 0, s, indexS, match.Length) == 0)
                    return Search(indexP + 1, indexS + match.Length);
                else
                    return false;
            }

            var remainingPatternChars = pattern.Length - indexP - 1;
            var maxNextS = s.Length - remainingPatternChars;

            for (var nextS = indexS + 1; nextS <= maxNextS; nextS++)

            {
                var candidate = s[indexS..nextS];
                if (matches.Contains(candidate))
                    continue;

                matches.Add(candidate);
                mapping.Add(character, candidate);

                if (Search(indexP + 1, nextS))
                    return true;

                matches.Remove(candidate);
                mapping.Remove(character);
            }

            return false;
        }
    }
}