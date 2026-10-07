public class Solution
{
    const int InvalidBalance = -1_000_000;

    public IList<string> RemoveInvalidParentheses(string s)
    {
        var parenthesises = string.Concat(s.Where("()".Contains));
        var letters = string.Concat(s.Where(char.IsLetter));
        var totalMasks = 1 << parenthesises.Length;
        var balance = new int[totalMasks];
        var result = new List<string>();
        var parenthesisMax = 0;
        result.Add(letters);

        for (var mask = 1; mask < totalMasks; mask++)
        {
            var parenthesisIndex = int.Log2(mask);
            var parenthesisCount = int.PopCount(mask);
            var prevMask = mask ^ 1 << parenthesisIndex;
            var balanceDelta = parenthesises[parenthesisIndex] switch
            {
                '(' => +1,
                ')' => -1,
            };

            balance[mask] = balance[prevMask] + balanceDelta;

            if (balance[mask] < 0) balance[mask] = InvalidBalance;

            if (balance[mask] == 0 && parenthesisMax <= parenthesisCount)
            {
                if (parenthesisMax < parenthesisCount)
                {
                    parenthesisMax = parenthesisCount;
                    result.Clear();
                }

                result.Add(BuildCandidate(mask));
            }
        }

        return result.Distinct().ToList();

        string BuildCandidate(int mask)
        {
            var length = letters.Length + int.PopCount(mask);
            Span<char> buffer = stackalloc char[length];
            int bufferIndex = 0, parenthesisIndex = 0;

            foreach (var c in s)
            {
                if (char.IsLetter(c))
                    buffer[bufferIndex++] = c;
                else if ((mask >> parenthesisIndex++) % 2 != 0)
                    buffer[bufferIndex++] = c;
            }

            return new string(buffer);
        }
    }
}