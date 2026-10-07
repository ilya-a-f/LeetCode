public class Solution
{
    const int Invalid = -1_000_000;

    public IList<string> RemoveInvalidParentheses(string s)
    {
        // Collect parenthesis positions; letters are always kept.
        var parens = new List<int>();
        var letterCount = 0;
        for (var i = 0; i < s.Length; i++)
        {
            if (s[i] == '(' || s[i] == ')') parens.Add(i);
            else letterCount++;
        }

        var n = parens.Count;
        var totalMasks = 1 << n;             // at most 2^20
        var balance = new int[totalMasks];

        var maxKept = 0;
        var result = new List<string>();

        for (var mask = 0; mask < totalMasks; mask++)
        {
            if (mask > 0)
            {
                var upper = int.Log2(mask);
                var other = mask ^ (1 << upper);
                var delta = s[parens[upper]] == '(' ? 1 : -1;

                balance[mask] = balance[other] + delta;
                if (balance[mask] < 0) balance[mask] = Invalid;
            }

            if (balance[mask] != 0) continue;

            var kept = letterCount + int.PopCount(mask);
            if (kept < maxKept) continue;

            // Build candidate: all letters + parentheses selected by the mask.
            Span<char> buffer = stackalloc char[kept];
            var idx = 0;
            var parenIdx = 0;
            for (var i = 0; i < s.Length; i++)
            {
                var c = s[i];
                if (c == '(' || c == ')')
                {
                    if ((mask & (1 << parenIdx)) != 0) buffer[idx++] = c;
                    parenIdx++;
                }
                else
                {
                    buffer[idx++] = c;
                }
            }

            if (kept > maxKept)
            {
                maxKept = kept;
                result.Clear();
            }

            result.Add(new string(buffer));
        }

        return result.Distinct().ToList();
    }
}