public class Solution
{
    public bool WordPatternMatch(string pattern, string s)
    {
        var mapping = new Dictionary<char, string>();
        return Search(0, 0);

        bool Search(int pIndex, int sIndex)
        {
            if (pIndex == pattern.Length || sIndex == s.Length)
                return pIndex == pattern.Length && sIndex == s.Length;

            var character = pattern[pIndex];

            if (mapping.TryGetValue(character, out var match))
            {
                if (string.CompareOrdinal(match, 0, s, sIndex, match.Length) == 0)
                    return Search(pIndex + 1, sIndex + match.Length);
                else
                    return false;
            }

            for (var sNext = sIndex + 1; sNext <= s.Length; sNext++)
            {
                var candidate = s[sIndex..sNext];
                if (mapping.ContainsValue(candidate))
                    continue;

                mapping.Add(character, candidate);

                if (Search(pIndex + 1, sNext))
                    return true;

                mapping.Remove(character);
            }

            return false;
        }
    }
}