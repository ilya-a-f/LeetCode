public class Solution
{
    const int InvalidBalance = -1_000_000;

    public IList<string> RemoveInvalidParentheses(string s)
    {
        var parenthesis = string.Concat(s.Where("()".Contains));
        var letters = string.Concat(s.Where(char.IsLetter));
        var maxLength = MinRemovals(parenthesis);

        var totalMasks = 1 << parenthesis.Length;
        var balance = new int[totalMasks];

        var result = new List<string>();
        // FIX: only add the letters-only candidate when it actually represents
        // the optimal (zero parentheses kept) solution.
        if (maxLength == 0)
            result.Add(letters);

        for (var mask = 1; mask < totalMasks; mask++)
        {
            var parenthesisIndex = int.Log2(mask);
            var parenthesisCount = int.PopCount(mask);
            var prevMask = mask ^ 1 << parenthesisIndex;
            var delta = parenthesis[parenthesisIndex] switch
            {
                '(' => +1,
                ')' => -1,
            };

            balance[mask] = balance[prevMask] + delta;

            if (balance[mask] < 0) balance[mask] = InvalidBalance;

            if (balance[mask] == 0 && maxLength == parenthesisCount)
                result.Add(BuildCandidate(mask));
        }

        return result.Distinct().ToList();

        string BuildCandidate(int mask)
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

        int MinRemovals(string parenthesis)
        {
            var balance = 0;
            var removals = 0;

            foreach (char c in parenthesis)
            {
                if (c == '(')
                    balance++;
                else
                {
                    if (balance > 0)
                        balance--;
                    else
                        removals++;
                }
            }

            return parenthesis.Length - removals - balance;
        }
    }
}