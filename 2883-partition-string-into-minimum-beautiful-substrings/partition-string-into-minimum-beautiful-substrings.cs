public class Solution
{
    static List<string> PowersOf5 = InitPowersOf5(maxLength: 15);

    public int MinimumBeautifulSubstrings(string s)
    {
        // memo[i]: -2 = not yet computed, -1 = impossible, >=0 = min parts needed for s[i:]
        var memo = new int[s.Length + 1];
        Array.Fill(memo, -2);

        return Search(s, 0, memo);

        int Search(string s, int start, int[] memo)
        {
            if (start == s.Length)
                return 0;

            if (memo[start] != -2) // reuse cached result instead of re-exploring this subproblem
                return memo[start];

            var best = -1;
            var span = s.AsSpan(start);

            foreach (var candidate in PowersOf5)
            {
                if (span.StartsWith(candidate, StringComparison.Ordinal))
                {
                    var subResult = Search(s, start + candidate.Length, memo); // recurse by index, not by re-slicing an unmemoized span
                    if (subResult != -1 && (best == -1 || subResult + 1 < best))
                        best = subResult + 1;
                }
            }

            return memo[start] = best; // cache the computed result for this starting index before returning
        }
    }

    static List<string> InitPowersOf5(int maxLength)
    {
        var powersOf5 = new List<string>();

        for (var val = 1; int.Log2(val) < maxLength; val *= 5)
        {
            var bin = Convert.ToString(val, 2);
            powersOf5.Add(bin);
        }

        powersOf5.Reverse();
        return powersOf5;
    }
}