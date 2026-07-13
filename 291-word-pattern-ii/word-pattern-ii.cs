public class Solution
{
    public bool WordPatternMatch(string pattern, string s)
    {
        var map = new Dictionary<char, (int Start, int End)>();
        var matches = new HashSet<string>();
        var found = Search(indexP: 0, indexS: 0);
        return found;

        bool Search(int indexP, int indexS)
        {
            if (indexP == pattern.Length || indexS == s.Length)
            {
                return indexP == pattern.Length && indexS == s.Length;
            }

            var chr = pattern[indexP];

            if (map.TryGetValue(chr, out var pair))
            {
                var (start, end) = pair;
                var length = end - start + 1;

                for (var i = 0; i < length; i++)
                {
                    if (indexS + i >= s.Length || s[indexS + i] != s[start + i])
                        return false;
                }

                return Search(indexP + 1, indexS + length);
            }

            for (var end = indexS; end < s.Length; end++)
            {
                var match = s[indexS..(end + 1)];
                if (!matches.Add(match))
                    continue;

                map[chr] = (indexS, end);

                if (Search(indexP + 1, end + 1))
                    return true;
                
                matches.Remove(match);                
            }

            map.Remove(chr);
            return false;
        }
    }
}