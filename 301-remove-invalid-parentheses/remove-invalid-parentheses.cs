public class Solution
{
    public IList<string> RemoveInvalidParentheses(string s)
    {
        int n = s.Length;

        // minimum number of removals
        int open = 0, minR = 0;
        foreach (char x in s)
        {
            if (x == '(') open++;
            else if (x == ')')
            {
                if (open > 0) open--;
                else minR++;
            }
        }
        minR += open;

        if (minR == 0) return new List<string> { s };   // also avoids mask == 0 in Gosper (divide by zero)

        uint paren = 0;                                 // bit i set if s[i] is a parenthesis
        for (int i = 0; i < n; i++)
            if (s[i] == '(' || s[i] == ')') paren |= 1u << i;

        var ans = new List<string>();                // different masks can give the same string
        uint mask = (1u << minR) - 1, limit = 1u << n;

        while (mask < limit)
        {
            if ((mask & ~paren) == 0u)                  // only drop parentheses, never letters
            {
                var len = n - (int)uint.PopCount(mask);
                Span<char> buffer = stackalloc char[len];
                var index = 0;
                int bal = 0;
                bool ok = true;
                for (int i = 0; i < n && ok; i++)
                {
                    if (((mask >> i) & 1u) != 0u) continue;   // bit set -> discarded
                    buffer[index++] = s[i];
                    if (s[i] == '(') bal++;
                    else if (s[i] == ')' && --bal < 0) ok = false;
                }
                if (ok && bal == 0) ans.Add(new string(buffer));
            }

            // Gosper's hack: next integer with the same popcount.
            // C# has no unary minus for uint (it promotes to long), so build the
            // two's-complement negation explicitly:  c = mask & -mask  ->  mask & (~mask + 1)
            uint c = mask & (~mask + 1u);
            uint r = mask + c;
            mask = (((r ^ mask) >> 2) / c) | r;
        }

        return ans.Distinct().ToList();
    }
}
