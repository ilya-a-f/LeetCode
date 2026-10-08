public class Solution
{
    const int InvalidBalance = -1_000_000;

    public IList<string> RemoveInvalidParentheses(string s)
    {
        var letters = string.Concat(s.Where(char.IsLetter));
        var parenthesis = string.Concat(s.Where("()".Contains));
        var parenthesisMaxCount = GetParenthesisMaxCount(parenthesis);
        if (parenthesisMaxCount == 0)
            return [letters];

        var totalMasks = 1 << parenthesis.Length;
        var balances = new int[totalMasks];
        var result = new HashSet<string>();

        for (var mask = 1; mask < totalMasks; mask++)
        {
            var parenthesisIndex = int.Log2(mask);
            var prevMask = mask ^ 1 << parenthesisIndex;
            var delta = parenthesis[parenthesisIndex] switch
            {
                '(' => +1,
                ')' => -1,
            };

            balances[mask] = balances[prevMask] + delta;

            if (balances[mask] < 0) balances[mask] = InvalidBalance;

            if (balances[mask] == 0 && int.PopCount(mask) == parenthesisMaxCount)
                result.Add(BuildResult(mask));
        }

        return result.ToList();

        string BuildResult(int mask)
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

        int GetParenthesisMaxCount(string parenthesis)
        {
            var balance = 0;
            var count = parenthesis.Length;

            foreach (char p in parenthesis)
            {
                if (p == '(')
                    balance++;
                else if (balance > 0)
                    balance--;
                else
                    count--;
            }

            return count - balance;
        }
    }
}