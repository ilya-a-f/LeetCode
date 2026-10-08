public class Solution
{
    const int InvalidBalance = -100;

    public IList<string> RemoveInvalidParentheses(string s)
    {
        var letters = string.Concat(s.Where(char.IsLetter));
        var parentheses = string.Concat(s.Where("()".Contains));
        var maxCount = GetParenthesesMaxCount(parentheses);

        if (maxCount == 0)
            return [letters];

        var totalMasks = 1 << parentheses.Length;
        var balances = new sbyte[totalMasks];
        var result = new HashSet<string>();

        for (var mask = 1; mask < totalMasks; mask++)
        {
            var topBitIndex = int.Log2(mask);
            var delta = parentheses[topBitIndex] == '(' ? +1 : -1;

            var maskPrev = mask ^ 1 << topBitIndex;
            balances[mask] = (sbyte)(balances[maskPrev] + delta);

            if (balances[mask] < 0)
                balances[mask] = InvalidBalance;

            if (balances[mask] == 0 && int.PopCount(mask) == maxCount)
                result.Add(BuildStringFromMask(mask));
        }

        return result.ToList();

        string BuildStringFromMask(int mask)
        {
            var length = int.PopCount(mask) + letters.Length;
            Span<char> buffer = stackalloc char[length];
            int bufferIndex = 0, maskIndex = 0;

            foreach (var c in s)
            {
                if (char.IsLetter(c))
                    buffer[bufferIndex++] = c;
                else if ((mask >> maskIndex++) % 2 != 0)
                    buffer[bufferIndex++] = c;
            }

            return new string(buffer);
        }

        int GetParenthesesMaxCount(string parentheses)
        {
            var openCount = 0;
            var keepableCount = parentheses.Length;

            foreach (char p in parentheses)
            {
                if (p == '(')
                    openCount++;
                else if (openCount > 0)
                    openCount--;
                else
                    keepableCount--;
            }

            return keepableCount - openCount;
        }
    }
}